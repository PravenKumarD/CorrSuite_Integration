using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.intg.entity;

namespace corr.integration.importhandler;

public class AcknowledgeItemMasterImporter : IAcknowledgeItemMasterImporter
{
    private static string ENTITY_NAME = "ItemMaster";
    private static string EVENT_NAME = "Acknowledge";
    private static string SOURCE = "AC4D";
    private bool status = false;
    
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<AcknowledgeItemMasterImporter> _logger;
    
    public AcknowledgeItemMasterImporter(IServiceScopeFactory serviceScopeFactory, ILogger<AcknowledgeItemMasterImporter> logger) {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }
    
    public string GetName()
    {
        return "AcknowledgeItemMasterImporter";
    }

    public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
    {
        Importer<AcknoledgementMessageDto> importer = new Importer<AcknoledgementMessageDto>(_serviceScopeFactory);
        return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IAcknowledgeItemMasterImportDataHandler));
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