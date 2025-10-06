using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler
{
    public class OrderImportDataHandler : IOrderImportDataHandler
    {

        private readonly IOrderImportRepo _orderImportRepo;
        private readonly ILogger<OrderImportDataHandler> _logger;

        public OrderImportDataHandler(IOrderImportRepo orderImportRepo, ILogger<OrderImportDataHandler> logger)
        {
            _orderImportRepo = orderImportRepo;
            _logger = logger;
        }

        public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
        {
            var _res = new ImportRetValue()
            {
                EntityName = "Order"
            };

            _logger.LogInformation("Received OrderImport message. Importing Order data");

            var _orderImportDto = CoreUtils.DeserializeObject<OrderImportDto>(message.Payload ?? string.Empty,
                "Order", ref _res, _logger);
            if (_orderImportDto != null)
            {
                var responsePayload = await _orderImportRepo.SaveOrderImport(_orderImportDto);

                return CoreUtils.GetImportRetValue(responsePayload, "Order");
            }

            _logger.LogError("Failed to import Order data.");
            return _res;
        }
    }
}
