using Newtonsoft.Json;

namespace domain.DomainObjects.IntgEntity;
public class TopicMapDto {
    [JsonProperty("Id")]
    public int Id { get; set; }
    [JsonProperty("TopicName")]
    public string TopicName { get; set; } = string.Empty;
    [JsonProperty("PlantId")]
    public string PlantId { get; set; }

    [JsonProperty("CDate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("MDate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    [JsonProperty("CreatedBy")]
    public string CreatedBy { get; set; } = string.Empty;
    [JsonProperty("ModifiedBy")]
    public string ModifiedBy { get; set; } = string.Empty;
}