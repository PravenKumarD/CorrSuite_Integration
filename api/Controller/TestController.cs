using corr.integration.api.Controller.Base;
using corr.integration.intg.handler;
using corr.integration.metrics.counters;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/test")]
public class TestController: BaseController {
    private static string EVENT_NAME = "test";
    private static string ENTITY_NAME = "test";
    private readonly ICommonMetricService _metricService;

    public TestController(IEventAuditHandler auditHandler,
        ICommonMetricService metricService,
        ILogger<TestController> logger): base(auditHandler, logger) {
        _metricService = metricService;
    }
    [HttpGet]
    [Route("health")]
    public IActionResult HealthCheck() {
        int val = new Random().Next(0, 5);
        _logger.LogInformation("Setting status to: " + val);
        this._metricService.TestStatusMetric(val);
        _logger.LogInformation("Health check called");
        return Ok("Healthy");
    }

    protected override string GetEntityName() {
        return ENTITY_NAME;
    }
    protected override string GetEventName() {
        return EVENT_NAME;
    }
}