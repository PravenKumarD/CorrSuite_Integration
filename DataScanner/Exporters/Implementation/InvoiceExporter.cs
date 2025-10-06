using corr.integration.core.handler;
using corr.integration.intg.entity;
using corr.integration.domain;

namespace corr.integration.exporthandler;

public class InvoiceExporter : IInvoiceExporter
{
    private string EVENT_NAME = "NewInvoice,FailedInvoice";
    private string ENTITY_NAME = "Invoice";
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<ScheduleExporter> _logger;
    private bool _IsRunning = false;

    public string GetName()
    {
        return EVENT_NAME + "_" + ENTITY_NAME;
    }

    public InvoiceExporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public bool IsExporterType(EventListenerDto eventScanConfig)
    {
        return EVENT_NAME.Contains(eventScanConfig.EventName)  &&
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
            Exporter<InvoiceDto> exporter = new Exporter<InvoiceDto>(_serviceScopeFactory, _logger);
            return await exporter.HandleEvent(eventListener, this, typeof(IInvoiceExportDataHandler));
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error exporting Invoices");
            return ExportStatusCodes.CRITICAL_ERROR;
        }
        finally
        {
            _IsRunning = false;
        }
    }
}