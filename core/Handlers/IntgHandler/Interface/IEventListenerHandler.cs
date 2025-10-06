using corr.integration.common;
using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.intg.handler;

public interface IEventListenerHandler : IScopedService
{
    Task<List<string>> GetEventListenerGroup();
    Task<List<EventListenerDto>> GetEventListenerAsync();
    public Task<List<EventListenerDto>> GetBulkEventListenerAsync(bool IsBulkSyncInitialized);
    Task<EventListenerDto?> GetEventListenerAsync(string eventName, string entityName);
    Task<List<EventListenerDto>> GetEventListenerAsync(DateTime? time);

    Task<EventListenerStatusDto> SaveEventListenerStatusAsync(EventListenerStatusDto eventScanStatusDto);
    Task<EventListenerDto?> UpdateEventListener(EventListenerDto eventScanConfigDto);
    Task<EventListenerStatusDto> GetEventListenerStatusAsync(EventListenerDto eventScanConfig);
    Task<(bool, List<EventListenerDto>)> ShouldRunNow(EventListenerDto eventScanConfig);
    Task<bool> MarkNextTaskForRun(EventListenerDto eventScanConfig, int currentId);
    Task<EventListenerDto> GetEventListenerByIdAsync(int id);
    Task<bool> IsReloadEventListenerNeededAsync(DateTime? time);

    // For UI
    Task<ApiResponse<List<EventListenerDto>>> GetAllEventListenerAsync(string tag);
    Task<ApiResponse<List<EventListenerConfigDto>>> GetEventListenerConfigsAsync(int listenerid);
    Task<ApiResponse<List<EventTargetDto>>> GetEventTargetsAsync(int listenerId);
    Task<ApiResponse<List<EventTargetDto>>> GetEventTargetsAsync(string listenerTag);
    Task<bool> UpdateEventListenerAsync(EventListenerDto dto);
    Task<bool> UpdateListenerConfigAsync(EventListenerConfigDto listenerConfig);
    Task<bool> AddOrUpdateEventTargetAsync(EventTargetDto target);
    Task<ApiResponse<List<EventTargetDto>>> GetEventTargetsAsync();
    Task<bool> CreateEventListenerAsync(EventListenerCreateDto dto);
    Task<ApiResponse<List<EventListenerQueryDto>>> GetEventQueriesAsync(int listenerid);
    Task<bool> CreateEventListenerQueryAsync(EventListenerQueryDto dto);
    Task<bool> UpdateEventListenerQueryAsync(EventListenerQueryDto dto);
    Task<bool> CreateBulkSyncAsync(BulkSyncCreatorDto dto);
    Task<bool> ActivateEventListener(string tag);
    Task<bool> ActivateEventListener(int[] listenerIds, bool isActive);
    Task<bool> ResetEventListener(int listenerId);
    Task<List<EventTargetDto>> GetAllTargets();
    Task<bool> EnableDisableDestinations(int[] destIds, bool status);
}