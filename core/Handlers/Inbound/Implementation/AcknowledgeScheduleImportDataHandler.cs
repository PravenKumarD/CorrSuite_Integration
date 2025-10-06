using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IAcknowledgeScheduleImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeScheduleImportDataHandler: IAcknowledgeScheduleImportDataHandler
{
    private readonly ILogger<AcknowledgeFieldImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    public AcknowledgeScheduleImportDataHandler(ILogger<AcknowledgeFieldImportDataHandler> logger, IAckMessageRepo ackMessageRepo,
        IAcknowledgeHandlerContextAccessor contextAccessor)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
    }
    
    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing acknowledge schedule data");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        var acknowledgeScheduleResponse = Deserialize<NotifyAcknowledgeScheduleTypeEFI>(message.Payload);

        var scheduleValues = acknowledgeScheduleResponse?.DataArea?.Schedule;

        if (scheduleValues != null && scheduleValues.Length > 0 && scheduleValues.Any(scheduleValue => scheduleValue.actionCode == ActionCodeEnumerationTypeEFI.Rejected))
        {
            errorMessage = string.Join("\n", scheduleValues.Where(sv => sv.actionCode == ActionCodeEnumerationTypeEFI.Rejected)
               .Select(sv => sv.Extension != null && sv.Extension.Length > 0
               && sv.Extension[0]?.ErrorInformation?.userMessage != null
               ? sv.Extension[0].ErrorInformation.userMessage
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
            EntityName = "Schedule"            
        };
    }
}