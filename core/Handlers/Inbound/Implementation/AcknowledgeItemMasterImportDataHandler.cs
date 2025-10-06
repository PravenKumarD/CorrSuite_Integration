using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IAcknowledgeItemMasterImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeItemMasterImportDataHandler: IAcknowledgeItemMasterImportDataHandler
{
    private readonly ILogger<AcknowledgeFieldImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    public AcknowledgeItemMasterImportDataHandler(ILogger<AcknowledgeFieldImportDataHandler> logger, IAckMessageRepo ackMessageRepo,
        IAcknowledgeHandlerContextAccessor contextAccessor)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
    }
    
    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing acknowledge item master data");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        var acknowledgeItemMasterResponse = Deserialize<AcknowledgeItemMasterTypeEFI>(message.Payload);

        var itemMasterValues = acknowledgeItemMasterResponse?.DataArea?.ItemMaster;       
        
        if (itemMasterValues != null && itemMasterValues.Length > 0 & itemMasterValues.Any(itemMasterValue => itemMasterValue.actionCode == ActionCodeEnumerationTypeEFI.Rejected))
        {
            errorMessage = string.Join("\n", itemMasterValues.Where(im => im.actionCode == ActionCodeEnumerationTypeEFI.Rejected)
                .Select(im => im.Extension != null && im.Extension.Length > 0
                && im.Extension[0]?.ErrorInformation?.userMessage != null
                ? im.Extension[0].ErrorInformation.userMessage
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
            EntityName = "ItemMaster"            
        };
    }
}