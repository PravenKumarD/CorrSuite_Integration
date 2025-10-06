using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace corr.integration.infra.model;

[Table("import_event_handler")]
public class DbImportEventHandler {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("event_name")]
    public string EventName { get; set; } = "none";

    [Required]
    [Column("entity_name")]
    public string EntityName { get; set; }

    [Required]
    [Column("source")]
    public string Source { get; set; }

    [Column("description")]
    public string Description { get; set; } = "none";

    [Column("topic_name")]
    public string TopicName { get; set; } = "none";

    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    [Column("import_event_listener_id")]
    public int ImportEventListenerId { get; set; } = 0;

    public DbImportEventListener? ImportEventListener { get; set; } = null;

    public List<DbImportEventHandlerStatus> ImportEventHandlerStatuses { get; set; } = new List<DbImportEventHandlerStatus>();
    public List<DbAcknoledgementMessage> AcknowledgementMessages { get; set; } = new List<DbAcknoledgementMessage>();
}