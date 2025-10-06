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

public interface IAcknowledgeItemImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeItemImportDataHandler: IAcknowledgeItemImportDataHandler
{
    private readonly ILogger<AcknowledgeItemImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly BCDResponseProcessor _responseProcessor;
    CorrDataDbContext dbContext;
    
    public AcknowledgeItemImportDataHandler(
        ILogger<AcknowledgeItemImportDataHandler> logger,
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
        _logger.LogInformation("Processing acknowledge item data from BCD");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        try
        {
            // Parse the BCD response using the common processor
            var bcdResponse = _responseProcessor.ParseBCDResponse<BCDItemResponse>(message.Payload, "Item");

            if (bcdResponse != null)
            {
                if (bcdResponse.IsSuccess && !string.IsNullOrEmpty(bcdResponse.EntityId))
                {
                    // Success - update external ID in database
                    UpdateExternalIdInDatabase((BCDItemResponse)bcdResponse);
                    acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Accepted;
                    _logger.LogInformation($"Successfully processed item with BCD ID: {bcdResponse.EntityId}");
                }
                else
                {
                    errorMessage = bcdResponse.ErrorMessage ?? "Unknown error from BCD";
                    acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
                    _logger.LogError($"BCD returned error for item: {errorMessage}");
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
            _logger.LogError(ex, "Error processing item acknowledgement");
        }
        
        if(_contextAccessor.Current != null) 
        { 
            await _contextAccessor.Current.AckMessageRepo.UpdateAcknowledgementStatus(_contextAccessor.Current.AckMsgId, acknowledgeStatus, errorMessage);
        }

        return new ImportRetValue()
        {
            EntityName = "Item",
            status = acknowledgeStatus == IntegrationMessageAcknowledgeStatus.Accepted ? 
                ImportIntegrationMessageStatus.Processed : ImportIntegrationMessageStatus.FailedToProcess
        };
    }
    
    private void UpdateExternalIdInDatabase(BCDItemResponse bcdResponse)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        try
        {
            // Update the Item with BCD external ID
            if (!string.IsNullOrEmpty(bcdResponse.EntityId))
            {
                PBS.Utilities.ExternalCodeHelper.CreateExternalCode(dbContext, bcdResponse.Number ?? 0, ExternalCode.ExternalCodeTypes.PRODUCT_ESTIMATE, bcdResponse.EntityId, PBS.Utilities.ExternalCodeEnum.BCD);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to update external ID for BCD entity {bcdResponse.EntityId}");
            throw;
        }
    }
}

public class BCDItemResponse : BCDResponseBase
{

}