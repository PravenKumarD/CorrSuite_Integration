namespace corr.integration.core.handler;

public interface IAcknowledgeHandlerContextAccessor {

    AcknowledgeHandlerContext? Current { get; set; }
}
