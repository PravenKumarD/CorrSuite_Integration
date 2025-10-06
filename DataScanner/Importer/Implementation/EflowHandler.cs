using System.Text.Json;
using System.Threading.Tasks;
using com.efi.eflow.netclient.api;
using com.efi.eflow.netclient.data;
using com.efi.eflow.netclient.exception;
using corr.integration.background.service;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.core.intgrepo;
using corr.integration.intg.entity;
using corr.integration.metrics.counters;

namespace corr.integration.importhandler;

public class EFlowHandler : IEFlowHandler
{
    private ILogger<CorrImportDataScanner> _logger;
    Uri eFlowUri;
    long tenantId = 1;
    string appName;
    private List<IImportEventHandler> messageConsumers = new List<IImportEventHandler>();
    eFlowClient EFlowClient;
    ICommonMetricService _commonMetricService;
    IServiceScopeFactory _serviceScopeFactory;
    List<(ImportEventListenerDto, List<(IImportEventHandler, ImportEventHandlerDto)>)> _importEventHandlers;
    
    int RetryCount = 0;

    public EFlowHandler(Uri eFlowUri, string? appName, 
        List<(ImportEventListenerDto, List<(IImportEventHandler, ImportEventHandlerDto)>)> importEventHandlers,
        ICommonMetricService commonMetricService,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<CorrImportDataScanner> logger, int retryCount) {
        _logger = logger;
        this.eFlowUri = eFlowUri;
        this.appName = appName ?? "corrDataImporter";
        _commonMetricService = commonMetricService;
        _importEventHandlers = importEventHandlers;
        _serviceScopeFactory = serviceScopeFactory;
        EFlowClient = new eFlowClient();
        RetryCount = retryCount;
        if (RetryCount <= 0) {
            RetryCount = 4;
        }
    }

    public static Boolean IsEflowAvailable(Uri eFlowUri) {
        try {
            eFlowClient client = new eFlowClient();
            eFlowAddress eflAddress = client.FindEFlowByIp(eFlowUri.Scheme, eFlowUri.Host, eFlowUri.Port);
            if (eflAddress != null) {
                return true;
            } else {
                return false;
            }
        } catch(Exception ex) {
            return false;
        }
    }

    public void SetUri(Uri uri)
    {
        eFlowUri = uri;
    }

    public Boolean AnyErrors() {
        return messageConsumers.Any(msgConsumer => msgConsumer.IsStopped());
    }

    public Boolean DisconnectAll() {
        messageConsumers.ForEach(msgConsumer => {
            EFlowClient.UnsubscribeAll();
        });
        messageConsumers.ForEach(msgConsumer => {
            msgConsumer.ResetStatus(false);
        });
        return true;
    }

    public void CheckAndReConnect() {
        Boolean isErrors = messageConsumers.Any(msgConsumer => msgConsumer.IsStopped());
        if (isErrors) {
            _logger.LogError($"Found some disconnected subscribers for tenant {tenantId}. Reconnecting to eFlow ...");
            eFlowAddress eflAddress = EFlowClient.FindEFlowByIp(eFlowUri.Scheme, eFlowUri.Host, eFlowUri.Port);

            if(eflAddress == null) {
                _logger.LogError("Failed to connect to eFlow");
                _commonMetricService.EflowConnectionStatus(0);
                return;
            }

            string authKey = EFlowClient.Register("Corr Suite Integration", "corrSuite", eflAddress);
            
            if (_importEventHandlers != null) {
                _importEventHandlers.ForEach(handler => {
                    MessageConsumer _consumer = new MessageConsumer(handler.Item1, handler.Item2, _serviceScopeFactory, _commonMetricService, _logger, RetryCount);
                    EFlowClient.SubscribeFor(eflAddress, handler.Item1.TopicName,
                        GetClientId(handler.Item1), authKey, _consumer);
                });
            }
            _commonMetricService.EflowConnectionStatus(1);
        } else {
            _logger.LogInformation($"All subscribers are connected to eFlow. Tenant id is {tenantId}");
        }
    }

    private void CreateNecessaryTopics(eFlowAddress eflAddress, string authKey) {
        if (_importEventHandlers != null) {
            _importEventHandlers.ForEach(handler => {
                if(handler.Item2.Count > 0) {
                    handler.Item1.ImportEventHandlers.ForEach(_h => {
                        _logger.LogInformation($"Creating topic {_h.TopicName} for {handler.Item1.TopicName}");
                        EFlowClient.CreateTopics(eflAddress, new List<Topic> {
                            new Topic(_h.TopicName),
                        }, authKey);
                    });
                }
            });
        }
    }

    private string GetClientId(ImportEventListenerDto eventListener) {
        
        return $"Corrsuite_{appName}_{eventListener.Id}";
    }

    public bool InitializeService(IServiceScopeFactory serviceScopeFactory) {
        _logger.LogInformation($"Initializing eFlow ... {eFlowUri.Host}");
        
        eFlowAddress eflAddress = EFlowClient.FindEFlowByIp(eFlowUri.Scheme, eFlowUri.Host, eFlowUri.Port);

        if(eflAddress == null) {
            _logger.LogError("Failed to connect to eFlow");
            return false;
        }
        string authKey = EFlowClient.Register("Corr Suite Integration", "corrSuite", eflAddress);

        try {
            this.CreateNecessaryTopics(eflAddress, authKey);
        } catch (Exception ex) {
            _logger.LogError(ex, "Failed to create topics");
        }

        // Subscribe to all the topics
        if (_importEventHandlers != null) {
            _importEventHandlers.ForEach(handler => {
                MessageConsumer _consumer = new MessageConsumer(handler.Item1, handler.Item2, _serviceScopeFactory, _commonMetricService, _logger, RetryCount);
                EFlowClient.SubscribeFor(eflAddress, handler.Item1.TopicName,
                    GetClientId(handler.Item1), authKey, _consumer);
                handler.Item2.ForEach(_h => _h.Item1.ResetStatus(true));
            });
        }

        _logger.LogInformation($"Initialization of eFlow ... {eFlowUri.Host} finished");
        _commonMetricService.EflowConnectionStatus(1);
        return true;
    }

}

class MessageConsumer : eFlowMessageConsumer
{
    private List<(IImportEventHandler, ImportEventHandlerDto)> _handler;
    private ImportEventListenerDto _listener;
    private ILogger<CorrImportDataScanner> _logger;
    private IServiceScopeFactory _serviceScopeFactory;
    private ICommonMetricService _commonMetricService;
    private int RetryCount = 4;
    public MessageConsumer(ImportEventListenerDto listener,
        List<(IImportEventHandler, ImportEventHandlerDto)> handler,
        IServiceScopeFactory serviceScopeFactory,
        ICommonMetricService commonMetricService,
        ILogger<CorrImportDataScanner> logger, int retryCount) {
        _handler = handler;
        _listener = listener;
        _logger = logger;
        _commonMetricService = commonMetricService;
        _serviceScopeFactory = serviceScopeFactory;
        RetryCount = retryCount;
    }

    public void onError(eFlowException ex)
    {
        _logger.LogError(ex, "Failed to handle message");
        _commonMetricService.EflowConnectionStatus(0);
        // Mark the handler as not running.
        _handler.ForEach(_h => _h.Item1.ResetStatus(false));
    }

    public void onMessage(eFlowMessage message)
    {
        if (_listener.IsAcknowledgement) {
            processAckMessage(message);
        } else {
            processMessage(message);
        }
    }


    private void processMessage(eFlowMessage message) {
        using (var scope = _serviceScopeFactory.CreateScope())
        {
            IImportMessageRepo _importMessageRepo = scope.ServiceProvider.GetRequiredService<IImportMessageRepo>();
            try {
                _handler.ForEach(_h => {
                    ImportIntegrationMessageDto? _intgMsg = _importMessageRepo.Get(message.BODID, message.CorrelationId, _h.Item2.Id).GetAwaiter().GetResult();
                    if (_intgMsg == null ) {
                        _intgMsg = CreateMessage(message, _h.Item2);
                        _intgMsg = _importMessageRepo.Save(_intgMsg).GetAwaiter().GetResult();
                    } else {
                        if (_intgMsg.Status == ImportIntegrationMessageStatus.FailedToProcess && _intgMsg.RetryCount > RetryCount) {
                            _logger.LogError($"Message {message.BODID} with correlation id {message.CorrelationId} has failed to process more than 4 times. Ignoring it.");
                            return;
                        }
                    }
                    try
                    {
                        ImportRetValue retVal = _h.Item1.HandleEvent(_listener, _h.Item2, message).GetAwaiter().GetResult();
                        // Set the status to Runnig.
                        _h.Item1.ResetStatus(true);
                        _importMessageRepo.UpdateStatus(_intgMsg.Id, retVal.status, retVal).GetAwaiter().GetResult();
                    }
                    catch (CorrIntgBizException ex)
                    {
                        _logger.LogInformation(ex, $"Error Importing the message for BOD Id {_intgMsg.BodId} with correlation id {_intgMsg.CorrelationId}");
                        _importMessageRepo.UpdateStatus(_intgMsg.Id, ImportIntegrationMessageStatus.FailedToProcess, ex).GetAwaiter().GetResult();
                        _h.Item1.ResetStatus(true);
                        _commonMetricService.ReportImportData("ERROR_IMPORTING " + ex.ToString(), false);                        
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Failed to handle message (Inner) {_intgMsg.RetryCount} for Id {_intgMsg.Id}");
                        _importMessageRepo.UpdateStatus(_intgMsg.Id, ImportIntegrationMessageStatus.FailedToProcess, ex).GetAwaiter().GetResult();
                        _h.Item1.ResetStatus(true);
                        _commonMetricService.ReportImportData("ERROR_IMPORTING " + ex.ToString(), false);
                        throw new CorrIntgException(ErrorCode.FAILED_TO_PROCESS_IMPORT_MESSAGE, $"Failed to process message {message.BODID} with correlation id {message.CorrelationId}");
                    }
                });
            } catch (CorrIntgException ex) {
                _logger.LogError(ex, $"Failed to handle message");
                _commonMetricService.ReportImportData("ERROR_IMPORTING " + ex.ToString(), false);
                throw;
            }
            catch (Exception ex) {
                _logger.LogError(ex, $"Failed to handle message");
                _handler.ForEach(_h => _h.Item1.ResetStatus(false));
                _commonMetricService.ReportImportData("ERROR_IMPORTING " + ex.ToString(), false);
                throw;
            }
        }
    }

    private void processAckMessage(eFlowMessage message) {
        using (var scope = _serviceScopeFactory.CreateScope())
        {
            IAckMessageRepo _ackMessageRepo = scope.ServiceProvider.GetRequiredService<IAckMessageRepo>();
            var contextAccessor = scope.ServiceProvider.GetRequiredService<IAcknowledgeHandlerContextAccessor>();
            
            try {
                _handler.ForEach(_h => {
                    // Check if the message is already processed.
                    AcknoledgementMessageDto? _ackMsg = _ackMessageRepo.Get(message.BODID, message.CorrelationId, _h.Item2.Id).GetAwaiter().GetResult();
                    if (_ackMsg == null) {
                        _ackMsg = CreateAckMessage(message, _h.Item2);
                        _ackMsg = _ackMessageRepo.Save(_ackMsg).GetAwaiter().GetResult();
                    } else {
                        if (_ackMsg.Status == IntegrationMessageStatus.FailedToProcess && _ackMsg.RetryCount > RetryCount) {
                            _logger.LogError($"Ack message {message.BODID} with correlation id {message.CorrelationId} has failed to process more than 4 times. Ignoring it.");
                            return;
                        }
                    }
                    try {

                        contextAccessor.Current = new AcknowledgeHandlerContext()
                        {
                            AckMessageRepo = _ackMessageRepo,
                            AckMsgId = _ackMsg.Id
                        };
                         _h.Item1.HandleEvent(_listener, _h.Item2, message).GetAwaiter().GetResult();
                        // Set the status to Runnig.
                        _h.Item1.ResetStatus(true);
                        _ackMessageRepo.UpdateStatus(_ackMsg.Id, IntegrationMessageStatus.Processed).GetAwaiter().GetResult();
                    } catch (Exception ex) {
                        _logger.LogError(ex, $"Failed to handle message (Inner) {_ackMsg.RetryCount} for Id {_ackMsg.Id}");
                         _ackMessageRepo.UpdateStatus(_ackMsg.Id, IntegrationMessageStatus.FailedToProcess, ex).GetAwaiter().GetResult();
                        _h.Item1.ResetStatus(false);
                        _commonMetricService.ReportImportData("ERROR_IMPORTING_ACK " + ex.ToString(), false);
                        throw new CorrIntgException(ErrorCode.FAILED_TO_PROCESS_ACK_MESSAGE, $"Failed to process message {message.BODID} with correlation id {message.CorrelationId}");
                    } finally {
                        contextAccessor.Current = null;
                    }
                });
            } catch (Exception ex) {
                _logger.LogError(ex, "Failed to handle message");
                _handler.ForEach(_h => _h.Item1.ResetStatus(false));
                _commonMetricService.ReportImportData("ERROR_IMPORTING_ACK " + ex.ToString(), false);
                throw;
            }
        }
    }


    private AcknoledgementMessageDto CreateAckMessage(eFlowMessage message, ImportEventHandlerDto _handler) {
        AcknoledgementMessageDto msg = new AcknoledgementMessageDto();
        msg.ImportEventHandlerId = _handler.Id;
        msg.Destination = message.Destination;
        msg.Attributes = JsonSerializer.Serialize(message.Properties);
        msg.Source = message.Sender;
        msg.Payload = message.Payload;
        msg.RetryCount = 0;
        msg.Error = string.Empty;
        msg.Payload = message.Payload;
        msg.BodId = message.BODID;
        msg.CorrelationId = message.CorrelationId;
        msg.Type = MessageType.ASYNC;
        msg.Source = message.Sender;
        return msg;
    }

    private ImportIntegrationMessageDto CreateMessage(eFlowMessage message, ImportEventHandlerDto _handler) {
        ImportIntegrationMessageDto msg = new ImportIntegrationMessageDto();
        msg.ImportEventHandlerId = _handler.Id;
        msg.Status = ImportIntegrationMessageStatus.New;
        msg.MDate = DateTime.Now.ToUniversalTime();
        msg.RetryCount = 0;
        msg.Error = string.Empty;
        msg.Payload = message.Payload;
        msg.BodId = message.BODID;
        msg.CorrelationId = message.CorrelationId;
        msg.Type = MessageType.SYNC;
        msg.Source = message.Sender;
        msg.SourceAttributes = JsonSerializer.Serialize(message.Properties);
        return msg;
    }
}