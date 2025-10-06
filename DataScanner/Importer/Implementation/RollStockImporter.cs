using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.importhandler;

public class RollStockImporter : IRollStockImporter
{
    private static string ENTITY_NAME = "RollStock";
    private static string EVENT_NAME = "Receipt";
    private static string SOURCE = "integ";
    private bool status = false;
    
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<RollStockImporter> _logger;
    
    public RollStockImporter(IServiceScopeFactory serviceScopeFactory, ILogger<RollStockImporter> logger) {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }
    
    public string GetName()
    {
        return "RollStockReceipt";
    }

    public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
    {
        Importer<ASNRootDto> importer = new Importer<ASNRootDto>(_serviceScopeFactory);
        return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IRollStockImportDataHandler));
    }

    public bool IsImporterType(ImportEventHandlerDto eventListener)
    {
        if (eventListener.EventName.ToLower() == EVENT_NAME.ToLower() && eventListener.EntityName.ToLower() == ENTITY_NAME.ToLower()) {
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