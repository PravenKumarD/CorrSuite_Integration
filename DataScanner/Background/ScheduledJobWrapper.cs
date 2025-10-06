using corr.integration.domain;
using corr.integration.exporthandler;
using corr.integration.intg.entity;

using Quartz;

namespace corr.integration.background.service;

public class ScheduledJobWrapper : IJob
{
    ILogger? _logger = null;
    public async Task Execute(IJobExecutionContext context)
    {
        Console.WriteLine("Executing the JOb At " + DateTime.Now);
        try
        {
            _logger = (ILogger) context.JobDetail.JobDataMap.Get("Logger");
            _logger?.LogInformation("Executing scheduled job");
            List<EventListenerWrapper<IEventHandler>> exportHandlers = 
                (List<EventListenerWrapper<IEventHandler>>) context.JobDetail.JobDataMap.Get("ExportHandlers");
            string? groupName = context.JobDetail.JobDataMap.GetString("GroupName");

            bool isBulkImporter = false;
            for (int i = 0; i < exportHandlers.Count; i++)
            {
                _logger.LogInformation("--------------------------SCHEDULING GROUP EXECUTION START--------------------------");
                _logger.LogInformation($"Scheduling Group: {groupName}");
                _logger.LogInformation($"Bulk Sync: {exportHandlers[i].Listener.BulkSync}");
                _logger.LogInformation($"Export Handlers: {exportHandlers[i].EventHandler.GetName()}");
                _logger.LogInformation("--------------------------SCHEDULING GROUP EXECUTION END--------------------------");
                IEventHandler exporter = exportHandlers[i].EventHandler;
                EventListenerDto listener = exportHandlers[i].Listener;
                var alreadyRunningExporter = exportHandlers.FirstOrDefault(eh => eh.Listener.BulkSync && eh.EventHandler.IsRunning());
                if (exporter.IsRunning() || (alreadyRunningExporter != null))
                {
                    _logger?.LogWarning("IMPORTANT: Export handler already running for *** {exporter} ***", exporter.IsRunning() ? listener.EntityName : alreadyRunningExporter.Listener.EntityName);
                    continue;
                }
                else
                {
                    try
                    {
                        _logger?.LogInformation("IMPORTANT: Exporting {groupName}-, ************* {eventname}-{exporter}", groupName, listener.EventName, listener.EntityName);
                        int status = await exporter.HandleEvent(listener);
                        if (status == ExportStatusCodes.CRITICAL_ERROR)
                        {
                            _logger?.LogCritical("IMPORTANT: Critical error exporting *** {exporter} ***", listener.EntityName);
                        }
                        if (status == ExportStatusCodes.BULK_COMPLETED)
                        {
                            _logger?.LogInformation("IMPORTANT: Bulk Exort completed for {exporter}", listener.EntityName);
                        }
                        else if (status == ExportStatusCodes.STOPPED)
                        {
                            _logger?.LogInformation("IMPORTANT: Export is stopped for {exporter}", listener.EntityName);
                        }
                        else
                        {
                            _logger?.LogInformation("IMPORTANT: Export completed for {exporter}", listener.EntityName);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogCritical(ex, "Error exporting {exporter}", listener.EntityName);
                    }
                }
                isBulkImporter = listener.BulkSync;
            }
            if (isBulkImporter)
            {
                _logger?.LogInformation("Bulk import completed for {groupName}. Killing the job now.", groupName);
                await context.Scheduler.DeleteJob(context.JobDetail.Key);
                // await context.Scheduler.Shutdown();
                _logger?.LogInformation("Job deleted successfully");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error executing job Will continue anyway...: " + ex.Message);
        }
        finally
        {
            _logger?.LogInformation("Finished executing scheduled job");
        }
    }
}