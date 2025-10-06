namespace corr.integration.core.handler;

public interface IImportAcknowledgeHandlerContextAccessor {

    ImportAcknowledgeHandlerContext? Current { get; set; }
}
