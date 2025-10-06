using corr.integration.common.model;
using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.intg.handler;

public interface IEventAuditHandler: IScopedService
{
    Task<EventListenerDto?> GetEventListenerAsync(string eventName, string entityName);
    Task<IntegrationMessage> SaveIntegrationMessage(IntegrationMessage integrationMessage);
    Task<bool> UpdateStatus(int? msgId, IntegrationMessageStatus status, Exception? error = null);
}