using corr.integration.common;
using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.intg.handler;

public interface IImportEventListenerHandler : IScopedService
{
    Task<List<ImportEventListenerDto>> GetEventListenerAsync();
    Task<ApiResponse<List<ImportEventListenerDto>>> GetAllImportEventListenersAsync();
    Task<bool> ActivateImportEventListener(string tag);
    Task<bool> ActivateImportEventListener(int[] listenerIds, bool isActive);
    Task<ImportEventListenerDto?> UpdateEventListener(ImportEventListenerDto importEventListenerDto);
    Task<bool> IsReloadEventListenerNeededAsync(DateTime? time);
}