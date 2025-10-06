using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.importhandler
{
    public class InkColorDefImporter : IInkColorDefImporter
    {
        private static string ENTITY_NAME = "InkColorDef";
        private static string EVENT_NAME = "CreateOrUpdate";
        private static string SOURCE = "3RDMIS";
        private bool status = false;

        private readonly IServiceScopeFactory _serviceScopeFactory;
        private ILogger<InkColorDefImporter> _logger;

        public InkColorDefImporter(IServiceScopeFactory serviceScopeFactory, ILogger<InkColorDefImporter> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        public string GetName()
        {
            return "InkColorDefImporter";
        }

        public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
        {
            Importer<InkColorDefTranDto> importer = new Importer<InkColorDefTranDto>(_serviceScopeFactory);
            return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IInkColorDefImportDataHandler));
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