using corr.integration.intg.entity;
using corr.integration.intg.handler;
using corr.integration.api.Controller.Base;
using corr.integration.common;
using corr.integration.common.exception;
using Microsoft.AspNetCore.Mvc;
using corr.integration.core.handler;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/corr/integration/export/machine/bulk")]
public class MachineExportController: BaseController {
    private static string EVENT_NAME = "machines";
    private static string ENTITY_NAME = "machines";
    private readonly IEntityExportHandler _entityExportHandler;
    private readonly ILogger<MachineExportController> _logger;
    public MachineExportController(
        IEventAuditHandler auditHandler,
        IEntityExportHandler entityExportHandler,
        ILogger<MachineExportController> logger): base(auditHandler, logger)
    {
        _entityExportHandler = entityExportHandler;
        _logger = logger;
    }

    /// <summary>
    /// Initiates the machine export process asynchronously.
    /// </summary>
    /// <param name="entityToExport">The entity to be exported.</param>
    /// <returns>An <see cref="IActionResult"/> representing the result of the export operation.</returns>
    /// <response code="200">Returns the result of the export operation.</response>
    /// <response code="400">If the export operation fails due to a handled exception.</response>
    /// <exception cref="CorrIntgException">Thrown when a specific error occurs during the export process.</exception>
    /// <exception cref="Exception">Thrown when a general error occurs during the export process.</exception>
    [HttpPost("")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<EntityToExport>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> StartMachineExportAsync([FromBody] EntityToExport entityToExport) {
        try {
            await _entityExportHandler.StartEntityExportAsync(EVENT_NAME, ENTITY_NAME);
            _logger.LogInformation("Machine export initiated successfully. It may take some time to export.");
            return Ok();
        } catch (CorrIntgException cex) {
            _logger.LogError(cex, "Failed to start machine export");
            return BadRequest(HandleException(cex));
        } catch (Exception ex) {
            _logger.LogError(ex, "Failed to start machine export");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TOEXPORT_MACHINES));
        }
    }

    protected override string GetEntityName() {
        return ENTITY_NAME;
    }
    protected override string GetEventName() {
        return EVENT_NAME;
    }
}