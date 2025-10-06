namespace corr.integration.common;

public class CtiIntegrationData<T> {
    public T Data { get; set; }
    public string Source { get; set; }
    public string Destination { get; set; }
    public CtiIntegrationData(T data)
    {
        Data = data;
        Source = String.Empty;
        Destination = String.Empty;
    }
}