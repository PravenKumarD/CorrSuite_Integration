using System.Collections.Specialized;
using corr.integration.exporthandler;
using corr.integration.handler.factory;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using Quartz;
using Quartz.Impl.Matchers;

namespace corr.integration.background.service;


/// <summary>
/// Service that runs a background task to periodically export data.
/// </summary>
public class CorrBulkDataScanner : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<CorrBulkDataScanner> _logger;

    private List<(string, List<EventListenerWrapper<IEventHandler>>, string)> realTimeGroups;
    private IScheduler? bulkScheduler = null;
    private bool IsBulkSyncInitialized = false;

    /// <summary>
    /// Initializes a new instance of the <see cref="CorrDataExportService"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory">The service scope factory to create scopes.</param>
    /// <param name="logger">The logger to log information.</param>
    public CorrBulkDataScanner(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<CorrBulkDataScanner> logger)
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
                // **** SECTION FOR BULK SYNC ****
                // For bulk sync look for the not started listener everytime and start them.
                // Check if there is any Bulk import is pending.
                _logger.LogInformation("Checking for Bulk Import...");
                List<EventListenerDto> _bulkEventScanners = await eventScanConfigHandler.GetBulkEventListenerAsync(IsBulkSyncInitialized);

                // Initialize the ulk sync scheduler after retrieving the bulk event scanners.
                // We have a flag passed to decide whether to include the listeners that are in running state or not.
                // Only fors the first time we need to cinclude the listeners with running state.

                if (bulkScheduler == null || bulkScheduler.IsShutdown)
                {
                    if (bulkScheduler != null)
                    {
                        _logger.LogWarning("Bulk Scheduler is already initialized, But it is shutdown. Reinitializing...");
                    }
                    IsBulkSyncInitialized = false;
                    NameValueCollection props = new NameValueCollection
                    {
                        { "quartz.scheduler.instanceName", "BulkSyncScheduler" },
                        { "quartz.threadPool.type", "Quartz.Simpl.SimpleThreadPool, Quartz" },
                        { "quartz.threadPool.threadPriority", "Normal" }
                    };
                    _logger.LogInformation("Initializing Bulk Scheduler...");
                    bulkScheduler = await SchedulerBuilder.Create(props).BuildScheduler();
                    _logger.LogInformation("Bulk Scheduler Initialized Successfully.");
                    IsBulkSyncInitialized = true;
                }

                if (_bulkEventScanners.Count > 0)
                {
                    List<string> activeGroups = _bulkEventScanners.Select(scanner => scanner.GroupName).Distinct().ToList();
                    List<(string, List<EventListenerWrapper<IEventHandler>>, string)> groups =
                        ListenerUtility.GroupListeners(activeGroups, _bulkEventScanners, exportHandlers);

                    groups.ForEach(group =>
                    {
                        JobDataMap map = new JobDataMap();
                        map.Add("GroupName", group.Item1);
                        map.Add("ExportHandlers", group.Item2);
                        map.Add("Logger", _logger);
                        var job = JobBuilder.Create<ScheduledJobWrapper>()
                            .UsingJobData(map)
                            .Build();
                        var trigger = TriggerBuilder.Create()
                                .WithCronSchedule(group.Item3)
                                .UsingJobData(map)
                                .StartNow()
                                .Build();
                        bulkScheduler.ScheduleJob(job, trigger).GetAwaiter().GetResult();
                        bulkScheduler.Start().GetAwaiter().GetResult();
                        Console.WriteLine("Job Key is " + trigger.JobKey);
                    });
                }
                else if (bulkScheduler != null)
                {
                    _logger.LogInformation("Bulk Scheduler is already initialized.");
                    await GetJobStatuses();
                }
            }
            _logger.LogInformation("[{counter}] - Completed Scan at: {time}", counter++, DateTimeOffset.Now);

            await Task.Delay(60000, stoppingToken);
        }
    }

    public async Task GetJobStatuses()
    {
        if (bulkScheduler == null || bulkScheduler.IsShutdown)
        {
            _logger.LogWarning("Scheduler is not initialized. Cannot get job statuses.");
            return;
        }
        // Get all the job keys
        try
        {
            var jobGroupNames = await bulkScheduler.GetJobGroupNames();
            _logger.LogInformation("======================== JOBS STATUS BULK SYNC ========================");
            foreach (var groupName in jobGroupNames)
            {
                // Get all job keys in the group
                var jobKeys = await bulkScheduler.GetJobKeys(GroupMatcher<JobKey>.GroupEquals(groupName));

                foreach (var jobKey in jobKeys)
                {
                    // Get job detail to inspect job status
                    IJobDetail? jobDetail = await bulkScheduler.GetJobDetail(jobKey);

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
            _logger.LogError(ex, "Error getting job statuses from the scheduler.");
        }
    }
}
