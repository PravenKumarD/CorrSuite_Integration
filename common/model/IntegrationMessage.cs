namespace corr.integration.common.model;

public class IntegrationMessage
{
    public int Id { get; set; }
    public int EventListenerId { get; set; }
    public string Payload { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string CorrelationId { get; set; }
    public string BodId { get; set; }
    public Dictionary<string, string> DestinationAttributes { get; set; } = new Dictionary<string, string>();
    public string Source { get; set; } = string.Empty;
    public int RetryCount { get; set; } = 0;
    public int Priority { get; set; }
    public MessageType Type { get; set; }
    public IntegrationMessageStatus Status { get; set; } = IntegrationMessageStatus.New;
    public IntegrationError? Error { get; set; }
    public DateTime CreationTime { get; set; }
}