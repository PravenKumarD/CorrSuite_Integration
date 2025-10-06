using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.importhandler;
using corr.integration.intg.entity;

namespace DataScanner.Importer.Implementation
{
    public class OrderImporter : IOrderImporter
    {
        private static string ENTITY_NAME = "Order";
        private static string EVENT_NAME = "CreateOrUpdate";
        private static string SOURCE = "3RDMIS";
        private bool status = false;

        private readonly IServiceScopeFactory _serviceScopeFactory;
        private ILogger<OrderImporter> _logger;
        public OrderImporter(IServiceScopeFactory serviceScopeFactory, ILogger<OrderImporter> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }
        public string GetName()
        {
            return "OrderImporter";
        }

        public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
        {
            Importer<OrderImportDto> importer = new Importer<OrderImportDto>(_serviceScopeFactory);
            return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IOrderImportDataHandler));
        }

        public bool IsImporterType(ImportEventHandlerDto eventListener)
        {
            return ((eventListener.EventName == EVENT_NAME) && (eventListener.EntityName == ENTITY_NAME)) ? true : false;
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
