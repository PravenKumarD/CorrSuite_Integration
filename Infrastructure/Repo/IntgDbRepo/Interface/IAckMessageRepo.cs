using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IAckMessageRepo: IScopedService
{
    Task<AcknoledgementMessageDto> Save(AcknoledgementMessageDto message);
    Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status);
    Task<bool> UpdateAcknowledgementStatus(int msgId, IntegrationMessageAcknowledgeStatus status, string errorMessage);
    Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status, Exception? error = null);
    Task<bool> IncrementRetryCount(int msgId);
    Task<AcknoledgementMessageDto?> Get(int id);
    Task<AcknoledgementMessageDto?> Get(string bodId, string corrId, int handlerId);
}