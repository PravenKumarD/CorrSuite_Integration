using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class EventListenerStatusDto
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("event_listener_id")]
    public int EventListenerId { get; set; }

    [JsonProperty("lastscantime")]
    public long LastScanTime { get; set; } = 0;

    [JsonProperty("count")]
    public int Count { get; set; } = 0;

    [JsonProperty("pointer")]
    public int Pointer { get; set; } = 0;
    [JsonProperty("Status")]
    public int Status { get; set; }

    [JsonProperty("Error")]
    public string? Error { get; set; }

    [JsonProperty("Retry")]
    public int Retry { get; set; }

    [JsonProperty("lastscandelta")]
    public long? LastScanDelta { get; set; } = 0;

    [JsonProperty("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;
    [JsonProperty("lastreadindex")]
    public int lastreadindex { get; set; } = 0;
    
}