using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.intg.entity;

namespace corr.integration.importhandler;

public class AcknowledgeSupplierImporter : IAcknowledgeSupplierImporter
{
    private static string ENTITY_NAME = "Supplier";
    private static string EVENT_NAME = "Acknowledge";
    private static string SOURCE = "eflow";
    private bool status = false;
    
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<AcknowledgeSupplierImporter> _logger;
    
    public AcknowledgeSupplierImporter(IServiceScopeFactory serviceScopeFactory, ILogger<AcknowledgeSupplierImporter> logger) {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }
    
    public string GetName()
    {
        return "AcknowledgeSupplierImporter";
    }

    public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
    {
        Importer<AcknoledgementMessageDto> importer = new Importer<AcknoledgementMessageDto>(_serviceScopeFactory);
        return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IAcknowledgeSupplierImportDataHandler));
    }

    public bool IsImporterType(ImportEventHandlerDto eventListener)
    {
        return eventListener.EventName == EVENT_NAME &&
            eventListener.EntityName == ENTITY_NAME &&
            eventListener.Source == SOURCE;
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