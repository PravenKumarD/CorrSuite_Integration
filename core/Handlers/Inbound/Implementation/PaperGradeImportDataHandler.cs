using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.common.model;
using corr.integration.core.repo;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler
{
    public class PaperGradeImportDataHandler : IPaperGradeImportDataHandler
    {

        private readonly IPaperGradeInfoRepo _paperGradeRepo;
        private readonly ILogger<PaperGradeImportDataHandler> _logger;

        public PaperGradeImportDataHandler(ILogger<PaperGradeImportDataHandler> logger, IPaperGradeInfoRepo paperGradeRepo)
        {
            _paperGradeRepo = paperGradeRepo;
            _logger = logger;
        }

        public async Task<ImportRetValue> ImportData(ImportEventListenerDto listener, ImportEventHandlerDto handler, eFlowMessage message)
        {
            var _res = new ImportRetValue()
            {
                EntityName = "PaperGrades"
            };

            _logger.LogInformation("Received PaperGradeImport message. Importing Paper Grades data");

            var _paperGradeDto = CoreUtils.DeserializeObject<List<PaperGradeInfoDto>>(message.Payload ?? string.Empty, "PaperGrades", ref _res);
            if (_paperGradeDto != null)
            {
                var responsePayload = await _paperGradeRepo.SavePaperGradeInfo(_paperGradeDto);
                
                return CoreUtils.GetImportRetValue(responsePayload, "PaperGrades");
            }

            _logger.LogError("Failed to import Paper Grade data.");
            return _res;
        }
    }
}