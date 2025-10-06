namespace corr.integration.handler.factory;

public class ImportHandlerFactory
{
    private static ImportHandlerFactory _instance;
    private List<Type> importhandlers = new List<Type>();

    private ImportHandlerFactory()
    {
    }

    public static ImportHandlerFactory Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new ImportHandlerFactory();
            }
            return _instance;
        }
    }

    public void Register(Type type)
    {
        // Register the export handler
        this.importhandlers.Add(type);
    }

    internal List<Type> GetImporters()
    {
        return this.importhandlers;
    }
}