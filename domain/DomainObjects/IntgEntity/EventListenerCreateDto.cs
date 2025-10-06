namespace corr.integration.intg.entity;

public class EventListenerCreateDto {
    public EventListenerDto Listener { get; set; }
    public EventListenerConfigDto EventConfig { get; set; }
    public List<EventTargetDto> Targets { get; set; }
}