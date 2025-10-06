using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace corr.integration.infra.model;

[Table("import_event_listener")]
public class DbImportEventListener
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = "none";

    [Column("description")]
    public string Description { get; set; } = "none";

    [Required]
    [Column("topic_name")]
    public string TopicName { get; set; }

    [Column("is_acknowledgement")]
    public bool IsAcknowledgement { get; set; } = false;

    [Required]
    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("tag")]
    public string Tag { get; set; }
    [Column("color")]
    public string Color { get; set; }

    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    [Column("lastscantime")]
    public long? LastScanTime { get; set; } = 0;

    [Column("lastscanstatus")]
    public int? LastScanStatus { get; set; } = 0;

    [Column("errormsg")]
    public string? ErrorMsg { get; set; } = string.Empty;

    public List<DbImportEventHandler> ImportEventHandlers { get; set; } = new List<DbImportEventHandler>();
}
