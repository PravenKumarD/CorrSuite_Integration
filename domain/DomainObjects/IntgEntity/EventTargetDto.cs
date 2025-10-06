using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class EventTargetDto {
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("EventListenerId")]
    public int EventListenerId { get; set; }

    [JsonProperty("Destination")]
    public string Destination { get; set; }

    [JsonProperty("Type")]
    public string Type { get; set; }

    [JsonProperty("Format")]
    public string Format { get; set; }

    [JsonProperty("Attributes")]
    public string Attributes { get; set; }

    [JsonProperty("IsActive")]
    public bool IsActive { get; set; }

    [JsonProperty("EventClass")]
    public string EventClass { get; set; }

    [JsonProperty("cdate")]
    public DateTime? CDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("mdate")]
    public DateTime? MDate { get; set; } = DateTime.UtcNow;

    public EventListenerDto? EventListener { get; set; }
}