using corr.integration.common;
using corr.integration.common.model;
using eps.radius.common.Interface;

namespace corr.integration.intg.handler;

public interface IIntegrationMessageHandler: IScopedService {
    Task<IntegrationMessage> Save(IntegrationMessage message);
    Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status, IntegrationError? error = null);
    Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status, Exception? error = null);
    Task<bool> IncrementRetryCount(int msgId);
    Task<IntegrationMessage?> Get(int id);
}