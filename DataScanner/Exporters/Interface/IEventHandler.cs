using corr.integration.intg.entity;

namespace corr.integration.exporthandler;

public interface IEventHandler
{
    /**
    * Implementation to export the data. This should be implemented by the concrete class
    * @param eventListener - The event listener configuration
    * @return - The status of the export. Refer to ExportStatusCodes for the status codes
    */
    Task<int> HandleEvent(EventListenerDto eventListener);
    /**
    * Check if the event listener is of the type that this exporter can handle. 
    *    This will be called by the framework and if response is true, this handler is considered for the export
    * @param eventListener - The event listener configuration
    * @return - True if the event listener is of the type that this exporter can handle
    */
    bool IsExporterType(EventListenerDto eventListener);
    /**
    * Check if the exporter is currently running
    * @return - True if the exporter is currently running
    */
    bool IsRunning();
    /**
    * Get the name of the exporter
    * @return - The name of the exporter. It is event_name, entity_name, destination combination of the exporter
    */
    string GetName();
}