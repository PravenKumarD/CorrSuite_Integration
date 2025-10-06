using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IAcknowledgeHandlerContext {

    int AckMsgId { get; set; }
    IAckMessageRepo AckMessageRepo { get; set; }
}
