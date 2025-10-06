using AutoMapper;
using corr.integration.intg.entity;
using corr.integration.context;
using corr.integration.infra.model;
using Microsoft.EntityFrameworkCore;
using corr.integration.domain;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace corr.integration.core.intgrepo;

public class EventListenerRepo : IEventListenerRepo
{
    private readonly IntgDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<EventListenerRepo> _logger;
    public EventListenerRepo(IntgDbContext context, IMapper mapper, ILogger<EventListenerRepo> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    /**
     * Get all the event listeners that are active and real time.
     */
    public async Task<List<EventListenerDto>> GetEventListenersAsync()
    {
        List<DbEventListener> _configs = await _context.EventListener.Where(c => c.IsActive == true && c.BulkSync == false)
            .Include(c => c.EventListenerConfig)
            .Include(c => c.EventTargets)
            .Include(c => c.EventListenerQueries)
            .ToListAsync();
        return _mapper.Map<List<EventListenerDto>>(_configs);
    }

    public async Task<List<EventListenerDto>> GetEventListenersAsync(DateTime? time)
    {
        List<DbEventListener> _configs = await _context.EventListener
            .Where(c => c.BulkSync == false && c.Status == ListenerRunStatus.NOT_RUNNING && c.MDate > time)
            .Include(c => c.EventListenerConfig)
            .Include(c => c.EventTargets)
            .Include(c => c.EventListenerQueries)
            .ToListAsync();
        return _mapper.Map<List<EventListenerDto>>(_configs);
    }

    public async Task<bool> IsReloadingEventListenerNeededAsync(DateTime? time)
    {
        int count = await _context.ReloadListenerEvent.Where(c => c.CreatedDate > time).CountAsync();
        _logger.LogDebug("Reload Event Count: {count}", count);
        return count > 0;
    }

    public async Task<List<EventListenerDto>> GetBulkEventListenersAsync(bool IsBulkSyncInitialized)
    {
        // First time include the RUNNING STATUS as well
        List<DbEventListener> _configs =
            IsBulkSyncInitialized ?
            await _context.EventListener
                .Where(c => c.IsActive == true && c.BulkSync == true
                    && c.Status != ListenerRunStatus.BULK_RUNNING
                    && c.Status != ListenerRunStatus.BULK_ARCHIEVED_AFTER_SUCCESS
                    && c.Status != ListenerRunStatus.BULK_COMPLETED)
                .Include(c => c.EventListenerConfig)
                .Include(c => c.EventTargets)
                .Include(c => c.EventListenerQueries)
                .ToListAsync() :
            await _context.EventListener
                .Where(c => c.IsActive == true && c.BulkSync == true
                    && c.Status != ListenerRunStatus.BULK_ARCHIEVED_AFTER_SUCCESS
                    && c.Status != ListenerRunStatus.BULK_COMPLETED)
                .Include(c => c.EventListenerConfig)
                .Include(c => c.EventTargets)
                .Include(c => c.EventListenerQueries)
                .ToListAsync();

        _configs.ForEach(el =>
        {
            el.Status = (short)ListenerRunStatus.BULK_RUNNING;
            el.MDate = DateTime.UtcNow;
        });
        await _context.SaveChangesAsync();
        return _mapper.Map<List<EventListenerDto>>(_configs);
    }

    public async Task<List<string>> GetEventListenersGroup()
    {
        List<string> _groups = await _context.EventListener
            .Where(c => c.IsActive == true)
            .Select(c => c.GroupName)
            .Distinct()
            .ToListAsync();
        return _groups;
    }

    public async Task<EventListenerDto?> GetEventListenerAsync(string eventName, string entityName)
    {
        DbEventListener? _config = await _context.EventListener.Where(c => c.IsActive == true && c.EventName == eventName && c.EntityName == entityName)
            .Include(c => c.EventListenerConfig)
            .Include(c => c.EventTargets)
            .FirstOrDefaultAsync();
        if (_config == null)
        {
            return null;
        }
        else
        {
            return _mapper.Map<EventListenerDto>(_config);
        }
    }

    public async Task<EventListenerStatusDto> SaveEventListenerStatusAsync(EventListenerStatusDto eventScanStatusDto)
    {
        DbEventListenerStatus _status = _mapper.Map<DbEventListenerStatus>(eventScanStatusDto);
        await _context.EventListenerStatus.AddAsync(_status);

        DbEventListener? listener = _context.EventListener.Where(c => c.Id == eventScanStatusDto.EventListenerId).FirstOrDefault();
        if (listener != null)
        {
            listener.LastScanTime = eventScanStatusDto.LastScanTime;
            listener.Status = ListenerStatus.CURRENTLY_RUNNING;
        }
        await _context.SaveChangesAsync();
        return _mapper.Map<EventListenerStatusDto>(_status);
    }

    public async Task<EventListenerDto?> UpdateEventListener(EventListenerDto eventListenerDto)
    {
        DbEventListener? _config = await _context.EventListener.FirstOrDefaultAsync(c => c.Id == eventListenerDto.Id);
        if (_config != null)
        {
            _config.LastScanTime = eventListenerDto.LastScanTime;
            _config.RunStatus = eventListenerDto.RunStatus;
            _config.Status = eventListenerDto.Status;
            await _context.SaveChangesAsync();
            return _mapper.Map<EventListenerDto>(_config);
        }
        else
        {
            return null;
        }
    }

    public async Task<EventListenerStatusDto> GetEventListenerStatusAsync(EventListenerDto eventScanConfigDto)
    {
        DbEventListenerStatus? _status = await _context.EventListenerStatus
            .Where(s => s.EventListenerId == eventScanConfigDto.Id)
            .OrderByDescending(s => s.Id)
            .FirstOrDefaultAsync();
        return _mapper.Map<EventListenerStatusDto>(_status);
    }

    public async Task<EventListenerStatusDto?> RestartExportFor(string eventname, string entityname)
    {
        DbEventListener? listener = await _context.EventListener.Where(c => c.EventName == eventname && c.EntityName == entityname).FirstOrDefaultAsync();
        if (listener != null)
        {
            DbEventListenerStatus status = new DbEventListenerStatus()
            {
                EventListenerId = listener.Id,
                LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                CDate = DateTime.UtcNow,
                Count = 0,
                Pointer = 0
            };
            await _context.EventListenerStatus.AddAsync(status);
            await _context.SaveChangesAsync();
            return _mapper.Map<EventListenerStatusDto>(status);
        }
        else
        {
            return null;
        }
    }

    public async Task<(bool, List<EventListenerDto>)> GetEventListenerRunStatus(string groupName, int SourceId)
    {
        List<DbEventListener> _statuses = await _context.EventListener
            .Where(s => s.GroupName == groupName)
            .ToListAsync();
        bool canRun = false;
        DbEventListener? _source = _statuses.Where(c => c.Id == SourceId).FirstOrDefault();
        if (_source != null)
        {
            if (_source.LastScanTime == ListenerRunStatus.NOT_RUNNING && _source.Sequence <= 1)
            {
                // First Time running.
                _source.RunStatus = ListenerRunStatus.CURRENTLY_RUNNING;
                await _context.SaveChangesAsync();
                canRun = true;
            }
            else if (_source.RunStatus == ListenerRunStatus.CURRENTLY_RUNNING || _source.RunStatus == ListenerRunStatus.CAN_RUN)
            {
                // Already Running
                _source.RunStatus = ListenerRunStatus.CURRENTLY_RUNNING;
                await _context.SaveChangesAsync();
                canRun = true;
            }
        }
        return (canRun, _mapper.Map<List<EventListenerDto>>(_statuses));
    }
    public async Task<bool> MarkNextTaskForRun(string groupName, int id, int currentId)
    {
        int[] ids = [id, currentId];
        List<DbEventListener> currAndNext = await _context.EventListener
            .Where(s => ids.Contains(s.Id))
            .ToListAsync();

        DbEventListener? _current = currAndNext.Where(c => c.Id == currentId).FirstOrDefault();
        DbEventListener? _next = currAndNext.Where(c => c.Id == id).FirstOrDefault();
        if (_current != null)
        {
            _current.RunStatus = ListenerRunStatus.WAIT_FOR_DEPENDENCY;
        }
        if (_next != null)
        {
            _next.RunStatus = ListenerRunStatus.CAN_RUN;
        }
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<EventListenerDto> GetEventListenerByIdAsync(int id)
    {
        DbEventListener? _config = await _context.EventListener
            .Where(c => c.Id == id)
            .FirstOrDefaultAsync();
        if (_config == null)
        {
            return null;
        }
        return _mapper.Map<EventListenerDto>(_config);
    }

    // From UI Calls
    public async Task<List<EventListenerDto>> GetAllEventListenersAsync(string tag)
    {
        if (string.IsNullOrEmpty(tag))
        {
            List<DbEventListener> _configs = await _context.EventListener
                .Include(e => e.EventScanStatus.OrderByDescending(e => e.Id).Take(1))
                .OrderBy(c => c.GroupName).OrderBy(c => c.Sequence)
                .ToListAsync();
            return _mapper.Map<List<EventListenerDto>>(_configs);
        }
        else
        {
            List<DbEventListener> _configs = await _context.EventListener
                .Where(l => l.Tag == tag)
                .Include(e => e.EventScanStatus.OrderByDescending(e => e.Id).Take(1))
                .OrderBy(c => c.GroupName).OrderBy(c => c.Sequence)
                .ToListAsync();
            return _mapper.Map<List<EventListenerDto>>(_configs);
        }
    }

    public async Task<List<EventListenerConfigDto>> GetEventListenerConfigsAsync(int listenerid)
    {
        List<DbEventListenerConfig> _configs = await _context.EventListenerConfig.Where(c => c.EventListenerId == listenerid).ToListAsync();
        return _mapper.Map<List<EventListenerConfigDto>>(_configs);
    }

    public async Task<List<EventTargetDto>> GetEventTargetsAsync(int listenerId)
    {
        List<DbEventTarget> _targets = await _context.EventTarget.Where(c => c.EventListenerId == listenerId).ToListAsync();
        return _mapper.Map<List<EventTargetDto>>(_targets);
    }

    public async Task<List<EventTargetDto>> GetEventTargetsAsync(string listenerTag)
    {
        List<DbEventTarget> _targets = await _context.EventTarget.Where(c => c.EventListener.Tag == listenerTag).ToListAsync();
        return _mapper.Map<List<EventTargetDto>>(_targets);
    }

    public async Task<bool> UpdateEventListenerAsync(EventListenerDto dto)
    {
        DbEventListener? _config = await _context.EventListener.FirstOrDefaultAsync(c => c.Id == dto.Id);
        if (_config != null)
        {

            if (CheckIfReloadIsRequired(_config, dto))
            {
                DbReloadListenerEvent _reloadEvent = new DbReloadListenerEvent
                {
                    EventName = dto.EventName,
                    EntityName = dto.EntityName,
                    ChangedEntity = ChangedEntityName.ENT_NAME_LISTENER,
                    CreatedBy = "system",
                    CreatedDate = DateTime.UtcNow,
                    PrevValues = JsonSerializer.Serialize(_config) // Save previous values
                };
                var bulk = _config.BulkSync;
                _context.ReloadListenerEvent.Add(_reloadEvent);
            }

            _config.IsActive = dto.IsActive;
            _config.Frequency = dto.Frequency;
            _config.NapTime = dto.NapTime;
            _config.GroupName = dto.GroupName;
            _config.Sequence = dto.Sequence;
            _config.BatchSize = dto.BatchSize;

            // When made inactive change the status to NOT_RUNNING.
            if (!dto.IsActive)
            {
                _config.Status = (short)ListenerRunStatus.NOT_RUNNING;
                _config.RunStatus = (short)ListenerRunStatus.NOT_RUNNING;
            }

            await _context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool CheckIfReloadIsRequired(DbEventListener existingConfig, EventListenerDto newConfig)
    {
        if (existingConfig.EventName != newConfig.EventName ||
            existingConfig.EntityName != newConfig.EntityName ||
            existingConfig.GroupName != newConfig.GroupName ||
            existingConfig.Frequency != newConfig.Frequency ||
            existingConfig.NapTime != newConfig.NapTime ||
            existingConfig.BatchSize != newConfig.BatchSize ||
            existingConfig.Sequence != newConfig.Sequence ||
            existingConfig.IsActive != newConfig.IsActive)
        {
            return true;
        }
        return false;
    }

    public async Task<bool> UpdateListenerConfigAsync(EventListenerConfigDto listenerConfig)
    {
        DbEventListenerConfig? _config = await _context.EventListenerConfig
            .FirstOrDefaultAsync(c => c.Id == listenerConfig.Id);
        if (_config != null)
        {
            if (CheckIfReloadIsRequired(listenerConfig, _config))
            {
                DbEventListener? listener = _context.EventListener.AsNoTracking().Where(c => c.Id == _config.EventListenerId).FirstOrDefault();
                _config.EventListener = null;
                DbReloadListenerEvent _reloadEvent = new DbReloadListenerEvent
                {
                    EventName = listener?.EventName ?? "Unknown",
                    EntityName = listener?.EntityName ?? "Unknown",
                    ChangedEntity = ChangedEntityName.ENT_NAME_LISTENER_CONFIG,
                    CreatedBy = "system",
                    CreatedDate = DateTime.UtcNow,
                    PrevValues = JsonSerializer.Serialize(_config) // Save previous values
                };
                _context.ReloadListenerEvent.Add(_reloadEvent);
            }

            _config.Data = listenerConfig.Data;
            _config.ApiKey = listenerConfig.ApiKey;
            _config.ApiUrl = listenerConfig.ApiUrl;
            _config.ApiSecret = listenerConfig.ApiSecret;
            if (!string.IsNullOrEmpty(listenerConfig.OtherAttributes))
            {
                _config.OtherAttributes = listenerConfig.OtherAttributes;
            }
            await _context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool CheckIfReloadIsRequired(EventListenerConfigDto listenerConfig, DbEventListenerConfig config)
    {
        if (config.Data != listenerConfig.Data ||
            config.ApiKey != listenerConfig.ApiKey ||
            config.ApiUrl != listenerConfig.ApiUrl ||
            config.ApiSecret != listenerConfig.ApiSecret ||
            (config.OtherAttributes?.ToString() ?? "") != (listenerConfig.OtherAttributes ?? ""))
        {
            return true;
        }
        return false;
    }

    public async Task<bool> AddOrUpdateEventTargetAsync(EventTargetDto target)
    {
        DbEventTarget? _target = await _context.EventTarget.FirstOrDefaultAsync(c => c.Id == target.Id);
        bool isChanged = false;
        if (_target != null)
        {
            isChanged = CheckIfReloadIsRequired(_target, target);
            _target.EventClass = target.EventClass;
            _target.Type = target.Type;
            _target.IsActive = target.IsActive;
            _target.Attributes = target.Attributes;
        }
        else
        {
            isChanged = true;
            _target = _mapper.Map<DbEventTarget>(target);
            await _context.EventTarget.AddAsync(_target);
        }
        DbReloadListenerEvent _reloadEvent = new DbReloadListenerEvent
        {
            EventName = "Unknown",
            EntityName = "Unknown",
            ChangedEntity = ChangedEntityName.ENT_NAME_EVENT_TARGET,
            CreatedBy = "system",
            CreatedDate = DateTime.UtcNow,
            PrevValues = JsonSerializer.Serialize(_target) // Save previous values
        };
        _context.ReloadListenerEvent.Add(_reloadEvent);

        await _context.SaveChangesAsync();
        return true;
    }

    public bool CheckIfReloadIsRequired(DbEventTarget target, EventTargetDto dto)
    {
        if (target.EventClass != dto.EventClass ||
            target.Type != dto.Type ||
            target.EventClass != dto.EventClass ||
            (target.Attributes?.ToString() ?? "") != (dto.Attributes ?? ""))
        {
            return true;
        }
        return false;
    }

    public async Task<List<EventTargetDto>> GetEventTargetsAsync()
    {
        List<DbEventTarget> _targets = await _context.EventTarget.OrderBy(c => c.Destination).OrderBy(c => c.Id).ToListAsync();
        return _mapper.Map<List<EventTargetDto>>(_targets);
    }

    public async Task<bool> CreateEventListenerAsync(EventListenerCreateDto dto)
    {
        DbEventListener _listener = _mapper.Map<DbEventListener>(dto.Listener);
        DbEventListenerConfig _config = _mapper.Map<DbEventListenerConfig>(dto.EventConfig);
        List<DbEventTarget> _target = _mapper.Map<List<DbEventTarget>>(dto.Targets);

        _listener.EventListenerConfig = _config;
        _listener.EventTargets = _target;

        _listener.CDate = DateTime.UtcNow;
        _listener.MDate = DateTime.UtcNow;
        _config.CDate = DateTime.UtcNow;
        _config.MDate = DateTime.UtcNow;
        _target.ForEach(t =>
        {
            t.CDate = DateTime.UtcNow;
            t.MDate = DateTime.UtcNow;
            t.EventListener = _listener;
        });

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await _context.EventListener.AddAsync(_listener);

            DbReloadListenerEvent _reloadEvent = new DbReloadListenerEvent
            {
                EventName = dto.Listener.EventName,
                EntityName = dto.Listener.EntityName,
                ChangedEntity = ChangedEntityName.ENT_NAME_LISTENER,
                CreatedBy = "system",
                CreatedDate = DateTime.UtcNow,
                PrevValues = "{}"
            };

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create event listener");
            await transaction.RollbackAsync();
            throw;
        }
        return true;
    }

    public async Task<List<EventListenerQueryDto>> GetEventQueriesAsync(int listenerid)
    {
        List<DbEventListenerQuery> _queries = await _context.EventListenerQuery.Where(c => c.EventListenerId == listenerid)
            .OrderBy(c => c.Id)
            .ToListAsync();
        return _mapper.Map<List<EventListenerQueryDto>>(_queries);
    }

    public async Task<bool> CreateEventListenerQueryAsync(EventListenerQueryDto dto)
    {
        DbEventListenerQuery _query = _mapper.Map<DbEventListenerQuery>(dto);
        _query.Id = 0; // We are creating a new one.
        _query.CDate = DateTime.UtcNow;
        _query.MDate = DateTime.UtcNow;
        await _context.EventListenerQuery.AddAsync(_query);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateEventListenerQueryAsync(EventListenerQueryDto dto)
    {
        DbEventListenerQuery? _query = await _context.EventListenerQuery.FirstOrDefaultAsync(c => c.Id == dto.Id);
        if (_query != null)
        {
            if (CheckIfReloadIsRequired(_query, dto))
            {
                DbReloadListenerEvent _reloadEvent = new DbReloadListenerEvent
                {
                    EventName = "Unknown",
                    EntityName = "Unknown",
                    ChangedEntity = ChangedEntityName.ENT_NAME_EVENT_ADDNL_QUERY,
                    CreatedBy = "system",
                    CreatedDate = DateTime.UtcNow,
                    PrevValues = JsonSerializer.Serialize(_query) // Save previous values
                };
                _context.ReloadListenerEvent.Add(_reloadEvent);
            }
            _query.Name = dto.Name;
            _query.Query = dto.Query;
            _query.Description = dto.Description;
            _query.MDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool CheckIfReloadIsRequired(DbEventListenerQuery query, EventListenerQueryDto dto)
    {
        if (query.Name != dto.Name ||
            query.Query != dto.Query ||
            query.Description != dto.Description)
        {
            return true;
        }
        return false;
    }

    public async Task<bool> CreateBulkSyncAsync(BulkSyncCreatorDto dto)
    {
        List<DbEventListener> _dbListener = new List<DbEventListener>();
        foreach (var listener in dto.EventListeners)
        {
            DbEventListener _listener = _mapper.Map<DbEventListener>(listener);
            _listener.Tag = dto.Tag;
            _listener.Color = dto.Color;
            _listener.EventScanStatus = new List<DbEventListenerStatus>();
            _listener.Status = (short)ListenerRunStatus.NOT_RUNNING;
            _listener.RunStatus = (short)ListenerRunStatus.NOT_RUNNING;
            _listener.LastScanTime = 0;
            await AddConfigurations(_listener);
            AddTargets(dto, _listener);
            await AddAdditionalQuery(_listener);
            _listener.CDate = DateTime.UtcNow;
            _listener.MDate = DateTime.UtcNow;
            _listener.Id = 0; // We are creating a new one.
            _dbListener.Add(_listener);
        }
        _context.EventListener.AddRange(_dbListener);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task AddAdditionalQuery(DbEventListener _listener)
    {
        List<DbEventListenerQuery> _queries = _context.EventListenerQuery
            .Where(c => c.EventListenerId == _listener.Id)
            .ToList();
        foreach (var query in _queries)
        {
            _context.Entry(query).State = EntityState.Detached;
            query.Id = 0;
            query.CDate = DateTime.UtcNow;
            query.MDate = DateTime.UtcNow;
            query.EventListenerId = _listener.Id;
            _listener.EventListenerQueries.Add(query);
        }
    }

    private void AddTargets(BulkSyncCreatorDto dto, DbEventListener listener)
    {
        List<DbEventTarget> _targets = new List<DbEventTarget>();
        foreach (var target in dto.EventTargets.Where(t => t.EventListenerId == listener.Id).ToList())
        {
            DbEventTarget _target = _mapper.Map<DbEventTarget>(target);
            _target.CDate = DateTime.UtcNow;
            _target.MDate = DateTime.UtcNow;
            _target.Id = 0; // We are creating a new one.
            _targets.Add(_target);
        }
        listener.EventTargets = _targets;
    }

    private async Task AddConfigurations(DbEventListener listener)
    {
        if (listener.EventListenerConfig == null)
        {
            DbEventListenerConfig? _config = await _context.EventListenerConfig
                .Where(c => c.EventListenerId == listener.Id)
                .FirstOrDefaultAsync();
            // Detach the entity from the context
            if (_config != null)
            {
                _context.Entry(_config).State = EntityState.Detached;
                _config.Id = 0;
                _config.CDate = DateTime.UtcNow;
                _config.MDate = DateTime.UtcNow;
                listener.EventListenerConfig = _config;
            }
        }

        if (listener.EventListenerQueries == null)
        {
            List<DbEventListenerQuery> _queries = await _context.EventListenerQuery
                .Where(c => c.EventListenerId == listener.Id)
                .ToListAsync();
            // Detach the entities from the context
            foreach (var query in _queries)
            {
                _context.Entry(query).State = EntityState.Detached;
                query.Id = 0;
                query.CDate = DateTime.UtcNow;
                query.MDate = DateTime.UtcNow;
            }
            listener.EventListenerQueries = _queries;
        }
    }

    public async Task<bool> ActivateOrDeactivate(int[] listenerIds, bool isActive)
    {
        List<DbEventListener> _listeners = await _context.EventListener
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
                ChangedEntity = ChangedEntityName.ENT_NAME_LISTENER,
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

    public async Task<bool> ActivateEventListenerAsync(string tag)
    {
        List<DbEventListener> _listeners = await _context.EventListener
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
                ChangedEntity = ChangedEntityName.ENT_NAME_LISTENER,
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

    public async Task<bool> ResetEventListenerAsync(int listenerId)
    {
        DbEventListenerStatus? status = await _context.EventListenerStatus
            .Where(s => s.EventListenerId == listenerId)
            .OrderByDescending(s => s.Id)
            .FirstOrDefaultAsync();
        // Detach the entity from the context
        if (status != null)
        {
            _context.Entry(status).State = EntityState.Detached;
            status.Id = 0;
            status.Retry = 0;
            status.Error = null;
            status.CDate = DateTime.UtcNow;
            await _context.EventListenerStatus.AddAsync(status);
        }
        // Reset the status of the listener
        DbEventListener? listener = await _context.EventListener.FirstOrDefaultAsync(c => c.Id == listenerId);
        if (listener != null)
        {
            listener.LastScanTime = 0;
            listener.Status = (short)ListenerRunStatus.NOT_RUNNING;
            listener.RunStatus = (short)ListenerRunStatus.NOT_RUNNING;
            listener.MDate = DateTime.UtcNow;
        }
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<EventTargetDto>> GetAllTargetsAsync()
    {
        List<DbEventTarget> _targets = await _context.EventTarget.ToListAsync();
        return _mapper.Map<List<EventTargetDto>>(_targets);
    }

    public async Task<bool> EnableDisableDestination(int[] destIds, bool status)
    {
        _context.EventTarget
            .Where(t => destIds.Contains(t.Id))
            .ToList()
            .ForEach(t =>
            {
                t.IsActive = status;
                t.MDate = DateTime.UtcNow;
            });
        DbReloadListenerEvent _reloadEvent = new DbReloadListenerEvent
        {
            EventName = "Destupdate",
            EntityName = "Unknown",
            ChangedEntity = ChangedEntityName.ENT_NAME_EVENT_TARGET,
            CreatedBy = "system",
            CreatedDate = DateTime.UtcNow,
            PrevValues = "{}"
        };
        _context.ReloadListenerEvent.Add(_reloadEvent);
        await _context.SaveChangesAsync();
        return true;
    }

}