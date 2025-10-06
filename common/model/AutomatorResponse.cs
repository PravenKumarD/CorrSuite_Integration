using Newtonsoft.Json;

namespace corr.integration.common;

public class AutomatorResponse<T> where T : IPlantEntity {
    public AutomatorResponse()
    {
    }
    [JsonProperty("EventResults")]
    public EventResults<T>[] EventResults { get; set; }

    [JsonProperty("processEventError")]
    public string? ProcessEventError { get; set; }
    
    [JsonProperty("processTimeMillis")]
    public long ProcessTimeMillis { get; set; }

    public List<ExportData<T>>? GetData() {
        if (EventResults.Length == 0) {
            return default(List<ExportData<T>>);
        }
        return EventResults[0].Event.Data;
    }

    public string GetBodMsg() {
        if (EventResults.Length == 0) {
            return "";
        }
        return EventResults[0].Event.BOD ?? "";
    }

    public Boolean IsSuccess() {
        if (EventResults.Length == 0) {
            return true;
        }
        return EventResults[0].Result == "true";
    }

    public string GetError() {
        if (EventResults.Length == 0) {
            return "";
        }
        return EventResults[0].Error ?? "";
    }
}

public class EventResults<T> where T : IPlantEntity {
    [JsonProperty("result")]
    public string Result { get; set; }
    [JsonProperty("jobName")]
    public string JobName { get; set; }
    [JsonProperty("error")]
    public string? Error { get; set; }
    [JsonProperty("notify")]
    public string? Notify { get; set; }
    [JsonProperty("attriuteList")]
    public string? AttributeList { get; set; }
    [JsonProperty("event")]
    public Event<T>? Event { get; set; }
}

public class Event<T> where T : IPlantEntity {
    [JsonProperty("Data")]
    public List<ExportData<T>> Data { get; set; }
    public string? BOD { get; set; }
}