using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;

namespace corr.integration.importhandler;

/*
 * This interface is used to handle import events.
 */ 
public interface IImportEventHandler {
    /**
    * Implementation to import the data. This should be implemented by the concrete class
    * @param importEvent - The import event configuration
    * @return - The status of the import. Refer to ImportStatusCodes for the status codes
    */
    Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message);

   /**
    * Check if the event listener is of the type that this importer can handle. 
    *    This will be called by the framework and if response is true, this handler is considered for the import
    * @param eventListener - The event listener configuration
    * @return - True if the event listener is of the type that this importer can handle
    */
    bool IsImporterType(ImportEventHandlerDto eventListener);
    string GetName();
    bool IsStopped();
    void ResetStatus(bool status);
}