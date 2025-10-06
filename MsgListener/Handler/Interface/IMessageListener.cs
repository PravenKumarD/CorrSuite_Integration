using corr.integration.common.model;
using eps.radius.common.Interface;

namespace corr.integration.msglistener.handler;

public interface IMessageListener: IScopedService
{
    Task ListenMessage(EFlowMessage _eFlowMessage);
}
