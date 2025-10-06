using corr.integration.exporthandler;
using corr.integration.core.intgrepo;

namespace corr.integration.handler.factory;

public class ExportHandlerFactory
{
    private static ExportHandlerFactory _instance;
    private List<Type> exporthandlers = new List<Type>();

    private ExportHandlerFactory()
    {
    }

    public static ExportHandlerFactory Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new ExportHandlerFactory();
            }
            return _instance;
        }
    }

    public void Register(Type type)
    {
        // Register the export handler
        this.exporthandlers.Add(type);
    }

    internal List<Type> GetExporters()
    {
        return this.exporthandlers;
    }
}