using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IEventListenerRepo : IScopedService
{
    Task<List<string>> GetEventListenersGroup();
    Task<List<EventListenerDto>> GetEventListenersAsync();
    Task<List<EventListenerDto>> GetEventListenersAsync(DateTime? time);
    Task<List<EventListenerDto>> GetBulkEventListenersAsync(bool IsBulkSyncInitialized);
    Task<EventListenerStatusDto> SaveEventListenerStatusAsync(EventListenerStatusDto eventScanStatusDto);
    Task<EventListenerDto?> UpdateEventListener(EventListenerDto eventScanConfigDto);
    Task<EventListenerStatusDto> GetEventListenerStatusAsync(EventListenerDto eventScanConfigDto);
    Task<EventListenerDto?> GetEventListenerAsync(string eventName, string entityName);
    Task<EventListenerStatusDto?> RestartExportFor(string eventname, string entityname);
    Task<(bool, List<EventListenerDto>)> GetEventListenerRunStatus(string groupName, int SourceId);
    Task<bool> MarkNextTaskForRun(string groupName, int id, int currentId);

    Task<EventListenerDto> GetEventListenerByIdAsync(int id);
    Task<bool> IsReloadingEventListenerNeededAsync(DateTime? time);
    Task<bool> ActivateOrDeactivate(int[] listenerIds, bool isActive);

    // Calls from UI
    Task<List<EventListenerDto>> GetAllEventListenersAsync(string tag);
    Task<List<EventListenerConfigDto>> GetEventListenerConfigsAsync(int listenerid);
    Task<List<EventTargetDto>> GetEventTargetsAsync(int listenerId);
    Task<List<EventTargetDto>> GetEventTargetsAsync(string listenerTag);
    Task<bool> UpdateEventListenerAsync(EventListenerDto dto);
    Task<bool> UpdateListenerConfigAsync(EventListenerConfigDto listenerConfig);
    Task<bool> AddOrUpdateEventTargetAsync(EventTargetDto target);
    Task<List<EventTargetDto>> GetEventTargetsAsync();
    Task<bool> CreateEventListenerAsync(EventListenerCreateDto dto);
    Task<List<EventListenerQueryDto>> GetEventQueriesAsync(int listenerid);
    Task<bool> CreateEventListenerQueryAsync(EventListenerQueryDto dto);
    Task<bool> UpdateEventListenerQueryAsync(EventListenerQueryDto dto);
    Task<bool> CreateBulkSyncAsync(BulkSyncCreatorDto dto);
    Task<bool> ActivateEventListenerAsync(string tag);
    Task<bool> ResetEventListenerAsync(int listenerId);
    Task<List<EventTargetDto>> GetAllTargetsAsync();
    Task<bool> EnableDisableDestination(int[] destIds, bool status);
}