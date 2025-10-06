using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public interface IAcknowledgeFieldImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
}

public class AcknowledgeFieldImportDataHandler: IAcknowledgeFieldImportDataHandler
{
    private readonly ILogger<AcknowledgeFieldImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    public AcknowledgeFieldImportDataHandler(ILogger<AcknowledgeFieldImportDataHandler> logger, IAckMessageRepo ackMessageRepo,
        IAcknowledgeHandlerContextAccessor contextAccessor)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
    }
    
    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing acknowledgment field data");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        var acknowledgeResponse = Deserialize<AcknowledgeFieldTypeEFI>(message.Payload);

        if (acknowledgeResponse?.DataArea?.Field[0]?.actionCode == ActionCodeEnumerationTypeEFI.Accepted){
            acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Accepted;
        }
        else{ 
            var fieldValues = acknowledgeResponse?.DataArea?.Field[0]?.FieldValue;

            if (fieldValues != null && fieldValues.Length > 0 && fieldValues.Any(fieldvalue => fieldvalue.actionCode == ActionCodeEnumerationTypeEFI.Rejected)){
                
                errorMessage = string.Join("\n", fieldValues.Where(fv => fv.actionCode == ActionCodeEnumerationTypeEFI.Rejected)
                    .Select(fv => fv.Extension != null && fv.Extension.Length > 0
                    && fv.Extension[0]?.ErrorInformation?.userMessage != null
                    ? fv.Extension[0].ErrorInformation.userMessage
                    : string.Empty));
                acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
            }
            else{
                acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Accepted;
            }
        }

        if(_contextAccessor.Current != null) { 

            await  _contextAccessor.Current.AckMessageRepo.UpdateAcknowledgementStatus(_contextAccessor.Current.AckMsgId, acknowledgeStatus, errorMessage);
        }

        return new ImportRetValue()
        {
            EntityName = "Fields"            
        };
    }
}