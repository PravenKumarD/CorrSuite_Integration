namespace corr.integration.intg.entity;

public class BulkSyncCreatorDto
{
    public List<EventListenerDto> EventListeners { get; set; } = new List<EventListenerDto>();
    public List<EventTargetDto> EventTargets { get; set; } = new List<EventTargetDto>();
    public string Tag { get; set; } = string.Empty;
    public string Color { get; set; } = "#000000";
}