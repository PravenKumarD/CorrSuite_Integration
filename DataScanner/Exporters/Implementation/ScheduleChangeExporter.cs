using corr.integration.intg.entity;
using corr.integration.domain;
using corr.integration.core.handler;

namespace corr.integration.exporthandler;


public class ScheduleChangeExporter : IScheduleChangeExporter
{
    private string EVENT_NAME = "Changes";
    private string ENTITY_NAME = "Schedule";

    public string GetName() {
        return EVENT_NAME + "_" + ENTITY_NAME;
    }

    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<ScheduleExporter> _logger;
    private bool _IsRunning = false;

    public ScheduleChangeExporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public bool IsExporterType(EventListenerDto eventScanConfig) {
        return eventScanConfig.EventName == EVENT_NAME && 
                eventScanConfig.EntityName == ENTITY_NAME;
    }

    public bool IsRunning() {
        return _IsRunning;
    }

    public async Task<int> HandleEvent(EventListenerDto eventListener)
    {
        if (_IsRunning) {
            return ExportStatusCodes.ALREADY_RUNNING;
        }
        try {
            _IsRunning = true;
            Exporter<ScheduleDto> exporter = new Exporter<ScheduleDto>(_serviceScopeFactory, _logger);
            return await exporter.HandleEvent(eventListener, this, typeof(IScheduleChangeExportDataHandler));
        } catch (Exception ex) {
            _logger.LogCritical(ex, "Error exporting schedule changes");
            return ExportStatusCodes.ERROR;
        } finally {
            _IsRunning = false;
        }
    }
}