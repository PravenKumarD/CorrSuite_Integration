using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class EventListenerConfigDto
{
    [JsonProperty("Id")]
    public int Id { get; set; }

    [JsonProperty("EventScanConfigId")]
    public int EventScanConfigId { get; set; }

    [JsonProperty("EventType")]
    public string EventType { get; set; } = "none";

    [JsonProperty("Data")]
    public string Data { get; set; } = string.Empty;

    [JsonProperty("ApiUrl")]
    public string? ApiUrl { get; set; }

    [JsonProperty("ApiKey")]
    public string? ApiKey { get; set; }

    [JsonProperty("ApiSecret")]
    public string? ApiSecret { get; set; }

    [JsonProperty("OtherAttributes")]
    public string? OtherAttributes { get; set; }

    [JsonProperty("cdate")]
    public DateTime? CDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("mdate")]
    public DateTime? MDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("EventScanConfig")]
    public EventListenerDto? EventListener { get; set; }
}