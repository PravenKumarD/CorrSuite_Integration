using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace corr.integration.infra.model;

[Table("import_event_handler_status")]
public class DbImportEventHandlerStatus {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Column("status")]
    public short Status { get; set; }
    [Column("records_processed")]
    public long RecordsProcessed { get; set; } = 0;

    [Column("last_msg_received")]
    public long LastMsgReceived { get; set; } = 0;

    [Column("error")]
    public string Error { get; set; }

    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    [Column("import_event_handler_id")]
    public int ImportEventHandlerId { get; set; } = 0;

    public DbImportEventHandler? ImportEventHandler { get; set; }
}