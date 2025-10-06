using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IAcknowledgeInventoryBalanceImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeInventoryBalanceImportDataHandler: IAcknowledgeInventoryBalanceImportDataHandler
{
    private readonly ILogger<AcknowledgeFieldImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    public AcknowledgeInventoryBalanceImportDataHandler(ILogger<AcknowledgeFieldImportDataHandler> logger, IAckMessageRepo ackMessageRepo,
        IAcknowledgeHandlerContextAccessor contextAccessor)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
    }
    
    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing acknowledge inventory balance data");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        var acknowledgeInventoryBalanceResponse = Deserialize<AcknowledgeInventoryBalanceTypeEFI>(message.Payload);

        var inventoryBalanceValues = acknowledgeInventoryBalanceResponse?.DataArea?.InventoryBalance;      
        
        if (inventoryBalanceValues != null && inventoryBalanceValues.Length > 0 && inventoryBalanceValues.Any(inventoryBalanceValue => inventoryBalanceValue.actionCode == ActionCodeEnumerationTypeEFI.Rejected))
        {
            errorMessage = string.Join("\n", inventoryBalanceValues.Where(ib => ib.actionCode == ActionCodeEnumerationTypeEFI.Rejected)
                .Select(ib => ib.Extension != null && ib.Extension.Length > 0
                && ib.Extension[0]?.ErrorInformation?.userMessage != null
                ? ib.Extension[0].ErrorInformation.userMessage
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
            EntityName = "Inventorybalance"            
        };
    }
}