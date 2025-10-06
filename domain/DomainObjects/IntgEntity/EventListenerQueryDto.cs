using Newtonsoft.Json;

namespace corr.integration.intg.entity;
public class EventListenerQueryDto
{
    [JsonProperty("Id")]
    public int Id { get; set; }

    [JsonProperty("EventListenerId")]
    public int EventListenerId { get; set; }

    [JsonProperty("Name")]
    public string Name { get; set; }

    [JsonProperty("Query")]
    public string Query { get; set; }

    [JsonProperty("Description")]
    public string Description { get; set; }

    [JsonProperty("CDate")]
    public DateTime? CDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("MDate")]
    public DateTime? MDate { get; set; } = DateTime.UtcNow;

    public EventListenerDto? EventListener { get; set; }
}