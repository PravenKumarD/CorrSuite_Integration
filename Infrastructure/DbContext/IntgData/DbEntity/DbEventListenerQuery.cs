using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.infra.model;

[Table("event_listener_query")]
public class DbEventListenerQuery
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("event_listener_id")]
    public int EventListenerId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("name")]
    public string Name { get; set; }

    [Column("query")]
    public string Query { get; set; }

    [MaxLength(50)]
    [Column("description")]
    public string Description { get; set; }

    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    public DbEventListener EventListener { get; set; }
}
