using corr.integration.intg.entity;
using corr.integration.domain;
using corr.integration.core.handler;

namespace corr.integration.exporthandler;

public class InventoryBalanceExporter : IInventoryBalanceExporter
{
    private string EVENT_NAME = "CreateOrUpdate";
    private string ENTITY_NAME = "Inventorybalance";
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<ScheduleExporter> _logger;
    private bool _IsRunning = false;

    public string GetName()
    {
        return EVENT_NAME + "_" + ENTITY_NAME;
    }

    public InventoryBalanceExporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public bool IsExporterType(EventListenerDto eventScanConfig)
    {
        return eventScanConfig.EventName == EVENT_NAME &&
            eventScanConfig.EntityName == ENTITY_NAME;
    }

    public bool IsRunning()
    {
        return _IsRunning;
    }

    public async Task<int> HandleEvent(EventListenerDto eventListener)
    {
        if (_IsRunning)
        {
            return ExportStatusCodes.ALREADY_RUNNING;
        }
        try
        {
            Exporter<InventoryBalanceDto> exporter = new Exporter<InventoryBalanceDto>(_serviceScopeFactory, _logger);
            return await exporter.HandleEvent(eventListener, this, typeof(IInventoryBalanceExportDataHandler));
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error exporting Inventory balance");
            return ExportStatusCodes.CRITICAL_ERROR;
        }
        finally
        {
            _IsRunning = false;
        }
    }
}