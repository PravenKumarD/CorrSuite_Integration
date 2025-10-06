using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.infra.model;

[Table("integration_message")]
public class DbIntegrationMessage {
    [Column("id")]
    [Key]
    public int Id { get; set; }
    [Column("event_listener_id")]
    public int EventListenerId { get; set; }
    [Column("payload")]
    public string Payload { get; set; } = string.Empty;
    [Column("destination")]
    public string Destination { get; set; } = string.Empty;
    [Column("destination_attributes")]
    public string DestinationAttributes { get; set; } = string.Empty;
    [Column("source")]
    public string Source { get; set; } = string.Empty;
    [Column("retry_count")]
    public int RetryCount { get; set; } = 0;
    [Column("status")]
    public IntegrationMessageStatus Status { get; set; } = IntegrationMessageStatus.New;

    [Column("correlationid")]
    public string CorrelationId { get; set; }

    [Column("bodid")]
    public string BodId { get; set; }

    [Column("msg_type")]
    public MessageType Type { get; set; }
    [Column("error")]
    public string? Error { get; set; }
    [Column("cdate")]
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();
    [Column("mdate")]
    public DateTime ModifiedDate { get; set; } = DateTime.Now.ToUniversalTime();
    public DbEventListener EventListener { get; set; }
}