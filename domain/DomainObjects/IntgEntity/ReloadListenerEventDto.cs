namespace corr.integration.intg.entity;
public class ReloadListenerEventDto
{
    public int Id { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string ChangedEntity { get; set; } = string.Empty;
    public string PrevValues { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();
}