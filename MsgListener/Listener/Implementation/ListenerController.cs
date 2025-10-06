using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.core.intgrepo;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using corr.integration.msglistener.factory;
using EFI.COM.OAGIS.V4;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace corr.integration.msglistener.listener.impl;

public abstract class ListenerController<T, TResponse> : IListenerController
{

    private readonly IEventAuditHandler _eventAuditHandler;
    private readonly ILogger<ListenerController<T, TResponse>> _logger;
    public ListenerController(IEventAuditHandler eventAuditHandler, ILogger<ListenerController<T, TResponse>> logger)
    {
        _eventAuditHandler = eventAuditHandler;
        _logger = logger;
    }
    protected abstract string GetEntityName();
    protected abstract string GetEventName();
    protected abstract BusinessObjectDocumentTypeEFI DeserializeBOD(String pPayload);
    protected abstract Task<BODResponse<List<T>>> TransformBODObject(BusinessObjectDocumentTypeEFI pBaseBODObj, EFlowMessage _eFlowMessage);

    public async Task ProcessMessage(EFlowMessage _eFlowMessage)
    {
        try
        {
            _logger.LogInformation($"Processing message from topic {_eFlowMessage.Topic} with BODID {_eFlowMessage.BODID}");
            await TransformBODObject(DeserializeBOD(_eFlowMessage.Payload), _eFlowMessage);            
        }
        catch (IntegrationError error)
        {
            _logger.LogError(error, "Failed to process message 1");
        }
        catch (CorrIntgException cex)
        {
            _logger.LogError(cex, "Failed to process message 2");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process message 3");
        }
    }
    
    public async Task<BODResponse<List<TResponse>>> ExecuteWrappedMethod<T>(Task<Func<T, Task<BODResponse<List<TResponse>>>>> wrappedMethod, T model, EFlowMessage _eFlowMessage)
    {
        IntegrationMessage? message = null;
        try
        {
            _logger.LogInformation("Executing method {0}", GetEventName());
            message = await CreateAutodLog(GetEntityName(), GetEventName(), _eFlowMessage);
            _logger.LogInformation("Audit log created. Executing method {0}", GetEventName());
            if (message != null)
            {
                var result = await wrappedMethod;
                var resp = await result(model);
                await _eventAuditHandler.UpdateStatus(message.Id, IntegrationMessageStatus.SuccessfullyProcessed);
                _logger.LogInformation("Method {0} executed successfully", GetEventName());
                return resp;
            }
            else
            {
                var result = await wrappedMethod;
                return await result(model);
            }
        }
        catch (CorrIntgException cex)
        {
            _logger.LogError(cex, "Failed to execute method {0}", GetEventName());
            await _eventAuditHandler.UpdateStatus(message?.Id, IntegrationMessageStatus.PermanentlyFailed, cex);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute method {0}", GetEventName());
            await _eventAuditHandler.UpdateStatus(message?.Id, IntegrationMessageStatus.PermanentlyFailed, ex);
            return null;
        }
    }

    protected async Task<IntegrationMessage?> CreateAutodLog(string entityname, string eventName, EFlowMessage _eFlowMessage)
    {
        EventListenerDto? listener = await _eventAuditHandler.GetEventListenerAsync(eventName, entityname);
        if (listener != null)
        {
            IntegrationMessage message = new IntegrationMessage()
            {
                EventListenerId = listener.Id,
                Payload = _eFlowMessage.Payload,
                Destination = listener.Destination,
                CorrelationId = _eFlowMessage.CorrelationId,
                BodId = _eFlowMessage.BODID,
                Source = "BOD",
                Priority = 1,
                Type = MessageType.SYNC,
                Status = IntegrationMessageStatus.New
            };
            message = await _eventAuditHandler.SaveIntegrationMessage(message);
            return message;
        }
        else
        {
            _logger.LogInformation($"No Matching Event Listener Found {eventName}-{entityname}");
            return null;
        }
    }
}
