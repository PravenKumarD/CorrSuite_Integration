using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public class OrderStatusImportDataHandler : IOrderStatusImportDataHandler
{

    private readonly IOrderStatusRepo _orderStatusRepo;
    private readonly ILogger<OrderStatusImportDataHandler> _logger;

    public OrderStatusImportDataHandler(ILogger<OrderStatusImportDataHandler> logger, IOrderStatusRepo orderStatusRepo)
    {
        _orderStatusRepo = orderStatusRepo;
        _logger = logger;
    }

    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        var _res = new ImportRetValue(){
            EntityName = "OrderStatus"
        };

        _logger.LogInformation("Received Order Status message. Importing Order Status data");

        var _orderStatusDto = CoreUtils.DeserializeObject<List<OrderStatusDto>>(message.Payload ?? string.Empty, "OrderStatus", ref _res);
        if(_orderStatusDto != null)
        {
            var responsePayload = await _orderStatusRepo.SaveOrderStatusSet(_orderStatusDto);
            
            return CoreUtils.GetImportRetValue(responsePayload, "OrderStatus");
        }

        _logger.LogError("Failed to import Order Status data.");
        return _res;
    }
}
    



