using corr.integration.common.model;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;


public interface IMsgHandler: IScopedService {
    Task HandleMessage(IntegrationMessage message);
}