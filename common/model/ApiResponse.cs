namespace corr.integration.common;

public class ApiResponse<T> {
    public ApiResponse() {}
    public ApiResponse(T data)
    {
        Data = data;
    }
    public T Data { get; set; }
    public string Message { get; set; } = string.Empty;
}