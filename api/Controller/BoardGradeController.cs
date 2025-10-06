using corr.integration.api.Controller.Base;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.intg.handler;
using corr.integration.model.common;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/corr/integration/boardgrade")]
public class BoardGradeController: BaseController {
    private static string EVENT_NAME = "boardgrade";
    private static string ENTITY_NAME = "boardgrade";
    private readonly IBoardGradeHandler _boardGradeHandler;
    private readonly ILogger<BoardGradeController> _logger;

    public BoardGradeController(IEventAuditHandler auditHandler,
        IBoardGradeHandler boardGradeHandler,
        ILogger<BoardGradeController> logger): base(auditHandler, logger)
    {
        _boardGradeHandler = boardGradeHandler;
        _logger = logger;
    }

    [HttpPost]
    [Route("")]
    public async Task<IActionResult> GetBoardGrades([FromBody] SearchRequest searchRequest)
    {
        try
        {
            if (searchRequest?.PageSize > SearchRequest.MAX_PAGE_SIZE) {
                searchRequest.PageSize = SearchRequest.MAX_PAGE_SIZE;
            }
            var boardGrades = await _boardGradeHandler.GetBoardGrades(searchRequest);
            return Ok(boardGrades);
        }
        catch(CorrIntgException cex) {
            _logger.LogError(cex, "Failed to get board grades");
            return BadRequest(HandleException(cex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get board grades");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_BOARD_GRADES));
        }
    }

    protected override string GetEntityName() {
        return ENTITY_NAME;
    }
    protected override string GetEventName() {
        return EVENT_NAME;
    }
}