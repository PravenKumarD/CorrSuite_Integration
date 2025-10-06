using corr.integration.intg.entity;
using corr.integration.core.intgrepo;
using corr.integration.common;

namespace corr.integration.intg.handler;

public class EventListenerHandler : IEventListenerHandler
{
    private readonly IEventListenerRepo _eventScanConfigRepo;
    public EventListenerHandler(IEventListenerRepo eventScanConfigRepo)
    {
        _eventScanConfigRepo = eventScanConfigRepo;
    }

    public async Task<List<string>> GetEventListenerGroup()
    {
        return await _eventScanConfigRepo.GetEventListenersGroup();
    }

    public Task<List<EventListenerDto>> GetEventListenerAsync()
    {
        return _eventScanConfigRepo.GetEventListenersAsync();
    }

    public Task<List<EventListenerDto>> GetEventListenerAsync(DateTime? time)
    {
        return _eventScanConfigRepo.GetEventListenersAsync(time);
    }
    public Task<bool> IsReloadEventListenerNeededAsync(DateTime? time)
    {
        return _eventScanConfigRepo.IsReloadingEventListenerNeededAsync(time);
    }

    public Task<List<EventListenerDto>> GetBulkEventListenerAsync(bool IsBulkSyncInitialized)
    {
        return _eventScanConfigRepo.GetBulkEventListenersAsync(IsBulkSyncInitialized);
    }

    public Task<EventListenerDto?> GetEventListenerAsync(string eventName, string entityName)
    {
        return _eventScanConfigRepo.GetEventListenerAsync(eventName, entityName);
    }

    public Task<EventListenerStatusDto> GetEventListenerStatusAsync(EventListenerDto eventScanConfig)
    {
        return _eventScanConfigRepo.GetEventListenerStatusAsync(eventScanConfig);
    }

    public Task<EventListenerStatusDto> SaveEventListenerStatusAsync(EventListenerStatusDto eventScanStatusDto)
    {
        return _eventScanConfigRepo.SaveEventListenerStatusAsync(eventScanStatusDto);
    }

    public Task<EventListenerDto?> UpdateEventListener(EventListenerDto eventScanConfig)
    {
        return _eventScanConfigRepo.UpdateEventListener(eventScanConfig);
    }

    public async Task<(bool, List<EventListenerDto>)> ShouldRunNow(EventListenerDto eventScanConfig)
    {
        var response = await _eventScanConfigRepo.GetEventListenerRunStatus(eventScanConfig.GroupName, eventScanConfig.Id);
        return response;
    }

    public async Task<bool> MarkNextTaskForRun(EventListenerDto eventScanConfig, int currentId)
    {
        return await _eventScanConfigRepo.MarkNextTaskForRun(eventScanConfig.GroupName, eventScanConfig.Id, currentId);
    }

    public async Task<EventListenerDto> GetEventListenerByIdAsync(int id)
    {
        return await _eventScanConfigRepo.GetEventListenerByIdAsync(id);
    }

    // For UI
    public async Task<ApiResponse<List<EventListenerDto>>> GetAllEventListenerAsync(string tag)
    {
        var response = new ApiResponse<List<EventListenerDto>>();
        response.Data = await _eventScanConfigRepo.GetAllEventListenersAsync(tag);
        response.Data.ForEach(listener =>
        {
            if (listener.EventScanStatus != null && listener.EventScanStatus.Count > 0 && listener.EventScanStatus[0].LastScanTime > 0)
            {
                long lastscanTime = listener.EventScanStatus[0].LastScanTime > listener.LastScanTime ? listener.EventScanStatus[0].LastScanTime : listener.LastScanTime;
                listener.EventScanStatus[0].LastScanDelta = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - lastscanTime;
                if (listener.LastScanDelta < 0)
                {
                    listener.LastScanDelta = 1; // Ensure non-negative delta
                }
            }
            if (listener.LastScanTime > 0)
            {
                listener.LastScanDelta = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - listener.LastScanTime;
                if (listener.LastScanDelta < 0)
                {
                    listener.LastScanDelta = 1; // Ensure non-negative delta
                }
            }
            else
            {
                listener.LastScanDelta = -1;
            }
        });
        return response;
    }
    public async Task<ApiResponse<List<EventListenerConfigDto>>> GetEventListenerConfigsAsync(int listenerid)
    {
        var response = new ApiResponse<List<EventListenerConfigDto>>();
        response.Data = await _eventScanConfigRepo.GetEventListenerConfigsAsync(listenerid);
        return response;
    }
    public async Task<ApiResponse<List<EventTargetDto>>> GetEventTargetsAsync(int listenerId)
    {
        var response = new ApiResponse<List<EventTargetDto>>();
        response.Data = await _eventScanConfigRepo.GetEventTargetsAsync(listenerId);
        return response;
    }

    public async Task<ApiResponse<List<EventTargetDto>>> GetEventTargetsAsync(string listenerTag)
    {
        var response = new ApiResponse<List<EventTargetDto>>();
        response.Data = await _eventScanConfigRepo.GetEventTargetsAsync(listenerTag);
        return response;
    }

    public async Task<bool> UpdateEventListenerAsync(EventListenerDto dto)
    {
        return await _eventScanConfigRepo.UpdateEventListenerAsync(dto);
    }
    public async Task<bool> UpdateListenerConfigAsync(EventListenerConfigDto listenerConfig)
    {
        return await _eventScanConfigRepo.UpdateListenerConfigAsync(listenerConfig);
    }
    public async Task<bool> AddOrUpdateEventTargetAsync(EventTargetDto target)
    {
        return await _eventScanConfigRepo.AddOrUpdateEventTargetAsync(target);
    }
    public async Task<ApiResponse<List<EventTargetDto>>> GetEventTargetsAsync()
    {
        var response = new ApiResponse<List<EventTargetDto>>();
        response.Data = await _eventScanConfigRepo.GetEventTargetsAsync();
        return response;
    }

    public async Task<bool> CreateEventListenerAsync(EventListenerCreateDto dto)
    {
        return await _eventScanConfigRepo.CreateEventListenerAsync(dto);
    }
    public async Task<ApiResponse<List<EventListenerQueryDto>>> GetEventQueriesAsync(int listenerid)
    {
        var response = new ApiResponse<List<EventListenerQueryDto>>();
        response.Data = await _eventScanConfigRepo.GetEventQueriesAsync(listenerid);
        return response;
    }
    public async Task<bool> CreateEventListenerQueryAsync(EventListenerQueryDto dto)
    {
        return await _eventScanConfigRepo.CreateEventListenerQueryAsync(dto);
    }
    public async Task<bool> UpdateEventListenerQueryAsync(EventListenerQueryDto dto)
    {
        return await _eventScanConfigRepo.UpdateEventListenerQueryAsync(dto);
    }

    public async Task<bool> CreateBulkSyncAsync(BulkSyncCreatorDto dto)
    {
        return await _eventScanConfigRepo.CreateBulkSyncAsync(dto);
    }

    public async Task<bool> ActivateEventListener(string tag)
    {
        return await _eventScanConfigRepo.ActivateEventListenerAsync(tag);
    }

    public async Task<bool> ActivateEventListener(int[] listenerIds, bool isActive)
    {
        return await _eventScanConfigRepo.ActivateOrDeactivate(listenerIds, isActive);
    }

    public async Task<bool> ResetEventListener(int listenerId)
    {
        return await _eventScanConfigRepo.ResetEventListenerAsync(listenerId);
    }
    public async Task<List<EventTargetDto>> GetAllTargets()
    {
        var response = await _eventScanConfigRepo.GetAllTargetsAsync();
        if (response == null)
        {
            return new List<EventTargetDto>();
        }
        return response;
    }

    public async Task<bool> EnableDisableDestinations(int[] destIds, bool status)
    {
        return await _eventScanConfigRepo.EnableDisableDestination(destIds, status);
    }
}