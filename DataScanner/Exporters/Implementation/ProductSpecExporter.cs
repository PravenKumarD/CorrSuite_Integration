using corr.integration.core.handler;
using corr.integration.intg.entity;
using corr.integration.domain;

namespace corr.integration.exporthandler;

public class ProductSpecExporter : IProductSpecExporter
{
    private string EVENT_NAME = "CreateOrUpdate";
    private string ENTITY_NAME = "ItemSpec";
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<ScheduleExporter> _logger;
    private bool _IsRunning = false;

    public string GetName()
    {
        return EVENT_NAME + "_" + ENTITY_NAME;
    }

    public ProductSpecExporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public bool IsExporterType(EventListenerDto eventScanConfig)
    {
        return eventScanConfig.EventName.ToLower() == EVENT_NAME.ToLower() &&
            eventScanConfig.EntityName.ToLower() == ENTITY_NAME.ToLower();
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
            _IsRunning = true;
            Exporter<ProductSpecDto> exporter = new Exporter<ProductSpecDto>(_serviceScopeFactory, _logger);            
            return await exporter.HandleEvent(eventListener, this, typeof(IProductSpecExportDataHandler));
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error exporting ProductSpecs");
            return ExportStatusCodes.CRITICAL_ERROR;
        }
        finally
        {
            _IsRunning = false;
        }
    }
}