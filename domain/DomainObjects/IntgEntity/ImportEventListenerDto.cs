using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class ImportEventListenerDto {
    [JsonProperty("Id")]
    public int Id { get; set; }
    [JsonProperty("Name")]
    public string Name { get; set; } = string.Empty;
    [JsonProperty("Description")]
    public string Description { get; set; } = string.Empty;
    [JsonProperty("TopicName")]
    public string TopicName { get; set; } = string.Empty;
    [JsonProperty("IsAcknowledgement")]
    public bool IsAcknowledgement { get; set; }
    [JsonProperty("IsActive")]
    public bool IsActive { get; set; }
    [JsonProperty("Tag")]
    public string Tag { get; set; } = string.Empty;
    [JsonProperty("Color")]
    public string Color { get; set; } = string.Empty;

    [JsonProperty("CDate")]
    public DateTime CDate { get; set; }

    [JsonProperty("LastScanTime")]
    public long? LastScanTime { get; set; } = 0;

    [JsonProperty("LastScanStatus")]
    public int? LastScanStatus { get; set; } = 0;

    [JsonProperty("ErrorMsg")]
    public string? ErrorMsg { get; set; } = string.Empty;

    public long? LastScanDelta { get; set; } = 0;

    public List<ImportEventHandlerDto> ImportEventHandlers { get; set; } = new List<ImportEventHandlerDto>();

    public override string ToString()
    {
        return $"Id: {Id}, TopicName: {TopicName}, IsActive: {IsActive}";
    }
}