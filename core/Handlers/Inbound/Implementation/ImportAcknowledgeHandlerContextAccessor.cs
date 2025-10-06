namespace corr.integration.core.handler;

public class ImportAcknowledgeHandlerContextAccessor: IImportAcknowledgeHandlerContextAccessor {

    private static readonly AsyncLocal<ImportAcknowledgeHandlerContext> _context = new ();

    public ImportAcknowledgeHandlerContext? Current
    {
        get => _context.Value;
        set => _context.Value = value;
    }
}
