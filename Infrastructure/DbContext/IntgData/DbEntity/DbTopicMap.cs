using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.infra.model;

[Table("topic_map")]
public class DbTopicMap {
    [Column("id")]
    [Key]
    public int Id { get; set; }
    [Column("topic_name")]
    public string TopicName { get; set; } = string.Empty;
    [Column("plant_id")]
    public string PlantId { get; set; }

    [Column("cdate")]
    public DateTime CDate { get; set; } = DateTime.UtcNow;

    [Column("mdate")]
    public DateTime MDate { get; set; } = DateTime.UtcNow;

    [Column("created_by")]
    public string CreatedBy { get; set; } = string.Empty;
    [Column("modified_by")]
    public string ModifiedBy { get; set; } = string.Empty;
}