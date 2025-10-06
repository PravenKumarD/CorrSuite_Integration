using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.core.intgrepo;
using corr.integration.metrics.counters;
using corr.integration.msglistener.listener;
using corr.integration.msglistener.factory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.msglistener.listener.impl;
using EFI.COM.OAGIS.V4;

namespace corr.integration.msglistener.handler;

public class MessageListener : IMessageListener{
    ILogger<MessageListener> _logger;
    IServiceScopeFactory _serviceScopeFactory;
    public MessageListener(ILogger<MessageListener> logger,
        IServiceScopeFactory serviceScopeFactory) {
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }
    public async Task ListenMessage(EFlowMessage _eFlowMessage)
    {
        using (IServiceScope scope = _serviceScopeFactory.CreateScope())
        {            
            ICommonMetricService commonMetricService = scope.ServiceProvider.GetRequiredService<ICommonMetricService>();

            _logger.LogInformation($"Listening message from topic {_eFlowMessage.Topic} with BODID {_eFlowMessage.BODID}");            
            IListenerController? listener = ListenerControllerFactory.Instance.GetHandler(_eFlowMessage.Topic, scope);
            if (listener != null)
            {
                await listener.ProcessMessage(_eFlowMessage);
                commonMetricService.ReportImportData(_eFlowMessage.Topic, true);
            }
            else
            {
                _logger.LogError($"No Handler found for Topic {_eFlowMessage.Topic}");
                commonMetricService.ReportImportData(_eFlowMessage.Topic, false);
            }            
        }
    }    
}
    