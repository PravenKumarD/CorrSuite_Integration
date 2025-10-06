using corr.integration.common.exception;

namespace corr.integration.common;

public class ErrorResponse {
    public ErrorCode Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public ErrorResponse() { 

    }
    public ErrorResponse(ErrorCode code, string message) {
        Code = code;
        Message = message;
    }
}