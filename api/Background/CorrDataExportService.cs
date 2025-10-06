namespace corr.integration.background.service;


/// <summary>
/// Service that runs a background task to periodically export data.
/// </summary>
public class CorrDataExportService : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<CorrDataExportService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CorrDataExportService"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory">The service scope factory to create scopes.</param>
    /// <param name="logger">The logger to log information.</param>
    public CorrDataExportService(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<CorrDataExportService> logger)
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
        // long counter = 1;
        // while (!stoppingToken.IsCancellationRequested)
        // {
        //     _logger.LogInformation("[{counter}] - Worker running at: {time}", counter, DateTimeOffset.Now);
        //     using (var scope = _serviceScopeFactory.CreateScope())
        //     {
        //         IDataExporter dataExporter = scope.ServiceProvider.GetRequiredService<IDataExporter>();
        //         await dataExporter.CheckAndExportData();
        //     }
        //     _logger.LogInformation("[{counter}] - Worker completed at: {time}", counter++, DateTimeOffset.Now);
        //     await Task.Delay(1000, stoppingToken);
        // }
    }
}
