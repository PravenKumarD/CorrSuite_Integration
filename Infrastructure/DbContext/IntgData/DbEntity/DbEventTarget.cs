using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace corr.integration.infra.model;

[Table("event_targets")]
public class DbEventTarget
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("event_listener_id")]
    public int EventListenerId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("destination")]
    public string Destination { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("type")]
    public string Type { get; set; }

    [Column("format")]
    public string Format { get; set; }
    
    [Column("attributes")]
    public string Attributes { get; set; }

    [Column("eventclass")]
    public string EventClass { get; set; }
    [Column("is_active")]
    public bool IsActive { get; set; }

    [Required]
    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    public DbEventListener EventListener { get; set; }
}