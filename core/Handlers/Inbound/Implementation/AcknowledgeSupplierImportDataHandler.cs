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

public interface IAcknowledgeSupplierImportDataHandler: IImportDataHandler<AcknoledgementMessageDto>
{
   
}

public class AcknowledgeSupplierImportDataHandler: IAcknowledgeSupplierImportDataHandler
{
    private readonly ILogger<AcknowledgeSupplierImportDataHandler> _logger;
    private readonly IAcknowledgeHandlerContextAccessor _contextAccessor;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly BCDResponseProcessor _responseProcessor;
    CorrDataDbContext dbContext;
    
    public AcknowledgeSupplierImportDataHandler(
        ILogger<AcknowledgeSupplierImportDataHandler> logger,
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
        _logger.LogInformation("Processing acknowledge supplier data from BCD");
        var errorMessage = string.Empty;
        var acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Sent;

        try
        {
            // Parse the BCD response using the common processor
            var bcdResponse = _responseProcessor.ParseBCDResponse<BCDSupplierResponse>(message.Payload, "Supplier");

            if (bcdResponse != null)
            {
                if (bcdResponse.IsSuccess && !string.IsNullOrEmpty(bcdResponse.EntityId))
                {
                    // Success - update external ID in database
                    UpdateExternalIdInDatabase((BCDSupplierResponse)bcdResponse);
                    acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Accepted;
                    _logger.LogInformation($"Successfully processed supplier with BCD ID: {bcdResponse.EntityId}");
                }
                else
                {
                    errorMessage = bcdResponse.ErrorMessage ?? "Unknown error from BCD";
                    acknowledgeStatus = IntegrationMessageAcknowledgeStatus.Failed;
                    _logger.LogError($"BCD returned error for supplier: {errorMessage}");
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
            _logger.LogError(ex, "Error processing supplier acknowledgement");
        }
        
        if(_contextAccessor.Current != null) 
        { 
            await _contextAccessor.Current.AckMessageRepo.UpdateAcknowledgementStatus(_contextAccessor.Current.AckMsgId, acknowledgeStatus, errorMessage);
        }

        return new ImportRetValue()
        {
            EntityName = "Supplier",
            status = acknowledgeStatus == IntegrationMessageAcknowledgeStatus.Accepted ? 
                ImportIntegrationMessageStatus.Processed : ImportIntegrationMessageStatus.FailedToProcess
        };
    }
    
    private void UpdateExternalIdInDatabase(BCDSupplierResponse bcdResponse)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        try
        {
            // Update the Supplier with BCD external ID
            if (!string.IsNullOrEmpty(bcdResponse.EntityId))
            {
                PBS.Utilities.ExternalCodeHelper.CreateExternalCode(dbContext, bcdResponse.Number ?? 0, ExternalCode.ExternalCodeTypes.SUPPLIER, bcdResponse.EntityId, PBS.Utilities.ExternalCodeEnum.BCD);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to update external ID for BCD entity {bcdResponse.EntityId}");
            throw;
        }
    }
}

public class BCDSupplierResponse : BCDResponseBase
{

}