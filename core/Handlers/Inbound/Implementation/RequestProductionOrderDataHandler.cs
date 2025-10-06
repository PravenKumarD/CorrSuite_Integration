using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.common.exception;
using corr.integration.infrastructure.ctidbrepo;
using Microsoft.Extensions.Configuration;

namespace corr.integration.core.handler;
public interface IRequestProductionOrderDataHandler: IImportDataHandler<RequestProductionOrderDto>
{
}

public class RequestProductionOrderDataHandler : IRequestProductionOrderDataHandler
{
    private readonly IRequestProductionOrderRepo _RequestProductionOrderRepo;
    private readonly ILogger<RequestProductionOrderDataHandler> _logger;
    public RequestProductionOrderDataHandler(ILogger<RequestProductionOrderDataHandler> logger, IRequestProductionOrderRepo requestProductionOrderRepo)
    {
        _RequestProductionOrderRepo = requestProductionOrderRepo;
        _logger = logger;
    }

    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation($"Received RequestProductionOrder message with BODID: {message.BODID}");

        var requestProductionOrderType = Deserialize<RequestProductionOrderTypeEFI>(message.Payload);

        _logger.LogInformation($"Deserialized RequestProductionOrder message with BODID: {message.BODID} without any errors.");

        var productionOrder = requestProductionOrderType?.DataArea?.ProductionOrder?.FirstOrDefault();
        var productionOrderHeader = productionOrder?.ProductionOrderHeader as ProductionOrderHeaderTypeEFI;
        var rItem = (productionOrderHeader != null && productionOrderHeader.Extension != null && productionOrderHeader.Extension.Length > 0)
                    ? (from extension in productionOrderHeader.Extension
                       let orderID = (extension.IDSet != null && extension.IDSet.Length > 0) ? extension.IDSet.FirstOrDefault(id => id.idSetType == IDSetEnumerationTypeEFI.PrimaryID)?
                                                           .ID.FirstOrDefault(id => id.schemeAgencyID == SchemeAgencyEnumerationTypeEFI.PLM)?
                                                           .Value ?? string.Empty
                                                           : string.Empty
                       select new RequestProductionOrderDto
                       {
                           OrderID = orderID
                       }).FirstOrDefault()
                    : null;

        if (rItem == null)
        {
            throw new CorrIntgBizException("OrderID not found in the RequestProductionOrder message payload.");
        }

        List<RequestProductionOrderDto> _reqPOsDto = new List<RequestProductionOrderDto>() { rItem };
        _logger.LogInformation($"RequestProductionOrderDto object created successfully for task ID : {rItem.OrderID}");
        List<RequestProductionOrderDto> _reqPOsDtoUpdated = await _RequestProductionOrderRepo.RequestProductionOrderAsync(_reqPOsDto);
        
        _logger.LogInformation($"Processed RequestProductionOrder message successfully with BODID: {message.BODID}");

        return new ImportRetValue()
        {
            EntityName = "RequestProductionOrder",
            Pkey1 = rItem.OrderID.ToString() ?? string.Empty,
            Pkey2 = rItem.OrderID.ToString() ?? string.Empty,
            Extra = new Dictionary<string, string>() {
                { "status", "Accepted" }
            }
        };

    }
}