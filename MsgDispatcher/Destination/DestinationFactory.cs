using System.ComponentModel;
using corr.integration.common;
using corr.integration.core.intgrepo;
using corr.integration.msgdispatcher.destination;
using corr.integration.msgdispatcher.destination.impl;

namespace corr.integration.msgdispatcher.factory;

public class DestinationFactory
{
    public static DestinationFactory Instance { get; } = new DestinationFactory();
    
    private IDestination? _eFlowDestination;
    private DestinationFactory() {

    }
    public IDestination? GetDestination(string destinationType, IIntgMessageRepo msgRepo)
    {
        switch (destinationType)
        {
            case DestinationType.DESTINATION_EFLOW:
                if (_eFlowDestination == null)
                {
                    _eFlowDestination = new EflowDestination(msgRepo);
                }
                return _eFlowDestination;
            default:
                return null;
        }
    }
}