using System.Text.Json;
using AutoMapper;
using corr.integration.context;
using corr.integration.domain;
using corr.integration.infra.model;
using corr.integration.intg.entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.intgrepo;

public class ImportEventListenerRepo : IImportEventListenerRepo
{
    private readonly IntgDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<ImportEventListenerRepo> _logger;
    public ImportEventListenerRepo(IntgDbContext context, IMapper mapper, ILogger<ImportEventListenerRepo> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<bool> ActivateEventListenerAsync(string tag)
    {
        List<DbImportEventListener> _listeners = await _context.ImportEventListener
            .Where(c => c.Tag == tag)
            .ToListAsync();
        if (_listeners != null && _listeners.Count > 0)
        {
            foreach (var listener in _listeners)
            {
                listener.IsActive = true;
                listener.MDate = DateTime.UtcNow;
            }
            DbReloadListenerEvent _reloadEvent = new DbReloadListenerEvent
            {
                EventName = "Multiple",
                EntityName = "Unknown",
                ChangedEntity = ChangedEntityName.ENT_NAME_IMPORT_LISTENER,
                CreatedBy = "system",
                CreatedDate = DateTime.UtcNow,
                PrevValues = "{}"
            };
            _context.ReloadListenerEvent.Add(_reloadEvent);

            await _context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public Task<List<ImportEventListenerDto>> GetAllImportEventListenersAsync()
    {
        return _context.ImportEventListener
            .Include(l => l.ImportEventHandlers)
            .Select(l => _mapper.Map<ImportEventListenerDto>(l))
            .ToListAsync();
    }

    public async Task<List<ImportEventListenerDto>> GetEventListenersAsync()
    {
        var eventListeners = await _context.ImportEventListener.Where(l => l.IsActive == true)
            .Include(l => l.ImportEventHandlers)
            .ToListAsync();
        return _mapper.Map<List<ImportEventListenerDto>>(eventListeners);
    }

    public async Task<bool> ActivateOrDeactivate(int[] listenerIds, bool isActive)
    {
        List<DbImportEventListener> _listeners = await _context.ImportEventListener
            .Where(c => listenerIds.Contains(c.Id))
            .ToListAsync();
        if (_listeners != null && _listeners.Count > 0)
        {
            foreach (var listener in _listeners)
            {
                listener.IsActive = isActive;
                listener.MDate = DateTime.UtcNow;
            }
            Dictionary<string, object> values = new Dictionary<string, object>
            {
                { "IsActive", isActive },
                { "ModifiedDate", DateTime.UtcNow },
                { "ListenerIds", listenerIds }
            };
            DbReloadListenerEvent _reloadEvent = new DbReloadListenerEvent
            {
                EventName = "Multiple",
                EntityName = "Unknown",
                ChangedEntity = ChangedEntityName.ENT_NAME_IMPORT_LISTENER,
                CreatedBy = "system",
                CreatedDate = DateTime.UtcNow,
                PrevValues = JsonSerializer.Serialize(values)
            };
            _context.ReloadListenerEvent.Add(_reloadEvent);

            await _context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<ImportEventListenerDto?> UpdateEventListenerAsync(ImportEventListenerDto importEventListenerDto)
    {
        if (importEventListenerDto == null)
        {
            _logger.LogError("ImportEventListenerDto cannot be null.");
            return null;
        }

        DbImportEventListener? entity = await _context.ImportEventListener.FindAsync(importEventListenerDto.Id);
        if (entity == null)
        {
            _logger.LogError($"Import Event Listener not found with ID: {importEventListenerDto.Id}");
            return null;
        }

        entity.LastScanTime = importEventListenerDto.LastScanTime;
        entity.LastScanStatus = importEventListenerDto.LastScanStatus;
        entity.ErrorMsg = importEventListenerDto.ErrorMsg;

        await _context.SaveChangesAsync();
        return _mapper.Map<ImportEventListenerDto>(entity);
    }
    
    public async Task<bool> IsReloadingEventListenerNeededAsync(DateTime? time)
    {
        int count = await _context.ReloadListenerEvent.Where(c =>
            (c.ChangedEntity == ChangedEntityName.ENT_NAME_IMPORT_LISTENER) && c.CreatedDate > time).CountAsync();
        _logger.LogDebug("Reload Event Count: {count}", count);
        return count > 0;
    }
}