using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IImportEventListenerRepo : IScopedService
{
    Task<List<ImportEventListenerDto>> GetEventListenersAsync();

    Task<List<ImportEventListenerDto>> GetAllImportEventListenersAsync();
    Task<bool> ActivateEventListenerAsync(string tag);
    Task<bool> ActivateOrDeactivate(int[] listenerIds, bool isActive);
    Task<ImportEventListenerDto?> UpdateEventListenerAsync(ImportEventListenerDto importEventListenerDto);
    Task<bool> IsReloadingEventListenerNeededAsync(DateTime? time);
}