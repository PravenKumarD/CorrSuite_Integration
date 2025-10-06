using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.core.intgrepo;
using corr.integration.metrics.counters;
using corr.integration.msgdispatcher.destination;
using corr.integration.msgdispatcher.factory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace corr.integration.msgdispatcher.handler;

public class MessageDispatcher: IMessageDispatcher {
    ILogger<MessageDispatcher> _logger;
    IServiceScopeFactory _serviceScopeFactory;
    public MessageDispatcher(ILogger<MessageDispatcher> logger,
        IServiceScopeFactory serviceScopeFactory) {
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    public async Task DispatchMessage(IntegrationMessage message)
    {
        using (IServiceScope scope = _serviceScopeFactory.CreateScope())
        {
            IIntgMessageRepo msgRepo = scope.ServiceProvider.GetRequiredService<IIntgMessageRepo>();
            ICommonMetricService commonMetricService = scope.ServiceProvider.GetRequiredService<ICommonMetricService>();

            _logger.LogInformation($"Dispatching message to {message.Destination}");
            IDestination? destination = DestinationFactory.Instance.GetDestination(message.Destination, msgRepo);
            if (destination != null) {
                destination.Send(message);
                commonMetricService.ReportSuccessDispatch(message.Destination);
            } else {
                _logger.LogError($"Destination {message.Destination} not found");
                IntegrationError error = new IntegrationError($"Destination {message.Destination} not found", ErrorCode.UNSUPPORTED_DESTINATION);
                await msgRepo.UpdateStatus(message.Id, IntegrationMessageStatus.DestinationNotSupported, error);
                commonMetricService.ReportDispatchFail(message.Destination);
                throw error;
            }
        }
    }
}
    