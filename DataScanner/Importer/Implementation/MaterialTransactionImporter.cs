using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.importhandler;

public class MaterialTransactionImporter : IMaterialTransactionImporter
{
    private static string ENTITY_NAME = "MaterialTransaction";
    private static string EVENT_NAME = "CreateOrUpdate";
    private static string SOURCE = "AC4D";
    private bool status = false;
    
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<MaterialTransactionImporter> _logger;
    
    public MaterialTransactionImporter(IServiceScopeFactory serviceScopeFactory, ILogger<MaterialTransactionImporter> logger) {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }
    
    public string GetName()
    {
        return "MaterialTransactionImporter";
    }

    public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
    {
        Importer<LoadTagDto> importer = new Importer<LoadTagDto>(_serviceScopeFactory);
        return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IMaterialTransactionDataHandler));
    }

    public bool IsImporterType(ImportEventHandlerDto eventListener)
    {
        if (eventListener.EventName == EVENT_NAME && eventListener.EntityName == ENTITY_NAME) {
            return true;
        } 
        else {
            return false;
        }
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