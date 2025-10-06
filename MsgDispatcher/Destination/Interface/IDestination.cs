
using corr.integration.common.model;

namespace corr.integration.msgdispatcher.destination;

public interface IDestination {
    void Send(IntegrationMessage message);
}
