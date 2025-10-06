using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IAcknowledgeOrderImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeOrderImportDataHandler: IAcknowledgeOrderImportDataHandler
{
    private readonly ILogger<AcknowledgeFieldImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    public AcknowledgeOrderImportDataHandler(ILogger<AcknowledgeFieldImportDataHandler> logger, IAckMessageRepo ackMessageRepo,
        IAcknowledgeHandlerContextAccessor contextAccessor)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
    }
    
    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing acknowledge production order data");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        var acknowledgeProductionOrderResponse = Deserialize<AcknowledgeProductionOrderTypeEFI>(message.Payload);

        var productionOrderValues = acknowledgeProductionOrderResponse?.DataArea?.ProductionOrder;

        if (productionOrderValues != null && productionOrderValues.Length > 0 && productionOrderValues.Any(productionOrderValue => productionOrderValue.actionCode == ActionCodeEnumerationTypeEFI.Rejected))
        {
            errorMessage = string.Join("\n", productionOrderValues.Where(po => po.actionCode == ActionCodeEnumerationTypeEFI.Rejected)
                .Select(po => po.Extension != null && po.Extension.Length > 0
                && po.Extension[0]?.ErrorInformation?.userMessage != null
                ? po.Extension[0].ErrorInformation.userMessage
                : string.Empty));
            acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
        }
        else { 
        
            acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Accepted;  
        }
        
        if(_contextAccessor.Current != null) { 

            await  _contextAccessor.Current.AckMessageRepo.UpdateAcknowledgementStatus(_contextAccessor.Current.AckMsgId, acknowledgeStatus, errorMessage);
        }

        return new ImportRetValue()
        {
            EntityName = "Order"            
        };
    }
}