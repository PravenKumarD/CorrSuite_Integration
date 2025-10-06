using System.Text.Json;
using corr.integration.api.Controller.Base;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.context;
using corr.integration.core.handler;
using corr.integration.infra.model;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.handler;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/event")]
public class MessageStatusController : BaseController
{
    private readonly ILogger<MessageStatusController> _logger;
    private readonly IMsgHandler _messageHandler;
    private readonly IntgDbContext _context;
     private readonly IImportStatusImportDataHandler _importStatusImportDataHandler;

    public MessageStatusController(
        IEventAuditHandler auditHandler,
        ILogger<MessageStatusController> logger,
        IMsgHandler messageHandler,
        IntgDbContext context, IImportStatusImportDataHandler importStatusImportDataHandler) : base(auditHandler, logger)
    {
        _logger = logger;
        _messageHandler = messageHandler;
        _context = context;
         _importStatusImportDataHandler = importStatusImportDataHandler;
    }

    [HttpPost("eventstatus")]
    public async Task<IActionResult> GetStatus([FromBody] IntegrationMessageStatusRequest message)
    {
        _logger.LogInformation("Message GetStatus called");

        // IntegrationMessageStatusRequest message = request == null
        //     ? null
        //     : JsonSerializer.Deserialize<IntegrationMessageStatusRequest>(request.ToString(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (message == null)
        {
            _logger.LogError("Message GetStatus received null message");
            return BadRequest(HandleException(new IntegrationError("Message cannot be null", ErrorCode.FAILED_TO_PROCESS_ACK_MESSAGE)));
        }
        if (string.IsNullOrEmpty(message.fusionid) &&
            (message.source == null ||
            (string.IsNullOrEmpty(message.source.corelationid) && string.IsNullOrEmpty(message.source.sendername))))
        {
            _logger.LogError("Message GetStatus received invalid message");
            return BadRequest(HandleException(new IntegrationError("fusionid, and/or corelationid and source cannot be null or empty", ErrorCode.FAILED_TO_PROCESS_ACK_MESSAGE)));
        }
        try
        {
            DbImportIntegrationMessage dbMessage = await QueryMessagesAsync(message);
            _logger.LogInformation($"Message GetStatus completed for fusionid: {message.fusionid}, corelationid: {message.source?.corelationid}, source: {message.source?.sendername}");
            if (dbMessage == null)
            {
                _logger.LogWarning($"Message GetStatus did not find any message for fusionid: {message.fusionid}, corelationid: {message.source?.corelationid}, source: {message.source?.sendername}");
                return NotFound(HandleException(new IntegrationError("No message found for the given criteria", ErrorCode.FAILED_TO_PROCESS_ACK_MESSAGE)));
            }
            var eventResultRootDto = BuildEventResultRootDto(dbMessage, message);
            return Ok(eventResultRootDto);
        }
        catch (IntegrationError error)
        {
            _logger.LogError(error, "Failed to GetStatus 1");
            return BadRequest(HandleException(error));
        }
        catch (CorrIntgException cex)
        {
            _logger.LogError(cex, "Failed to GetStatus 2");
            return BadRequest(HandleException(cex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to GetStatus 3");
            return BadRequest(HandleException(ex, ErrorCode.ERROR_UNKNOWN));
        }
    }

    private async Task<DbImportIntegrationMessage> QueryMessagesAsync(IntegrationMessageStatusRequest message)
    {
        if (!string.IsNullOrEmpty(message.fusionid))
        {
            return await _context.ImportIntegrationMessage.Include(m => m.ImportEventHandler)
                .Where(m => m.BodId == message.fusionid &&
                            (message.source == null || string.IsNullOrEmpty(message.source.corelationid) || m.CorrelationId == message.source.corelationid) &&
                            (message.source == null || string.IsNullOrEmpty(message.source.sendername) || m.Source == message.source.sendername))
                .FirstOrDefaultAsync();
        }
        else
        {
            return await _context.ImportIntegrationMessage.Include(m => m.ImportEventHandler)
                .Where(m => (message.source != null && m.CorrelationId == message.source.corelationid) &&
                            (message.source != null && m.Source == message.source.sendername))
                .FirstOrDefaultAsync();
        }
    }

    private EventResultDto BuildEventResultRootDto(DbImportIntegrationMessage dbMessage, IntegrationMessageStatusRequest message)
    {

        var status = dbMessage.Status;
        var isFinal = status == ImportIntegrationMessageStatus.Processed || status == ImportIntegrationMessageStatus.PermanentlyFailed || status == ImportIntegrationMessageStatus.FailedToProcess;
        var importEventHandler = dbMessage.ImportEventHandler;
        List<ErrorModal>? err = null;
        if (status == ImportIntegrationMessageStatus.StagedAwaitingProcessing)
        {
            var ackMessage = JsonSerializer.Deserialize<ImportRetValue>(dbMessage.AckData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (ackMessage?.Pkey2 == "TRANSACTDB")
            {
                var transactionIndex = ackMessage.Pkey1 != null ? int.Parse(ackMessage.Pkey1) : (int?)null;
                _logger.LogInformation($"Fetching transaction status for TransactionIndex: {transactionIndex}");
                var res = _importStatusImportDataHandler.GetTransactionStatus(transactionIndex);
                if (res != null)
                {
                    err = res.error;
                    status = int.Parse(res.Status) == 4 ? ImportIntegrationMessageStatus.Processed : ImportIntegrationMessageStatus.PermanentlyFailed;
                }
                else
                {
                    err = GetErrorFromAck(dbMessage.AckData);
                }
            }
        }
        else
        {
            err = GetErrorFromAck(dbMessage.AckData);
        }
        var errorList = err?.Select(e => new ErrorDetailDto
        {
            field = e.field,
            errormessage = e.errormessage
        }).ToList();

        var responseData = new EventResultDto
        {
            fusionid = dbMessage.BodId,
            correlationid = dbMessage.CorrelationId,
            sender = dbMessage.Source,
            status = GetIntegrationStatus(status),
            responsepayload = message.includeresponsepayload == true ? dbMessage.AckData ?? string.Empty : string.Empty,
            requestpayload = message.includerequestpayload == true ? dbMessage.Payload ?? string.Empty : string.Empty,
            message = string.IsNullOrEmpty(dbMessage.Error)
                ? (status is ImportIntegrationMessageStatus.FailedToProcess or ImportIntegrationMessageStatus.PermanentlyFailed
                    ? "rejected due to the error listed below"
                    : string.Empty)
                : dbMessage.Error,

            error = errorList ?? new List<ErrorDetailDto>()
        };

        return responseData;

    }

    private string GetIntegrationStatus(ImportIntegrationMessageStatus status) => status switch
    {
        ImportIntegrationMessageStatus.New => "New",
        ImportIntegrationMessageStatus.Processing => "In Progress",
        ImportIntegrationMessageStatus.Processed => "Accepted",
        ImportIntegrationMessageStatus.StagedAwaitingProcessing => "Awaiting Processing",
        ImportIntegrationMessageStatus.FailedToProcess => "Rejected",
        ImportIntegrationMessageStatus.PermanentlyFailed => "Rejected",
        _ => "Rejected"
    };

    private List<ErrorModal>? GetErrorFromAck(string? ackData)
    {
        if (string.IsNullOrWhiteSpace(ackData))
            return null;
        try
        {
            var ackMessage = JsonSerializer.Deserialize<ImportRetValue>(ackData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (ackMessage?.status == ImportIntegrationMessageStatus.PermanentlyFailed &&
                ackMessage.Extra != null &&
                ackMessage.Extra.TryGetValue("ResponsePayload", out var responsePayloadJson) &&
                !string.IsNullOrWhiteSpace(responsePayloadJson))
            {
                var resp = JsonSerializer.Deserialize<ResponsePayload>(responsePayloadJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return resp?.error;
            }

        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize ackData in GetErrorFromAck");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetErrorFromAck");
        }
        return null;
    }    

    protected override string GetEntityName() => string.Empty;
    protected override string GetEventName() => string.Empty;
}