using corr.integration.common;
using corr.integration.common.model;
using EFI.COM.OAGIS.V4;
using eps.radius.common.Interface;

namespace corr.integration.msglistener.listener;

public interface IListenerController : IScopedService
{
    Task ProcessMessage(EFlowMessage _eFlowMessage);
}
