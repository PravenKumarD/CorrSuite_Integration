using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class EventListenerDto
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("EventName")]
    public string EventName { get; set; } = "none";

    [JsonProperty("EntityName")]
    public string EntityName { get; set; }

    [JsonProperty("Destination")]
    public string Destination { get; set; }

    [JsonProperty("Description")]
    public string Description { get; set; }

    [JsonProperty("Frequency")]
    public string Frequency { get; set; }

    [JsonProperty("LastScanTime")]
    public long LastScanTime { get; set; } = 0;

    [JsonProperty("BatchSize")]
    public int BatchSize { get; set; } = 10;

    [JsonProperty("Status")]
    public short Status { get; set; } = 0;

    [JsonProperty("IsActive")]
    public bool IsActive { get; set; } = true;

    [JsonProperty("GroupName")]
    public string GroupName { get; set; }

    [JsonProperty("Sequence")]
    public int Sequence { get; set; } = 0;
    [JsonProperty("RunStatus")]
    public int RunStatus { get; set; } = 0;
    [JsonProperty("NapTime")]
    public int NapTime { get; set; } = 0;
    [JsonProperty("BulkSync")]
    public bool BulkSync { get; set; } = false;
    [JsonProperty("Tag")]
    public string Tag { get; set; }
    [JsonProperty("Color")]
    public string Color { get; set; }

    [JsonProperty("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("mdate")]
    public DateTime? MDate { get; set; } = DateTime.UtcNow;

    public EventListenerConfigDto? EventListenerConfig { get; set; }
    public List<EventListenerStatusDto>? EventScanStatus { get; set; }
    public List<EventTargetDto>? EventTargets { get; set; }
    public List<EventListenerQueryDto>? EventListenerQueries { get; set; }

    public long? LastScanDelta { get; set; } = 0;
}


public class EventListenerWrapper<T> {
    public EventListenerDto Listener { get; set; }
    public string GroupName { get; set; }

    public T EventHandler { get; set; }
    public string Frequency { get; set; }
}