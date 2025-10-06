using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.infra.model;

[Table("event_listener_status")]
public class DbEventListenerStatus
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("event_listener_id")]
    public int EventListenerId { get; set; }

    [Required]
    [Column("lastscantime")]
    public long LastScanTime { get; set; } = 0;

    [Required]
    [Column("count")]
    public int Count { get; set; } = 0;

    [Required]
    [Column("pointer")]
    public int Pointer { get; set; } = 0;

    [Column("status")]
    public int Status { get; set; }
    [Column("error")]
    public string? Error { get; set; }

    [Column("retry")]
    public int Retry { get; set; }

    [Required]
    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [Column("lastreadindex")]
    public int lastreadindex { get; set; } = 0;

    public DbEventListener EventListener { get; set; }
}
