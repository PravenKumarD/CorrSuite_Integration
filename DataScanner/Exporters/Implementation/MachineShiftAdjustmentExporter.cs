using corr.integration.core.handler;
using corr.integration.intg.entity;
using corr.integration.domain;

namespace corr.integration.exporthandler;

public class MachineShiftAdjustmentExporter : IMachineShiftAdjustmentExporter
{
    private string EVENT_NAME = "adjustment";
    private string ENTITY_NAME = "Machineshift";
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<ScheduleExporter> _logger;
    private bool _IsRunning = false;

    public string GetName()
    {
        return EVENT_NAME + "_" + ENTITY_NAME;
    }

    public MachineShiftAdjustmentExporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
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
            Exporter<MachineShiftDto> exporter = new Exporter<MachineShiftDto>(_serviceScopeFactory, _logger);
            return await exporter.HandleEvent(eventListener, this, typeof(IMachineShiftAdjustmentExportDataHandler));
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error exporting machine shift adjustments");
            return ExportStatusCodes.CRITICAL_ERROR;
        }
        finally
        {
            _IsRunning = false;
        }
    }
}