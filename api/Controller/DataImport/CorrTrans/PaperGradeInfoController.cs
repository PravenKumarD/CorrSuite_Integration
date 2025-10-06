using corr.integration.api.Controller.Base;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.intg.handler;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/corr/integration/papergradeinfo")]
public class PaperGradeInfoController: BaseController {
    private static string EVENT_NAME = "papergradeinfo";
    private static string ENTITY_NAME = "papergradeinfo";
    private readonly IPaperGradeInfoHandler _paperGradeInfoHandler;
    private readonly ILogger<PaperGradeInfoController> _logger;

    public PaperGradeInfoController(IEventAuditHandler auditHandler,
        IPaperGradeInfoHandler paperGradeInfoHandler,
        ILogger<PaperGradeInfoController> logger): base(auditHandler, logger)
    {
        _paperGradeInfoHandler = paperGradeInfoHandler;
        _logger = logger;
    }

    [HttpPost]
    [Route("")]
    public async Task<IActionResult> SavePaperGradeInfo(CtiIntegrationData<PaperGradeInfoDto> paperGradeInfoDto)
    {
        try
        {
            var result = await _paperGradeInfoHandler.SavePaperGradeInfo(paperGradeInfoDto.Data);
            return Ok(result);
        }
        catch(CorrIntgException cex) {
            _logger.LogError(cex, "Failed to save paper grade info");
            return BadRequest(HandleException(cex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save paper grade info");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_SAVE_PAPER_GRADE_INFO));
        }
    }

    protected override string GetEntityName() {
        return ENTITY_NAME;
    }
    protected override string GetEventName() {
        return EVENT_NAME;
    }
}