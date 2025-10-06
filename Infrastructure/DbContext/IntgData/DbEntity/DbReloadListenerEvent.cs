using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.infra.model;

[Table("reload_listener_event")]
public class DbReloadListenerEvent
{
    [Column("id")]
    public int Id { get; set; }
    [Column("event_name")]
    public string EventName { get; set; } = string.Empty;
    [Column("entity_name")]
    public string EntityName { get; set; } = string.Empty;
    [Column("changed_entity")]
    public string ChangedEntity { get; set; } = string.Empty;
    [Column("prevvalues")]
    public string PrevValues { get; set; } = string.Empty;
    [Column("created_by")]
    public string CreatedBy { get; set; } = string.Empty;
    [Column("cdate")]
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();
}