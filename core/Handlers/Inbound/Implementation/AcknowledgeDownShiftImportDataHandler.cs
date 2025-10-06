using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IAcknowledgeDownShiftImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeDownShiftImportDataHandler: IAcknowledgeDownShiftImportDataHandler
{
    private readonly ILogger<AcknowledgeDownShiftImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    public AcknowledgeDownShiftImportDataHandler(ILogger<AcknowledgeDownShiftImportDataHandler> logger, IAckMessageRepo ackMessageRepo,
        IAcknowledgeHandlerContextAccessor contextAccessor)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
    }
    
    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing acknowledge downshift/downtime data");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        var acknowledgeMaintenanceOrderResponse = Deserialize<AcknowledgeMaintenanceOrderTypeEFI>(message.Payload);

        var acknowledgeMaintenanceOrderValues = acknowledgeMaintenanceOrderResponse?.DataArea?.MaintenanceOrder;

         if (acknowledgeMaintenanceOrderValues != null && acknowledgeMaintenanceOrderValues.Length > 0 && acknowledgeMaintenanceOrderValues.Any(acknowledgeMaintenanceOrderValue => acknowledgeMaintenanceOrderValue?.MaintenanceOrderHeader?.actionCode == ActionCodeEnumerationTypeEFI.Rejected)) { 
            
            acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
            
         }else {
            acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Accepted;
         }
         
         if(_contextAccessor.Current != null) { 

            await  _contextAccessor.Current.AckMessageRepo.UpdateAcknowledgementStatus(_contextAccessor.Current.AckMsgId, acknowledgeStatus, errorMessage);
         }

        return new ImportRetValue()
        {
            EntityName = "Downshift"            
        };
    }
}