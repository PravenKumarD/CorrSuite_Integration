using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace corr.integration.infra.model;

[Table("event_listener_config")]
public class DbEventListenerConfig
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("event_listener_id")]
    public int EventListenerId { get; set; }
    [Required]
    [Column("event_type")]
    public string EventType { get; set; } = "none";
    [Required]
    [Column("data")]
    public string Data { get; set; } = string.Empty;

    [Column("api_url")]
    public string? ApiUrl { get; set; }
    [Column("api_key")]
    public string? ApiKey { get; set; }
    [Column("api_secret")]
    public string? ApiSecret { get; set; }
    [Column("other_attributes")]
    public string? OtherAttributes { get; set; }
    [Required]
    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;
    [Required]
    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;
    public DbEventListener EventListener { get; set; }
}