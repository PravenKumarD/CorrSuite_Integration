using System.Text.Json;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.api.Controller.Base;
public abstract class BaseController : ControllerBase
{
    private readonly IEventAuditHandler _eventAuditHandler;
    protected readonly ILogger<BaseController> _logger;
    public BaseController(IEventAuditHandler eventAuditHandler, ILogger<BaseController> logger)
    {
        _eventAuditHandler = eventAuditHandler;
        _logger = logger;
    }

    protected ErrorResponse HandleException(IntegrationError error)
    {
        return new ErrorResponse() { Code = error.Code, Message = error.Message };
    }

    protected ErrorResponse HandleException(CorrIntgException ex)
    {
        return new ErrorResponse() { Code = ex.Code, Message = ex.Message };
    }
    protected ErrorResponse HandleException(Exception ex, ErrorCode Code)
    {
        return new ErrorResponse() { Code = Code, Message = ex.Message };
    }

    protected abstract string GetEntityName();
    protected abstract string GetEventName();


    /**
     * ExecuteWrappedMethod
     * PLEASE DO NOT CHANGE THIS IMPLEMENTATION.
     * THIS IS A GENERIC IMPLEMENTATION.
     */
    public async Task<IActionResult> ExecuteWrappedMethod<T>(Task<Func<T, Task<IActionResult>>> wrappedMethod, T model) {
        IntegrationMessage? message = null;
        try {
            _logger.LogInformation("Executing method {0}", GetEventName());
            message = await CreateAutodLog(GetEntityName(), GetEventName(), JsonSerializer.Serialize(model));
            _logger.LogInformation("Audit log created. Executing method {0}", GetEventName());
            if (message != null) {
                var result = await wrappedMethod;
                var resp = await result(model);
                await _eventAuditHandler.UpdateStatus(message.Id, IntegrationMessageStatus.SuccessfullyProcessed);
                _logger.LogInformation("Method {0} executed successfully", GetEventName());
                return resp;
            } else {
                var result = await wrappedMethod;
                return await result(model);
            }
        } catch(CorrIntgException cex) {
            _logger.LogError(cex, "Failed to execute method {0}", GetEventName());
            await _eventAuditHandler.UpdateStatus(message?.Id, IntegrationMessageStatus.PermanentlyFailed, cex);
            return BadRequest(HandleException(cex));
        } catch (Exception ex) {
            _logger.LogError(ex, "Failed to execute method {0}", GetEventName());
            await _eventAuditHandler.UpdateStatus(message?.Id, IntegrationMessageStatus.PermanentlyFailed, ex);
            return BadRequest(HandleException(ex, ErrorCode.GENERIC_FAILURE));
        }
    }

    protected async Task<IntegrationMessage?> CreateAutodLog(string entityname, string eventName, string payload) {
        EventListenerDto? listener = await _eventAuditHandler.GetEventListenerAsync(eventName, entityname);
        if (listener != null) {
            IntegrationMessage message = new IntegrationMessage() {
                EventListenerId = 1,
                Payload = payload,
                Destination = listener.Destination,
                CorrelationId = "correlationId",
                BodId = "bodId",
                Source = "source",
                Priority = 1,
                Type = MessageType.SYNC,
                Status = IntegrationMessageStatus.New
            };
            message = await _eventAuditHandler.SaveIntegrationMessage(message);
            return message;
        } else {
            Console.WriteLine($"No Matching Event Listener Found {eventName}-{entityname}");
            return null;
        }
    }
}