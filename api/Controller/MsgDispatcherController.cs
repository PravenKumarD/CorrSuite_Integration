using corr.integration.api.Controller.Base;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.core.handler;
using corr.integration.intg.handler;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/corr/integration/msgdispatcher")]
public class MsgDispatcherController: BaseController {
    private static string EVENT_NAME = "msgdispatcher";
    private static string ENTITY_NAME = "msgdispatcher";
    private readonly ILogger<MsgDispatcherController> _logger;
    private readonly IMsgHandler _messageHandler;

    public MsgDispatcherController(IEventAuditHandler auditHandler,
        ILogger<MsgDispatcherController> logger,
        IMsgHandler messageHandler): base(auditHandler, logger)
    {
        _logger = logger;
        _messageHandler = messageHandler;
    }

    [HttpPost]
    public async Task<IActionResult> DispatchMessage([FromBody] IntegrationMessage message)
    {
        try
        {
            _logger.LogInformation("Dispatching message");
            await _messageHandler.HandleMessage(message);
            _logger.LogInformation($"Message dispatched {message.Destination}");
            return Ok();
        }
        catch(IntegrationError error) {
            _logger.LogError(error, "Failed to dispatch message 1");
            return BadRequest(HandleException(error));
        }
        catch(CorrIntgException cex) {
            _logger.LogError(cex, "Failed to dispatch message 2");
            return BadRequest(HandleException(cex));
        } 
        catch(Exception ex) {
            _logger.LogError(ex, "Failed to dispatch message 3");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_SEND_DESTINATION));
        }
    }

    protected override string GetEntityName() {
        return ENTITY_NAME;
    }
    protected override string GetEventName() {
        return EVENT_NAME;
    }
}