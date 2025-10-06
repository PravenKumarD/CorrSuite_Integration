using corr.integration.common;
using corr.integration.core.intgrepo;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.intg.handler;

public class ImportEventListenerHandler : IImportEventListenerHandler
{
    public ImportEventListenerHandler(IImportEventListenerRepo repo, ILogger<ImportEventListenerHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }
    private readonly IImportEventListenerRepo _repo;
    private readonly ILogger<ImportEventListenerHandler> _logger;
    public async Task<List<ImportEventListenerDto>> GetEventListenerAsync()
    {
        return await _repo.GetEventListenersAsync();
    }

    public async Task<ApiResponse<List<ImportEventListenerDto>>> GetAllImportEventListenersAsync()
    {
        var response = new ApiResponse<List<ImportEventListenerDto>>
        {
            Data = await _repo.GetAllImportEventListenersAsync()
        };
        response.Data.ForEach(listener =>
        {

            long lastscanTime = listener.LastScanTime ?? 0;
            listener.LastScanDelta = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - lastscanTime;
            if (listener.LastScanDelta < 0)
            {
                listener.LastScanDelta = 1; // Ensure non-negative delta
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

    public async Task<bool> ActivateImportEventListener(string tag)
    {
        if (string.IsNullOrEmpty(tag))
        {
            _logger.LogError("Tag cannot be null or empty.");
            return false;
        }

        var result = await _repo.ActivateEventListenerAsync(tag);
        if (!result)
        {
            _logger.LogWarning($"No active listeners found for tag: {tag}");
        }
        return result;
    }

    public async Task<bool> ActivateImportEventListener(int[] listenerIds, bool isActive)
    {
        if (listenerIds == null || listenerIds.Length == 0)
        {
            _logger.LogError("Listener IDs cannot be null or empty.");
            return false;
        }

        var result = await _repo.ActivateOrDeactivate(listenerIds, isActive);
        if (!result)
        {
            _logger.LogWarning($"No listeners found for the provided IDs: {string.Join(", ", listenerIds)}");
        }
        return result;
    }

    public async Task<ImportEventListenerDto?> UpdateEventListener(ImportEventListenerDto importEventListenerDto)
    {
        if (importEventListenerDto == null)
        {
            _logger.LogError("ImportEventListenerDto cannot be null.");
            return null;
        }

        var updatedListener = await _repo.UpdateEventListenerAsync(importEventListenerDto);
        if (updatedListener == null)
        {
            _logger.LogError($"Failed to update Import Event Listener with ID: {importEventListenerDto.Id}");
        }
        return updatedListener;
    }
    
    public async Task<bool> IsReloadEventListenerNeededAsync(DateTime? time)
    {
        if (time == null)
        {
            _logger.LogError("Time cannot be null.");
            return false;
        }

        return await _repo.IsReloadingEventListenerNeededAsync(time.Value);
    }
}

