using corr.integration.common.model;
using corr.integration.core.intgrepo;
using corr.integration.intg.entity;

namespace corr.integration.intg.handler;

public class EventAuditHandler: IEventAuditHandler
{
    private readonly IEventListenerRepo _listenerRepo;
    private readonly IIntgMessageRepo _messageRepo;
    public EventAuditHandler(IEventListenerRepo listenerRepo, IIntgMessageRepo messageRepo) {
        _listenerRepo = listenerRepo;
        _messageRepo = messageRepo;
    }
    public async Task<EventListenerDto?> GetEventListenerAsync(string eventName, string entityName)
    {
        return await _listenerRepo.GetEventListenerAsync(eventName, entityName);
    }

    public async Task<IntegrationMessage> SaveIntegrationMessage(IntegrationMessage integrationMessage) {
        return await _messageRepo.Save(integrationMessage);
    }
    public async Task<bool> UpdateStatus(int? msgId, IntegrationMessageStatus status, Exception? error = null)
    {
        if (msgId != null) {
            return await _messageRepo.UpdateStatus(msgId ?? 0, status, error);
        } else {
            return false;
        }
    }
}