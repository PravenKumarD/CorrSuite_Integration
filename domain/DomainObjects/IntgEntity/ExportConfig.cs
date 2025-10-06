using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class ExportConfig {
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("entityname")]
    public string EntityName { get; set; } = string.Empty;
    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;
    [JsonProperty("batchSize")]
    public int BatchSize { get; set; } = 0;
    [JsonProperty("yieldAfter")]
    public int YieldAfter { get; set; } = 0;
    [JsonProperty("CDATE")]
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();
    [JsonProperty("MDATE")]
    public DateTime ModifiedDate { get; set; } = DateTime.Now.ToUniversalTime();
}