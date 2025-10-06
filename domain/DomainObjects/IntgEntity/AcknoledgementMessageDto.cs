using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class AcknoledgementMessageDto : IPlantEntity {
    public int Id { get; set; }
    public string Payload { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string Attributes { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public int RetryCount { get; set; } = 0;
    public IntegrationMessageStatus Status { get; set; } = IntegrationMessageStatus.New;
    public string CorrelationId { get; set; }
    public string BodId { get; set; }
    public MessageType Type { get; set; }
    public string? Error { get; set; }
    public int ImportEventHandlerId { get; set; }
    [JsonProperty("CDate")]
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();
    [JsonProperty("MDate")]
    public DateTime ModifiedDate { get; set; } = DateTime.Now.ToUniversalTime();

    public List<ImportEventHandlerDto> ImportEventHandler { get; set; }
}