using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.importhandler;
using corr.integration.intg.entity;

namespace DataScanner.Importer.Implementation
{
    public class BoardGradeImporter : IBoardGradeImporter
    {
        private static string ENTITY_NAME = "BoardGrades";
        private static string EVENT_NAME = "CreateOrUpdate";
        private bool status = false;

        private readonly IServiceScopeFactory _serviceScopeFactory;
        private ILogger<BoardGradeImporter> _logger;

        public BoardGradeImporter(IServiceScopeFactory serviceScopeFactory, ILogger<BoardGradeImporter> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        public string GetName()
        {
            return "BoardGradeImporter";
        }

        public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto importEvent, ImportEventHandlerDto eventHandlerDto, eFlowMessage message)
        {
            Importer<BoardGradeDto> importer = new Importer<BoardGradeDto>(_serviceScopeFactory);
            return await importer.HandleEvent(importEvent, eventHandlerDto, message, this, typeof(IBoardGradeImportDataHandler));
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