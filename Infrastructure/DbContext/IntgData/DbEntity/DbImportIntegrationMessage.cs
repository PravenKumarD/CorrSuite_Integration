using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.infra.model;

[Table("import_integration_message")]
public class DbImportIntegrationMessage {
    [Column("id")]
    [Key]
    public int Id { get; set; }
    [Column("import_event_handler_id")]
    public int ImportEventHandlerId { get; set; }
    [Column("payload")]
    public string Payload { get; set; } = string.Empty;

    [Column("source_attributes")]
    public string SourceAttributes { get; set; } = string.Empty;
    [Column("source")]
    public string Source { get; set; } = string.Empty;
    [Column("status")]
    public ImportIntegrationMessageStatus Status { get; set; } = ImportIntegrationMessageStatus.New;

    [Column("msg_type")]
    public MessageType Type { get; set; }
    [Column("retry_count")]
    public int RetryCount { get; set; } = 0;

    [Column("error")]
    public string? Error { get; set; }

    [Column("correlationid")]
    public string CorrelationId { get; set; }

    [Column("bodid")]
    public string BodId { get; set; }

    [Column("ack_data")]
    public string? AckData { get; set; }

    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.Now.ToUniversalTime();
    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.Now.ToUniversalTime();
    public DbImportEventHandler ImportEventHandler { get; set; }
}