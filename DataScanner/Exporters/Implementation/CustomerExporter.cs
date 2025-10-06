using corr.integration.core.handler;
using corr.integration.intg.entity;
using corr.integration.domain;

namespace corr.integration.exporthandler;

public class CustomerExporter : ICustomerExporter
{
    private string EVENT_NAME = "CreateOrUpdate";
    private string ENTITY_NAME = "Customer";
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<ScheduleExporter> _logger;
    private bool _IsRunning = false;

    public string GetName()
    {
        return EVENT_NAME + "_" + ENTITY_NAME;
    }

    public CustomerExporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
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
            _IsRunning = true;
            Exporter<CustomerDto> exporter = new Exporter<CustomerDto>(_serviceScopeFactory, _logger);
            return await exporter.HandleEvent(eventListener, this, typeof(ICustomerExportDataHandler));
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error exporting customers");
            return ExportStatusCodes.CRITICAL_ERROR;
        }
        finally
        {
            _IsRunning = false;
        }
    }
}