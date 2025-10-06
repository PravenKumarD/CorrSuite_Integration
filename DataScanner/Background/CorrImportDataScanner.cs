
using corr.integration.core.intgrepo;
using corr.integration.handler.factory;
using corr.integration.importhandler;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using corr.integration.metrics.counters;

namespace corr.integration.background.service;


/// <summary>
/// Service that runs a background task to periodically export data.
/// </summary>
public class CorrImportDataScanner : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<CorrImportDataScanner> _logger;
    private bool IsImportInitialized = false;
    private DateTime? lastTimeScaned = DateTime.UtcNow;

    public CorrImportDataScanner(IServiceScopeFactory serviceScopeFactory, ILogger<CorrImportDataScanner> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        long counter = 1;
        List<IImportEventHandler> importHandlers = new List<IImportEventHandler>();
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Starting Import Data Scan at: {time}", DateTimeOffset.Now);
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                if (importHandlers.Count == 0) {
                    List<Type> importers = ImportHandlerFactory.Instance.GetImporters();

                    foreach (Type importer in importers)
                    {
                        IImportEventHandler? importHandler = scope.ServiceProvider.GetRequiredService(importer) as IImportEventHandler;
                        if (importHandler != null)
                        {
                            if (importHandlers.Any(handler => handler == importHandler))
                            {
                                _logger.LogWarning("Import handler already exists for {importer}", importer);
                                continue;
                            }
                            importHandlers.Add(importHandler);
                        }
                    }
                }
                
                IImportEventListenerHandler importConfigHandler = scope.ServiceProvider.GetRequiredService<IImportEventListenerHandler>();
                if (await importConfigHandler.IsReloadEventListenerNeededAsync(lastTimeScaned))
                {
                    //Reset Connection here
                }
                
                if (!IsImportInitialized)
                {

                    IConfiguration configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                    ICommonMetricService commonMetricService = scope.ServiceProvider.GetRequiredService<ICommonMetricService>();
                    List<ImportEventListenerDto> _importEventScanners = await importConfigHandler.GetEventListenerAsync();
                    List<(ImportEventListenerDto, List<(IImportEventHandler, ImportEventHandlerDto)>)> _importEventHandlers = new List<(ImportEventListenerDto, List<(IImportEventHandler, ImportEventHandlerDto)>)>();
                    _importEventScanners.ForEach(listener =>
                    {
                        if (listener.ImportEventHandlers != null)
                        {
                            List<(IImportEventHandler, ImportEventHandlerDto)> _list = new List<(IImportEventHandler, ImportEventHandlerDto)>();
                            listener.ImportEventHandlers.ForEach(eventHandler =>
                            {
                                IImportEventHandler? handler = importHandlers.Where(h => h.IsImporterType(eventHandler)).FirstOrDefault();
                                if (handler != null)
                                {
                                    _list.Add((handler, eventHandler));
                                }
                                else
                                {
                                    _logger.LogWarning("No import handler found for {listener}", listener.ToString());
                                }
                            });
                            _importEventHandlers.Add((listener, _list));
                        }
                    });
                    string? eFlowUrl = configuration.GetValue<string>("eFlow:Server");
                    string? appName = configuration.GetValue<string>("eFlow:ClientName");
                    int retyCount = configuration.GetValue<int>("eFlow:ImportRetryCount");
                    if (retyCount <= 0)
                    {
                        retyCount = 4;
                    }
                    if (!string.IsNullOrEmpty(eFlowUrl))
                    {
                        EFlowHandler eFlowHandler = new EFlowHandler(new Uri(eFlowUrl),
                            appName,
                            _importEventHandlers,
                            commonMetricService,
                            _serviceScopeFactory,
                            _logger, retyCount);
                        eFlowHandler.InitializeService(_serviceScopeFactory);
                    }
                    else
                    {
                        _logger.LogWarning("eFlow URL is not configured");
                    }
                    _logger.LogInformation("Import Event Handlers Created...");
                    IsImportInitialized = true;
                    lastTimeScaned = DateTime.UtcNow;
                }
            }
            Thread.Sleep(10000);
        }
    }
}