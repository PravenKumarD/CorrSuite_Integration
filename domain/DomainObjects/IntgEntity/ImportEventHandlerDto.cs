using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class ImportEventHandlerDto {

    [JsonProperty("Id")]
    public int Id { get; set; }

    [JsonProperty("EventName")]
    public string EventName { get; set; } = "none";

    [JsonProperty("EntityName")]
    public string EntityName { get; set; }

    [JsonProperty("Source")]
    public string Source { get; set; }

    [JsonProperty("Description")]
    public string Description { get; set; } = "none";

    [JsonProperty("TopicName")]
    public string TopicName { get; set; } = "none";

    [JsonProperty("CDate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("MDate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("ImportEventListenerId")]
    public int ImportEventListenerId { get; set; } = 0;

    // public ImportEventListenerDto? ImportEventListener { get; set; } = null;

    public List<ImportEventHandlerStatusDto> ImportEventHandlerStatuses { get; set; } = new List<ImportEventHandlerStatusDto>();
}