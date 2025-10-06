using System.Text.Json;
using corr.integration.api.Controller.Base;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.context;
using corr.integration.core.handler;
using corr.integration.daolayer;
using corr.integration.infra.model;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.handler;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.api.Controller;

[ApiController]
[Route("api/productionorder")]
public class ProductionOrderController : BaseController
{
    private readonly ILogger<MessageStatusController> _logger;
    private readonly IMsgHandler _messageHandler;
    private readonly IntgDbContext _context;

    IProductionOrderDao _productOrderDao;
    public ProductionOrderController(
        IEventAuditHandler auditHandler,
        ILogger<MessageStatusController> logger,
        IMsgHandler messageHandler,
        IntgDbContext context,
        IProductionOrderDao productOrderDao
        ) : base(auditHandler, logger)
    {
        _logger = logger;
        _messageHandler = messageHandler;
        _context = context;
        _productOrderDao = productOrderDao;
    }

    [HttpPost("get")]
    public async Task<IActionResult> GetProductionOrder([FromBody] int specnum)
    {
        try
        {
            var productionOrder = _productOrderDao.GetProductionOrder(specnum);
            return Ok(productionOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting product spec");
            return null;
        }
        
    }

    protected override string GetEntityName() => string.Empty;
    protected override string GetEventName() => string.Empty;
}