using corr.integration.common;
using corr.integration.common.model;
using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IImportMessageRepo: IScopedService
{
    Task<ImportIntegrationMessageDto> Save(ImportIntegrationMessageDto message);
    Task<bool> UpdateStatus(int msgId, ImportIntegrationMessageStatus status, IntegrationError? error = null);
    Task<bool> UpdateStatus(int msgId, ImportIntegrationMessageStatus status, Exception? error = null);
    Task<bool> UpdateStatus(int msgId, ImportIntegrationMessageStatus status, ImportRetValue retVal);
    Task<bool> IncrementRetryCount(int msgId);
    Task<ImportIntegrationMessageDto?> Get(int id);
    Task<ImportIntegrationMessageDto?> Get(string bodId, string corrId, int handlerId);
    Task<ImportIntegrationMessageDto?> GetLastProcessedItem(string topicName, int lastReadIndex);
    
}