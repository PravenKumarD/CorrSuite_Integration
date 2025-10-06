using corr.integration.api.Controller.Base;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.intg.handler;
using corr.integration.metrics.counters;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/corr/integration/flute")]
public class FluteController: BaseController {
    private string EVENT_NAME = "flute";
    private string ENTITY_NAME = "flute";

    private readonly IFluteHandler _fluteHandler;
    private readonly ILogger<FluteController> _logger;
    private readonly ICommonMetricService _commonMetricService;
    public FluteController(IEventAuditHandler auditHandler,
        IFluteHandler fluteHandler,
        ILogger<FluteController> logger,
        ICommonMetricService commonMetricService): base(auditHandler, logger) {
        _fluteHandler = fluteHandler;
        _logger = logger;
        _commonMetricService = commonMetricService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateFlute([FromBody] FluteDto[] fluteDto)
    {
        Task<Func<FluteDto[], Task<IActionResult>>> wrappedMethod = 
            Task.FromResult(new Func<FluteDto[], Task<IActionResult>>(async (m) => {
                var result = await _fluteHandler.CreateOrupdateFluteAsync(fluteDto);
                return Ok(result);
            }
        ));
        return await ExecuteWrappedMethod(wrappedMethod, fluteDto);
    }

    protected override string GetEntityName() {
        return ENTITY_NAME;
    }
    protected override string GetEventName() {
        return EVENT_NAME;
    }
}