namespace corr.integration.common.model;

public class EFlowMessage {

    public string Payload { get; set; } = string.Empty;

    public string Sender { get; set; } = string.Empty;

    public string Topic { get; set; } = string.Empty;

    public string Remote { get; set; } = string.Empty;

    public string CorrelationId { get; set; } = string.Empty;

    public string Clientid { get; set; } = string.Empty;

    public TimeSpan ExpiryDuration { get; set; }

    public bool IsDurable  { get; set; } = true;

    public string BODID { get; set; } = string.Empty;

    public bool IsError { get; set; } = false;

    public string ErrorMsg { get; set; } = string.Empty;

    public Dictionary<string, string> Properties { get; set; } = new Dictionary<string, string>();
  
}