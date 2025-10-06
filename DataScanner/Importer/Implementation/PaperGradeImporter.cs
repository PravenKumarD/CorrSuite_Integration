using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.importhandler;
using corr.integration.intg.entity;

namespace DataScanner.Importer.Implementation
{
    public class PaperGradeImporter : IPaperGradeImporter
    {
private static string ENTITY_NAME = "PaperGrades";
    private static string EVENT_NAME = "CreateOrUpdate";
    private static string SOURCE = "3RDMIS";
    private bool status = false;

    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<PaperGradeImporter> _logger;

    public PaperGradeImporter(IServiceScopeFactory serviceScopeFactory, ILogger<PaperGradeImporter> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public string GetName()
    {
        return "PaperGradeImporter";
    }

    public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
    {
        Importer<PaperGradeInfoDto> importer = new Importer<PaperGradeInfoDto>(_serviceScopeFactory);
        return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IPaperGradeImportDataHandler));
    }

    public bool IsImporterType(ImportEventHandlerDto eventListener)
    {
        return ((eventListener.EventName == EVENT_NAME) && (eventListener.EntityName == ENTITY_NAME)) ? true : false;
    }

    public bool IsStopped()
    {
        return !status;
    }

    public void ResetStatus(bool status)
    {
        this.status = status;
    }
    }
    
}