using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace corr.integration.infra.model;

[Table("event_listener")]
public class DbEventListener
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("event_name")]
    public string EventName { get; set; } = "none";

    [Required]
    [MaxLength(50)]
    [Column("entity_name")]
    public string EntityName { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("destination")]
    public string Destination { get; set; }

    [MaxLength(50)]
    [Column("description")]
    public string Description { get; set; }

    [Required]
    [Column("frequency")]
    public string Frequency { get; set; }

    [Required]
    [Column("lastscantime")]
    public long LastScanTime { get; set; } = 0;

    [Column("batch_size")]
    public int BatchSize { get; set; } = 10;

    [Required]
    [Column("status")]
    public short Status { get; set; } = 0;

    [Required]
    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("groupname")]
    public string GroupName { get; set; }

    [Column("sequence")]
    public int Sequence { get; set; } = 0;
    [Column("run_status")]
    public int RunStatus { get; set; } = 0;

    [Column("nap_time")]
    public int NapTime { get; set; } = 0;
    [Column("bulksync")]
    public bool BulkSync { get; set; } = false;

    [Column("tag")]
    public string Tag { get; set; }
    [Column("color")]
    public string Color { get; set; }

    [Required]
    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    public List<DbEventListenerStatus> EventScanStatus { get; set; }
    public DbEventListenerConfig EventListenerConfig { get; set; }
    public List<DbEventTarget> EventTargets { get; set; }
    public List<DbIntegrationMessage> IntegrationMessages { get; set; }
    public List<DbEventListenerQuery> EventListenerQueries { get; set; }
}
