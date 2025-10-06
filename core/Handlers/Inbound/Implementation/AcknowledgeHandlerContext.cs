using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public class AcknowledgeHandlerContext: IAcknowledgeHandlerContext {

    public int AckMsgId { get; set; }
    public IAckMessageRepo AckMessageRepo { get; set; }
}
