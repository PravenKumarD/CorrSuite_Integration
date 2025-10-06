using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.importhandler
{
    public class OrderStatusImporter : IOrderStatusImporter
    {

        private static string ENTITY_NAME = "OrderStatus";
        private static string EVENT_NAME = "CreateOrUpdate";
        private static string SOURCE = "3RDMIS";
        private bool status = false;

        private readonly IServiceScopeFactory _serviceScopeFactory;
        private ILogger<OrderStatusImporter> _logger;

        public OrderStatusImporter(IServiceScopeFactory serviceScopeFactory, ILogger<OrderStatusImporter> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        public string GetName()
        {
            return "OrderStatusImporter";
        }

        public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
        {
            Importer<OrderStatusDto> importer = new Importer<OrderStatusDto>(_serviceScopeFactory);
            return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IOrderStatusImportDataHandler));
        }

        public bool IsImporterType(ImportEventHandlerDto eventListener)
        {
            return ((eventListener.EventName == EVENT_NAME) && (eventListener.EntityName == ENTITY_NAME))? true: false;
        }

        public bool IsStopped()
        {
            return !status;
        }

        public void ResetStatus(bool status)
        {
            this.status = status;
        }
    }
}
