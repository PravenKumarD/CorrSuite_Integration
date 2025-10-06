using corr.integration.common;
using corr.integration.common.exception;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.datascanner.controller;
public abstract class BaseController : ControllerBase
{
    private readonly ILogger<BaseController> _logger;
    public BaseController(ILogger<BaseController> logger)
    {
        _logger = logger;
    }

    protected ErrorResponse HandleException(IntegrationError error)
    {
        return new ErrorResponse() { Code = error.Code, Message = error.Message };
    }

    protected ErrorResponse HandleException(CorrIntgException ex)
    {
        return new ErrorResponse() { Code = ex.Code, Message = ex.Message };
    }
    protected ErrorResponse HandleException(Exception ex, ErrorCode Code)
    {
        return new ErrorResponse() { Code = Code, Message = ex.Message };
    }
}