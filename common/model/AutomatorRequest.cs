using Newtonsoft.Json;

namespace corr.integration.common;

public class AutomatorRequest<T> where T : IPlantEntity {
    public AutomatorRequest(List<ExportData<T>> data, string EventClass, string correlationId) {
        Data = data;
        this.EventClass = EventClass;
        CorrelationId = correlationId;
    }

    public AutomatorRequest(List<ExportData<T>> data, string EventClass)
    {
        Data = data;
        this.EventClass = EventClass;
        CorrelationId = Guid.NewGuid().ToString();
    }

    public AutomatorRequest()
    {
    }

    public List<ExportData<T>> Data { get; set; }
    [JsonProperty("evtcls")]
    public string EventClass { get; set; }
    public string CorrelationId { get; set; }
    public string BodId { get; set; }
    public string Format { get; set; }
    public string Topic { get; set; }
    public string Destination { get; set; }
    public string Attributes { get; set; }
    public string Source { get; set; }
    public string Receiver { get; set; }
    public DateTime Creationtime { get; set; }
}