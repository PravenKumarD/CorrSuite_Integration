using System.Collections.Immutable;
using System.Collections.Specialized;
using System.Linq.Expressions;
using corr.integration.domain;
using corr.integration.exporthandler;
using corr.integration.handler.factory;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using Quartz;
using Quartz.Impl.Matchers;
using Quartz.Xml.JobSchedulingData20;

namespace corr.integration.background.service;


/// <summary>
/// Service that runs a background task to periodically export data.
/// </summary>
public class CorrDataScanner : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<CorrDataScanner> _logger;
    private bool IsRealTimeInitialized = false;

    private List<(string, List<EventListenerWrapper<IEventHandler>>, string)> realTimeGroups;
    private DateTime? lastRealTimeScan = DateTime.UtcNow;
    private Dictionary<string, List<EventListenerDto>> realTimeEventScanners = new Dictionary<string, List<EventListenerDto>>();
    private IScheduler? scheduler = null;

    /// <summary>
    /// Initializes a new instance of the <see cref="CorrDataExportService"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory">The service scope factory to create scopes.</param>
    /// <param name="logger">The logger to log information.</param>
    public CorrDataScanner(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<CorrDataScanner> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    /// <summary>
    /// This method is called when the <see cref="CorrDataExportService"/> is started.
    /// It executes the background task to periodically export data.
    /// </summary>
    /// <param name="stoppingToken">A token that indicates when the background task should stop.</param>
    /// <returns>A task that represents the background operation.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        long counter = 1;
        List<IEventHandler> exportHandlers = new List<IEventHandler>();
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("[{counter}] - Starting Scan at: {time}", counter, DateTimeOffset.Now);
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                if (exportHandlers.Count == 0)
                {
                    List<Type> exporters = ExportHandlerFactory.Instance.GetExporters();
                    foreach (Type exporter in exporters)
                    {
                        IEventHandler? exportHandler = scope.ServiceProvider.GetRequiredService(exporter) as IEventHandler;
                        if (exportHandler != null)
                        {
                            if (exportHandlers.Any(handler => handler == exportHandler))
                            {
                                _logger.LogWarning("Export handler already exists for {exporter}", exporter);
                                continue;
                            }
                            exportHandlers.Add(exportHandler);
                        }
                    }
                }

                IEventListenerHandler eventScanConfigHandler = scope.ServiceProvider.GetRequiredService<IEventListenerHandler>();
                // REAL TIME SYNC PORTION
                if (scheduler == null || scheduler.IsShutdown)
                {
                    IsRealTimeInitialized = false;
                    _logger.LogInformation("IMPORTANT: Initializing Real Time Scanners for the first time...");
                    await InitializeScheduler(eventScanConfigHandler, exportHandlers);
                    IsRealTimeInitialized = true;
                    lastRealTimeScan = DateTime.UtcNow;
                    _logger.LogInformation("IMPORTANT: Initialization Done.");
                }
                else
                {
                    if (lastRealTimeScan != null)
                    {
                        bool reloadNeeded = await eventScanConfigHandler.IsReloadEventListenerNeededAsync(lastRealTimeScan);
                        if (reloadNeeded)
                        {
                            _logger.LogWarning("======>>> New or modified Event Scanners found");
                            if (scheduler != null)
                            {
                                await scheduler.Shutdown(stoppingToken);
                                _logger.LogWarning("IMPORTANT: Scheduler Shutdown Successfully.");
                                realTimeGroups.Clear();
                                realTimeEventScanners.Clear();
                                scheduler = null;
                                _logger.LogWarning("IMPORTANT: Cleared Real Time Groups and Event Scanners. Proceeding with Re-initialization.");
                                await InitializeScheduler(eventScanConfigHandler, exportHandlers);
                                lastRealTimeScan = DateTime.UtcNow;
                                _logger.LogWarning("IMPORTANT: Re-initialized Scheduler with new Event Scanners.");
                            }
                        }
                    }
                }
            }
            _logger.LogInformation("[{counter}] - Completed Scan at: {time}", counter++, DateTimeOffset.Now);

            await GetJobStatuses();
            await Task.Delay(60000, stoppingToken);
        }
    }

    private async Task InitializeScheduler(IEventListenerHandler eventScanConfigHandler, List<IEventHandler> exportHandlers)
    {
        List<EventListenerDto> _eventScanners = await eventScanConfigHandler.GetEventListenerAsync();

        _logger.LogInformation("IMPORTANT: Event Scan Config Groups: {eventScanners}", _eventScanners.Count);

        // Select Distinct GroupNames
        List<string> activeGroups = _eventScanners.Select(scanner => scanner.GroupName).Distinct().ToList();
        _logger.LogInformation("Event Scan Config Groups: {eventScanners}", activeGroups);

        // Create the list of groups and their event handlers
        // List<(string, List<EventListenerWrapper<IEventHandler>>, string)> groups = 
        realTimeGroups = ListenerUtility.GroupListeners(activeGroups, _eventScanners, exportHandlers);

        _logger.LogInformation("IMPORTANT: Groups of Event Handlers Created... {groups}", realTimeGroups.Count);

        NameValueCollection props = new NameValueCollection
        {
            { "quartz.scheduler.instanceName", "RealtimeSyncScheduler" },
            { "quartz.threadPool.type", "Quartz.Simpl.SimpleThreadPool, Quartz" },
            { "quartz.threadPool.threadPriority", "Normal" }
        };

        scheduler = await SchedulerBuilder.Create(props).BuildScheduler();

        realTimeGroups.ForEach(group =>
        {
            Console.WriteLine("--------------------------SCHEDULING GROUP START--------------------------");
            Console.WriteLine($"Scheduling Group: {group.Item1} with Cron: {group.Item3}");
            Console.WriteLine($"Export Handlers: {string.Join(", ", group.Item2.Select(h => h.EventHandler.GetName()))}");
            Console.WriteLine($"handler Count is {group.Item2.Count}");
            Console.WriteLine("--------------------------SCHEDULING GROUP END--------------------------");
            JobDataMap map = new JobDataMap();
            map.Add("GroupName", group.Item1);
            map.Add("ExportHandlers", group.Item2);
            map.Add("Logger", _logger);
            var job = JobBuilder.Create<ScheduledJobWrapper>()
                .UsingJobData(map).Build();
            var trigger = TriggerBuilder.Create()
                    .WithCronSchedule(group.Item3)
                    .UsingJobData(map)
                    .StartNow()
                    .Build();
            scheduler.ScheduleJob(job, trigger).GetAwaiter().GetResult();
            scheduler.Start().GetAwaiter().GetResult();
        });
    }

    public async Task GetJobStatuses()
    {
        if (scheduler == null || scheduler.IsShutdown)
        {
            _logger.LogWarning("Scheduler is not initialized. Cannot get job statuses.");
            return;
        }
        // Get all the job keys
        try {
            var jobGroupNames = await scheduler.GetJobGroupNames();
            _logger.LogInformation("======================== JOBS STATUS REALTIME SYNC ========================");
            foreach (var groupName in jobGroupNames)
            {
                // Get all job keys in the group
                var jobKeys = await scheduler.GetJobKeys(GroupMatcher<JobKey>.GroupEquals(groupName));

                foreach (var jobKey in jobKeys)
                {
                    // Get job detail to inspect job status
                    IJobDetail? jobDetail = await scheduler.GetJobDetail(jobKey);

                    List<string> keys = jobDetail.JobDataMap.Keys.ToList();
                    var jobData = jobDetail.JobDataMap.Values.ToList();

                    int index = keys.IndexOf("ExportHandlers");
                    if (index >= 0)
                    {
                        List<EventListenerWrapper<IEventHandler>> exportHandlers = jobData[1] as List<EventListenerWrapper<IEventHandler>> ?? new List<EventListenerWrapper<IEventHandler>>();
                        if (exportHandlers.Count > 0)
                        {
                            EventListenerDto dto = exportHandlers[0].Listener;
                            _logger.LogInformation("Job {eventName}, {entityName} is scheduled with {handlerCount} handlers for group {groupName}",
                                dto.EventName, dto.EntityName, exportHandlers.Count, dto.GroupName);
                        }
                        else
                        {
                            _logger.LogWarning("No Export Handlers found for Job {jobName}", jobKey.Name);
                        }
                    }
                    // Print the job's key and description
                    Console.WriteLine($"Job: {jobKey.Name}");
                }
            }
            _logger.LogInformation("======================== ============ ========================");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting job statuses from scheduler");
        }
    } 
}
