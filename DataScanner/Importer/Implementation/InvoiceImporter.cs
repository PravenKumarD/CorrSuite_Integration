using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.importhandler;

public class InvoiceImporter : IInvoiceImporter
{
    private static string ENTITY_NAME = "invoice";
    private static string EVENT_NAME = "acknowledge";
    private static string SOURCE = "integ";
    private bool status = false;
    
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<InvoiceImporter> _logger;
    
    public InvoiceImporter(IServiceScopeFactory serviceScopeFactory, ILogger<InvoiceImporter> logger) {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }
    
    public string GetName()
    {
        return "InvoiceImporter";
    }

    public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
    {
        Importer<InvoiceDto> importer = new Importer<InvoiceDto>(_serviceScopeFactory);
        return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IInvoiceImportDataHandler));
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