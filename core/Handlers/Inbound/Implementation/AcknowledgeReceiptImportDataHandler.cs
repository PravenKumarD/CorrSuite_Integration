using com.efi.eflow.netclient.data;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.ctidb.model;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using corr.integration.core.intgrepo;
using System.Text.Json;
using PBS.Utilities;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;
using static core.Extensions.BODExtension;

namespace corr.integration.core.handler;

public interface IAcknowledgeReceiptImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeReceiptImportDataHandler: IAcknowledgeReceiptImportDataHandler
{
    private readonly ILogger<AcknowledgeReceiptImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly BCDResponseProcessor _responseProcessor;
    CorrDataDbContext dbContext;
    
    public AcknowledgeReceiptImportDataHandler(
        ILogger<AcknowledgeReceiptImportDataHandler> logger,
        IAcknowledgeHandlerContextAccessor contextAccessor,
        IServiceScopeFactory serviceScopeFactory, CorrDataDbContext ctiDbContext)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
        _serviceScopeFactory = serviceScopeFactory;
        _responseProcessor = new BCDResponseProcessor(_logger);
        dbContext = ctiDbContext;
    }
    
    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Processing acknowledge receipt data from BCD");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        try
        {
            // Parse the BCD response using the common processor
            var bcdResponse = _responseProcessor.ParseBCDResponse<BCDReceiptResponse>(message.Payload, "Receipt");

            if (bcdResponse != null)
            {
                if (bcdResponse.IsSuccess && !string.IsNullOrEmpty(bcdResponse.EntityId))
                {
                    // Success - update external ID in database
                    await UpdateExternalIdInDatabase((BCDReceiptResponse)bcdResponse);
                    acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Accepted;
                    _logger.LogInformation($"Successfully processed receipt with BCD ID: {bcdResponse.EntityId}");
                }
                else
                {
                    errorMessage = bcdResponse.ErrorMessage ?? "Unknown error from BCD";
                    acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
                    _logger.LogError($"BCD returned error for receipt: {errorMessage}");
                }
            }
            else
            {
                errorMessage = "Failed to deserialize BCD response";
                acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
                _logger.LogError("BCD response deserialization returned null");
            }
        }
        catch (Exception ex)
        {
            errorMessage = $"Failed to process BCD response: {ex.Message}";
            acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
            _logger.LogError(ex, "Error processing receipt acknowledgement");
        }
        
        if(_contextAccessor.Current != null) 
        { 
            await _contextAccessor.Current.AckMessageRepo.UpdateAcknowledgementStatus(_contextAccessor.Current.AckMsgId, acknowledgeStatus, errorMessage);
        }

        return new ImportRetValue()
        {
            EntityName = "Receipt",
            status = acknowledgeStatus == IntegrationMessageAcknowledgeStatus.Accepted ? 
                ImportIntegrationMessageStatus.Processed : ImportIntegrationMessageStatus.FailedToProcess
        };
    }
    
    private async Task UpdateExternalIdInDatabase(BCDReceiptResponse bcdResponse)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        try
        {
            // Update the Receipt with BCD external ID
            if (!string.IsNullOrEmpty(bcdResponse.EntityId))
            {
                PBS.Utilities.ExternalCodeHelper.CreateExternalCode(dbContext, bcdResponse.Number ?? 0, ExternalCode.ExternalCodeTypes.RECEIPT_HEAD, bcdResponse.EntityId, PBS.Utilities.ExternalCodeEnum.BCD);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to update external ID for BCD entity {bcdResponse.EntityId}");
            throw;
        }
    }
}

public class BCDReceiptResponse : BCDResponseBase
{

}
