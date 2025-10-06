using corr.integration.core.handler;
using corr.integration.intg.entity;
using corr.integration.domain;

namespace corr.integration.exporthandler;

public class FinishedGoodsChangeExporter : IFinishedGoodsChangeExporter
{

    private string EVENT_NAME = "CreateOrUpdate";
    private string ENTITY_NAME = "FinishedGoodsChange";
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<ScheduleExporter> _logger;
    private bool _IsRunning = false;

    public FinishedGoodsChangeExporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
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
            Exporter<FinishedGoodsChangeDto> exporter = new Exporter<FinishedGoodsChangeDto>(_serviceScopeFactory, _logger);
            return await exporter.HandleEvent(eventListener, this, typeof(IFinishedGoodsChangeExportDataHandler));
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error exporting FinishedGoodsChange");
            return ExportStatusCodes.CRITICAL_ERROR;
        }
        finally
        {
            _IsRunning = false;
        }

    }
    public bool IsExporterType(EventListenerDto eventListener)
    {
        return eventListener?.EventName == EVENT_NAME &&
            eventListener?.EntityName == ENTITY_NAME;
    }

    public bool IsRunning()
    {
        return _IsRunning;
    }

    public string GetName()
    {
        return $"{ENTITY_NAME}_{EVENT_NAME}";
    }

    
}