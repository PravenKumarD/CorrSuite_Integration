using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.intg.entity;

namespace corr.integration.importhandler;

public class AcknowledgeRollStockReceiptImporter : IAcknowledgeRollStockReceiptImporter
{
    private static string ENTITY_NAME = "RollStockReceipt";
    private static string EVENT_NAME = "Acknowledge";
    private static string SOURCE = "BCD";
    private bool status = false;
    
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<AcknowledgeRollStockReceiptImporter> _logger;
    
    public AcknowledgeRollStockReceiptImporter(IServiceScopeFactory serviceScopeFactory, ILogger<AcknowledgeRollStockReceiptImporter> logger) {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }
    
    public string GetName()
    {
        return "AcknowledgeRollStockReceiptImporter";
    }

    public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
    {
        Importer<AcknoledgementMessageDto> importer = new Importer<AcknoledgementMessageDto>(_serviceScopeFactory);
        return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IAcknowledgeRollStockReceiptImportDataHandler));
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
