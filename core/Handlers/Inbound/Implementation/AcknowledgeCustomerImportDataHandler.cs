using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IAcknowledgeCustomerImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeCustomerImportDataHandler: IAcknowledgeCustomerImportDataHandler
{
    private readonly ILogger<AcknowledgeFieldImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    public AcknowledgeCustomerImportDataHandler(ILogger<AcknowledgeFieldImportDataHandler> logger, IAckMessageRepo ackMessageRepo,
        IAcknowledgeHandlerContextAccessor contextAccessor)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
    }
    
    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing acknowledge customer data");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        var acknowledgeCustomerPartyMasterResponse = Deserialize<AcknowledgeCustomerPartyMasterTypeEFI>(message.Payload);

        var customerPartyMasterValues = acknowledgeCustomerPartyMasterResponse?.DataArea?.CustomerPartyMaster;
        
        if (customerPartyMasterValues != null && customerPartyMasterValues.Length > 0 && customerPartyMasterValues.Any(customerPartyMasterValue => customerPartyMasterValue.actionCode == ActionCodeEnumerationTypeEFI.Rejected)) { 
            
            errorMessage = string.Join("\n", customerPartyMasterValues.Where(cm => cm.actionCode == ActionCodeEnumerationTypeEFI.Rejected)
                .Select(cm => cm.Extension != null && cm.Extension.Length > 0
                && cm.Extension[0]?.ErrorInformation?.userMessage != null
                ? cm.Extension[0].ErrorInformation.userMessage
                : string.Empty));
            acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
        }
        else{
            
            acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Accepted;
        }
        
        if(_contextAccessor.Current != null) { 

            await  _contextAccessor.Current.AckMessageRepo.UpdateAcknowledgementStatus(_contextAccessor.Current.AckMsgId, acknowledgeStatus, errorMessage);
        }

        return new ImportRetValue()
        {
            EntityName = "Customer"            
        };
    }
}