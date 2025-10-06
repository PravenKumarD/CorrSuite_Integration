using corr.integration.api.Controller.Base;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.intg.handler;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/corr/integration/plant")]
public class PlantController: BaseController {
    private static string EVENT_NAME = "plant";
    private static string ENTITY_NAME = "plant";
    private IPlantHandler _plantHandler;
    private ILogger<PlantController> _logger;

    public PlantController(IEventAuditHandler auditHandler,
        ILogger<PlantController> logger,
        IPlantHandler plantHandler): base(auditHandler, logger)
    {
        _plantHandler = plantHandler; 
        _logger = logger;
    }

    [HttpPost]
    [Route("")]
    public async Task<IActionResult> CreatePlant([FromBody] PlantDto plantDto)
    {
        try
        {
            var result = await _plantHandler.CreatePlantAsync(plantDto);
            return Ok(result);
        }
        catch(CorrIntgException cex) {
            _logger.LogError(cex, "Failed to create plant");
            return BadRequest(HandleException(cex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create plant");
            return BadRequest(HandleException(ex, ErrorCode.CREATE_PLANT_CODE));
        }
    }

    protected override string GetEntityName() {
        return ENTITY_NAME;
    }
    protected override string GetEventName() {
        return EVENT_NAME;
    }
}