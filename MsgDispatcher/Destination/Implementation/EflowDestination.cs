using com.efi.eflow.netclient.api;
using com.efi.eflow.netclient.data;
using corr.integration.common.model;
using corr.integration.core.intgrepo;

namespace corr.integration.msgdispatcher.destination.impl;

public class EflowDestination: IDestination
{
    IIntgMessageRepo _msgRepo;
    public EflowDestination(IIntgMessageRepo msgRepo)
    {
        _msgRepo = msgRepo;
    }
    public void Send(IntegrationMessage message)
    {
        Console.WriteLine("Sending message to Eflow");
        eFlowClient client = new eFlowClient();
        eFlowAddress address = client.FindEFlowByIp("mdm-devserver.epsqa.epssw.net", 8081);
        string authKey = client.Register("Cti Integration", "cti-intg", address);

        Topic topic = new Topic("cti.integration.test.1");
        client.CreateTopics(address, new List<Topic> { topic }, authKey);

        eFlowMessage eFlowMsg = new eFlowMessage() {
            Address = address,
            Payload = message.Payload,
            BODID = Guid.NewGuid().ToString(),
            Destination = "cti.integration.test.1",
            Sender = "cti-intg",
            CorrelationId = Guid.NewGuid().ToString()
        };

        client.SendMessage(eFlowMsg, authKey);
    }
}