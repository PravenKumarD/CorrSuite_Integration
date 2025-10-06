namespace corr.integration.core.handler;

public class AcknowledgeHandlerContextAccessor: IAcknowledgeHandlerContextAccessor {

    private static readonly AsyncLocal<AcknowledgeHandlerContext> _context = new ();

    public AcknowledgeHandlerContext? Current
    {
        get => _context.Value;
        set => _context.Value = value;
    }
}
