using corr.integration.common.model;
using eps.radius.common.Interface;

namespace corr.integration.msgdispatcher.handler;

public interface IMessageDispatcher: IScopedService
{
    Task DispatchMessage(IntegrationMessage message);
}
