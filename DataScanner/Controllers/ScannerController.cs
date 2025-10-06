using Microsoft.AspNetCore.Mvc;

namespace corr.integration.datascanner.controller;

[ApiController]
[Route("api/corr/datascanner")]

public class ScannerController: BaseController {
    private readonly ILogger<ScannerController> _logger;
    private readonly IHostApplicationLifetime _appLifetime;
    public ScannerController(ILogger<ScannerController> logger, IHostApplicationLifetime appLifetime) : base(logger)
    {
        _logger = logger;
        _appLifetime = appLifetime;
    }

    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        return Ok(new { Status = "Healthy" });
    }

    [HttpGet("restart")]
    public IActionResult Restart()
    {
        _appLifetime.StopApplication();
        return Ok(new { Status = "Restarting" });
    }
}