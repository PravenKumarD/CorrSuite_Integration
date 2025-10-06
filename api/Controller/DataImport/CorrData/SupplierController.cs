using corr.integration.api.Controller.Base;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.intg.handler;
using corr.integration.metrics.counters;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/corr/integration/supplier")]
public class SupplierController : BaseController {
    private static string EVENT_NAME = "supplier";
    private static string ENTITY_NAME = "supplier";
    private readonly ISupplierHandler _supplierHandler;
    private readonly ILogger<SupplierController> _logger;
    private readonly ICommonMetricService _commonMetricService;
    public SupplierController(IEventAuditHandler auditHandler,
        ISupplierHandler supplierHandler,
        ILogger<SupplierController> logger, ICommonMetricService commonMetricService): base(auditHandler, logger) {
        _supplierHandler = supplierHandler;
        _logger = logger;
        _commonMetricService = commonMetricService;
    }

    [HttpPost]
    // public async Task<IActionResult> CreateSupplier([FromBody] SupplierDto[] supplierDto)
    // {
    //     Task<Func<SupplierDto[], Task<IActionResult>>> wrappedMethod = 
    //         Task.FromResult(new Func<SupplierDto[], Task<IActionResult>>(async (m) => {
    //             var result = await _supplierHandler.CreateOrupdateSupplierAsync(supplierDto);
    //             return Ok(result);
    //         }
    //     ));
    //     return await ExecuteWrappedMethod(wrappedMethod, supplierDto);
    // }

    protected override string GetEntityName() {
        return ENTITY_NAME;
    }
    protected override string GetEventName() {
        return EVENT_NAME;
    }
}