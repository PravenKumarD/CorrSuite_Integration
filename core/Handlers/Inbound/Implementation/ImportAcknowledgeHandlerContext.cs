using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public class ImportAcknowledgeHandlerContext: IImportAcknowledgeHandlerContext {

   public IImportMessageRepo ImportMessageRepo { get; set; }
}
