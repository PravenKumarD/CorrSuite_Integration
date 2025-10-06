using System.Text.Json;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.interceptor;
using corr.integration.common.model;
using corr.integration.core.handler;
using corr.integration.core.intgrepo;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using corr.integration.metrics.counters;
using domain.DomainObjects.IntgEntity;
using EFI.COM.OAGIS.V4;

namespace corr.integration.exporthandler;

public class Exporter<T> where T : IPlantEntity
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private ILogger<ScheduleExporter> _logger;
    public Exporter(IServiceScopeFactory serviceScopeFactory, ILogger<ScheduleExporter> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }
    public async Task<int> HandleEvent(EventListenerDto eventListener, IEventHandler eventHandler, Type serviceType)
    {
        int returnStatus = ExportStatusCodes.UNKNOWN;
        try {
            using(var scope = _serviceScopeFactory.CreateScope()) {
                // Check if it is ok to run now. Use groupname
                var scanConfig = scope.ServiceProvider.GetRequiredService<IEventListenerHandler>();
                var metricService = scope.ServiceProvider.GetRequiredService<ICommonMetricService>();
                var intgMsgHandler = scope.ServiceProvider.GetRequiredService<IIntegrationMessageHandler>();
                var automator = scope.ServiceProvider.GetRequiredService<IAutomator<T>>();
                var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                var topicMap = scope.ServiceProvider.GetRequiredService<ITopicMapHandler>();
                var importMessageRepo = scope.ServiceProvider.GetRequiredService<IImportMessageRepo>();
                var contextAccessor = scope.ServiceProvider.GetRequiredService<IImportAcknowledgeHandlerContextAccessor>();
                // Check the latest status of the event listener
                EventListenerDto fromDb = await scanConfig.GetEventListenerByIdAsync(eventListener.Id);
                if (fromDb == null || !fromDb.IsActive)
                {
                    _logger.LogInformation("IMPORTANT: Event listener {eventName} is stopped or not found. Skipping export.", eventListener.EventName);
                    return ExportStatusCodes.STOPPED;
                }


                // Read configuration "MultiPlantEnabled"
                bool multiPlantEnabled = configuration.GetValue<bool>("MultiPlantEnabled");
                Dictionary<string, string> topicMapConfig = new Dictionary<string, string>();
                if (multiPlantEnabled) {
                    List<TopicMapDto> topicMaps = topicMap.GetTopicMapAsync().GetAwaiter().GetResult().Data;
                    foreach (var topic in topicMaps) {
                        if (!topicMapConfig.ContainsKey(topic.PlantId)) {
                            topicMapConfig.Add(topic.PlantId, topic.TopicName);
                        }
                    }
                }

                IExportDataHandler<T> handler = (IExportDataHandler<T>) scope.ServiceProvider.GetRequiredService(serviceType);
                EventListenerStatusDto? scanStatus = null;
                try
                {
                    bool allCompleted = false;
                    bool retryExceeded = false;
                    var exportTransaction = new ExportTransactionDto();
                    do
                    {
                        scanStatus = await scanConfig.GetEventListenerStatusAsync(eventListener);

                        if (scanStatus == null)
                        {
                            scanStatus = new EventListenerStatusDto()
                            {
                                EventListenerId = eventListener.Id,
                                LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                                Count = 0,
                                Pointer = 0
                            };
                        }
                        else if (scanStatus.Retry > AllConstants.LISTENER_MAX_RETRY_COUNT)
                        {
                            retryExceeded = true;
                            _logger.LogError($"Retry count exceeded for {eventListener.EntityName} - {eventListener.EventName}");
                            return ExportStatusCodes.ERROR;
                        }
                        
                        contextAccessor.Current = new ImportAcknowledgeHandlerContext()
                            {
                                ImportMessageRepo = importMessageRepo
                            };
                        List<ExportData<T>> entities = eventListener.BulkSync ?
                            await handler.GetBulkDataForExport(eventListener, scanStatus, exportTransaction) :
                            await handler.GetDataForExport(eventListener, scanStatus, exportTransaction);

                        if (entities.Count > 0)
                        {
                            try
                            {
                                await ExportData(eventListener, entities, intgMsgHandler, automator, multiPlantEnabled, topicMapConfig);
                                // Call Post Processor
                                try
                                {
                                    if (eventListener.BulkSync)
                                    {
                                        await handler.ProcessBulkPostExport(eventListener, scanStatus, entities);
                                    }
                                    else
                                    {
                                        await handler.ProcessPostExport(eventListener, scanStatus, entities);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError(ex, "Error processing post export");
                                    _logger.LogError("Ignoring and continuing business as usual. Since export is successful, it will be marked as success");
                                }
                                scanStatus.Status = ExportStatusCodes.SUCCESS;
                                scanStatus.Error = string.Empty;
                                scanStatus.Retry = 0;

                                scanStatus.Pointer = exportTransaction.TransactionCount > 0 ? scanStatus.Pointer + exportTransaction.TransactionCount : scanStatus.Pointer + entities.Count;
                                scanStatus.Count = exportTransaction.TransactionCount > 0 ? exportTransaction.TransactionCount : entities.Count;
                                scanStatus.Id = 0;
                                scanStatus.CDate = DateTime.Now.ToUniversalTime();
                                scanStatus.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                            }
                            catch (Exception ex)
                            {
                                scanStatus.Status = ExportStatusCodes.ERROR;
                                scanStatus.Retry++;
                                scanStatus.Id = 0;
                                scanStatus.Error = ex.ToString();
                                scanStatus.CDate = DateTime.Now.ToUniversalTime();
                                scanStatus.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                                if (scanStatus.Retry > AllConstants.LISTENER_MAX_RETRY_COUNT)
                                {
                                    retryExceeded = true;
                                    _logger.LogError($"Retry count exceeded for {eventListener.EntityName} - {eventListener.EventName}");
                                }
                            }

                            await scanConfig.SaveEventListenerStatusAsync(scanStatus);
                        }
                        else
                        {
                            allCompleted = true;
                            if (eventListener.BulkSync)
                            {
                                if (eventListener.Tag != ExportListenerTag.EXPORT_TAG_INITIAL_SEED)
                                {
                                    eventListener.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                                    eventListener.Status = (short)ListenerRunStatus.BULK_ARCHIEVED_AFTER_SUCCESS;
                                    eventListener.RunStatus = ListenerRunStatus.BULK_ARCHIEVED_AFTER_SUCCESS;
                                }
                                else
                                {
                                    eventListener.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                                    eventListener.Status = (short)ListenerRunStatus.BULK_COMPLETED;
                                    eventListener.RunStatus = ListenerRunStatus.BULK_COMPLETED;
                                }
                            }
                            else
                            {
                                eventListener.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                                eventListener.RunStatus = ListenerRunStatus.WAIT_FOR_DEPENDENCY;
                                eventListener.Status = (short)ListenerStatus.CURRENTLY_RUNNING;
                                if (!string.IsNullOrEmpty(scanStatus.Error))
                                {
                                    scanStatus.Status = ExportStatusCodes.SUCCESS;
                                    scanStatus.Error = string.Empty;
                                    scanStatus.Retry = 0;
                                    scanStatus.Id = 0;
                                    scanStatus.CDate = DateTime.Now.ToUniversalTime();
                                    scanStatus.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                                    await scanConfig.SaveEventListenerStatusAsync(scanStatus);
                                }
                            }
                            await scanConfig.UpdateEventListener(eventListener);
                        }
                        _logger.LogInformation($"Exporting {entities.Count} {eventListener.EntityName} to {eventListener.Destination} .... ");
                        metricService.ReportExportData(eventHandler.GetName(), true);
                        if (eventListener.GroupName != AllConstants.LISTENER_GROUP_NONE)
                        {
                            _logger.LogInformation($"Taking a nap before next batch for {eventListener.EntityName} - {eventListener.EventName}");
                            // Give some sleep between runs if configured
                            if (eventListener.NapTime > 0)
                            {
                                await Task.Delay(eventListener.NapTime);
                            }
                        }
                    } while (eventListener.GroupName != AllConstants.LISTENER_GROUP_NONE
                             && !allCompleted
                             && !retryExceeded);
                    _logger.LogInformation($"Exited the loop for {eventListener.EntityName} - {eventListener.EventName} with allCompleted: {allCompleted}, retryExceeded: {retryExceeded} and GroupName: {eventListener.GroupName}");         
                    if (allCompleted)
                    {
                        returnStatus = ExportStatusCodes.SUCCESS;
                    }
                    else
                    {
                        returnStatus = ExportStatusCodes.ERROR;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error getting scan status for  {eventListener.EntityName} - {eventListener.EventName}");
                    metricService.ReportExportData(eventHandler.GetName(), false);
                    // Report the error
                    if (scanStatus != null)
                    {
                        scanStatus.Status = ExportStatusCodes.ERROR;
                        scanStatus.Retry++;
                        scanStatus.Id = 0;
                        scanStatus.Error = ex.ToString();
                        scanStatus.CDate = DateTime.Now.ToUniversalTime();
                        scanStatus.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                        if (scanStatus.Retry > AllConstants.LISTENER_MAX_RETRY_COUNT)
                        {
                            _logger.LogError($"Retry count exceeded for {eventListener.EntityName} - {eventListener.EventName}");
                        }
                        await scanConfig.SaveEventListenerStatusAsync(scanStatus);
                        eventListener.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                        eventListener.RunStatus = ListenerRunStatus.CURRENTLY_RUNNING;
                        eventListener.Status = (short)ListenerStatus.CURRENTLY_RUNNING;
                        await scanConfig.UpdateEventListener(eventListener);
                    }
                    else
                    {
                        _logger.LogError($"Scan status is null for {eventListener.EntityName} - {eventListener.EventName}. Cannot update status.");
                    }
                }
            }
            return returnStatus;
        } finally {
            _logger.LogInformation($"Exporting data completed for {eventListener.EntityName} - {eventListener.EventName}");
        }
    }

    private async Task ExportData(EventListenerDto eventlistener, List<ExportData<T>> _entities, IIntegrationMessageHandler intgMsgHandler,
        IAutomator<T> automator, bool sendAllPlantsToSameTopic, Dictionary<string, string> topicMapConfig) {
        if (_entities.Count > 0) {
            _entities.ForEach(e => {
                if (e?.Data != null && string.IsNullOrEmpty(e.Data.PlantId)) {
                    e.Data.PlantId = "none";
                }
            });
        } else {
            return;
        }

        var validEntities = _entities.Where(e => e?.Data != null).ToList();

        if (!validEntities.Any())
        {
            _logger.LogInformation("No Valid Entities found to be exported. Skipping the Export in this batch");
            return;
        }
        List<Dictionary<string, List<ExportData<T>>>> grouped = new List<Dictionary<string, List<ExportData<T>>>>();
        if (sendAllPlantsToSameTopic) {
            grouped = GroupEntitiesByPlantId(_entities);
        } else {
            grouped.Add(new Dictionary<string, List<ExportData<T>>> {
                { "none", _entities }
            });
        }
        for (int k = 0; k < grouped.Count; k++) {
            var group = grouped[k];
            var plantId = group.Keys.First();
            var entities = group[plantId];
            for (int i = 0; i < eventlistener?.EventTargets?.Count; i++) {
                EventTargetDto target = eventlistener.EventTargets[i];
                if (!target.IsActive)
                {
                    _logger.LogInformation("Skipping inactive target {target} for event listener {eventListener}", target.Destination, eventlistener.EventName);
                    continue;
                }
                IntegrationMessage message = new IntegrationMessage() {
                    EventListenerId = eventlistener.Id,
                    Payload = JsonSerializer.Serialize(entities),
                    Destination = target.Destination,
                    CorrelationId = Guid.NewGuid().ToString(),
                    BodId = Guid.NewGuid().ToString(),
                    Source = "Corr",
                    Priority = 1,
                    Type = MessageType.SYNC,
                    CreationTime = DateTime.Now.ToUniversalTime(),
                    Status = IntegrationMessageStatus.New
                };
                message = await intgMsgHandler.Save(message);

                Dictionary<string, string>? attributes;
                if (!string.IsNullOrEmpty(target.Attributes)) {
                    attributes = JsonSerializer.Deserialize<Dictionary<string, string>>(target.Attributes);
                } else {
                    attributes = new Dictionary<string, string>();      
                }

                string topic = string.Empty;
                if (target.Type == AllConstants.DESTINATION_TYPE_EFLOW && attributes != null) {
                    if (attributes.ContainsKey(plantId)) {
                        // In this case, attribute configuration
                        // Holds the topic name corresponding to the plant ID
                        topic = attributes[plantId];
                    } else if (attributes.ContainsKey("topic")) {
                        topic = attributes["topic"];
                        // Plant ID is mapped to topic prefix.
                        // Attribute configuration should be done as {0}.X.X.1 format
                        if (topicMapConfig != null && topicMapConfig.ContainsKey(plantId)) {
                            topic = string.Format(topic, topicMapConfig[plantId]);
                        } else {
                            topic = string.Format(topic, plantId);
                        }
                    } else {
                        _logger.LogWarning("No topic found for eflow target. Sending to default topic");
                        topic = AllConstants.DEFAULT_TOPIC;
                    }
                }
                string receiver = string.Empty;
                if (target.Type == AllConstants.DESTINATION_TYPE_EFLOW && attributes != null) {
                    if (attributes.ContainsKey("schemeAgencyID")) {
                        receiver = attributes["schemeAgencyID"];
                    } else {
                        _logger.LogWarning("No schemeAgencyID found for eflow target. Assigning default schemeAgencyID");
                        receiver = AllConstants.DEFAULT_schemeAgencyID;
                    }
                }

                AutomatorRequest<T> request = new AutomatorRequest<T>() {
                    Data = entities,
                    EventClass = target.EventClass,
                    CorrelationId = message.CorrelationId,
                    BodId = message.BodId,
                    Destination = target.Destination,
                    Topic = topic,
                    Attributes = target.Attributes,
                    Source = "Corr",
                    Creationtime = message.CreationTime,                    
                    Receiver = receiver,
                };
                try {
                    AutomatorResponse<T> resp = await automator.SendToAutomator(request);
                    await intgMsgHandler.UpdateStatus(message.Id, IntegrationMessageStatus.SuccessfullyProcessed, null);
                } catch (IntegrationError ex) {
                    _logger.LogError(ex, "Error sending data to automator");
                    await intgMsgHandler.UpdateStatus(message.Id, IntegrationMessageStatus.FailedToDispatch, ex);
                    throw;
                } catch (Exception ex) {
                    _logger.LogError(ex, "Error sending data to automator");
                    await intgMsgHandler.UpdateStatus(message.Id, IntegrationMessageStatus.FailedToDispatch, ex);
                    throw new IntegrationError(ex.Message, ErrorCode.AUTOMATOR_GENERIC_FAILURE);
                }
            }
        }
    }

  private List<Dictionary<string, List<ExportData<T>>>> GroupEntitiesByPlantId(List<ExportData<T>> entities) {
    var grouped = entities.GroupBy(e => e.Data.PlantId).Select(g => g.ToList()).ToList();
    List<Dictionary<string, List<ExportData<T>>>> result = new List<Dictionary<string, List<ExportData<T>>>>();
    
    foreach (var group in grouped) {
        var dict = new Dictionary<string, List<ExportData<T>>>();
        dict.Add(group.First().Data.PlantId, group);
        result.Add(dict);
    }
    return result;
}
}