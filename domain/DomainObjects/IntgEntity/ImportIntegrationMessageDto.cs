using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class ImportIntegrationMessageDto {
    [JsonProperty("Id")]
    public int Id { get; set; }
    [JsonProperty("ImportEventHandlerId")]
    public int ImportEventHandlerId { get; set; }
    [JsonProperty("Payload")]
    public string Payload { get; set; } = string.Empty;

    [JsonProperty("SourceAttributes")]
    public string SourceAttributes { get; set; } = string.Empty;
    [JsonProperty("Source")]
    public string Source { get; set; } = string.Empty;
    [JsonProperty("Status")]
    public ImportIntegrationMessageStatus Status { get; set; } = ImportIntegrationMessageStatus.New;

    [JsonProperty("Type")]
    public MessageType Type { get; set; }
    [JsonProperty("RetryCount")]
    public int RetryCount { get; set; } = 0;

    [JsonProperty("Error")]
    public string? Error { get; set; }

    [JsonProperty("CorrelationId")]
    public string CorrelationId { get; set; }

    [JsonProperty("BodId")]
    public string BodId { get; set; }

    [JsonProperty("AckData")]
    public string? AckData { get; set; }

    [JsonProperty("CDate")]
    public DateTime CDate { get; set; } = DateTime.Now.ToUniversalTime();
    [JsonProperty("MDate")]
    public DateTime MDate { get; set; } = DateTime.Now.ToUniversalTime();
    public ImportEventHandlerDto ImportEventHandler { get; set; }
}