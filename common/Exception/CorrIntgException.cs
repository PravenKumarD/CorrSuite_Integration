namespace corr.integration.common.exception;

public class CorrIntgException : Exception
{
    public ErrorCode Code { get; set; }
    public CorrIntgException(string message) : base(message)
    {

    }
    public CorrIntgException(ErrorCode code, string message) : base(message)
    {
        Code = code;
    }

    public CorrIntgException(ErrorCode code, Exception innerException) : base(innerException.Message)
    {
        Code = code;
    }
}

public class CorrIntgBizException : CorrIntgException
{
    public CorrIntgBizException(string message) : base(message) { }

    public CorrIntgBizException(ErrorCode code, string message) : base(message)
    {
        Code = code;
    }
    public CorrIntgBizException(ErrorCode code, Exception innerException) : base(innerException.Message)
    {
        Code = code;
    }    
}