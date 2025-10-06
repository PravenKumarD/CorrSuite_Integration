using corr.integration.core.handler;
using corr.integration.intg.entity;
using corr.integration.domain;

namespace corr.integration.exporthandler;

public class ReportOrderStatusExporter : IReportOrderStatusExporter
{
    private string EVENT_NAME = "CreateOrUpdate";
    private string ENTITY_NAME = "ReportOrderStatus";
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<ScheduleExporter> _logger;
    private bool _IsRunning = false;

    public ReportOrderStatusExporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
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
            Exporter<ReportOrderStatusDto> exporter = new Exporter<ReportOrderStatusDto>(_serviceScopeFactory, _logger);
            return await exporter.HandleEvent(eventListener, this, typeof(IReportOrderStatusExportDataHandler));
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error exporting ReportOrderStatus");
            return ExportStatusCodes.CRITICAL_ERROR;
        }
        finally
        {
            _IsRunning = false;
        }
    }

    public bool IsExporterType(EventListenerDto eventListenerDto)
    {
        return eventListenerDto?.EventName == EVENT_NAME && 
                eventListenerDto?.EntityName == ENTITY_NAME;
    }

    public bool IsRunning()
    {
        return _IsRunning;
    }

    public string GetName()
    {
        return EVENT_NAME + "_" + ENTITY_NAME;
    }
}