using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IImportAcknowledgeHandlerContext {
    IImportMessageRepo ImportMessageRepo { get; set; }
}
