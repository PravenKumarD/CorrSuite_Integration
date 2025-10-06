using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler
{
    public class BoardGradeImportDataHandler : IBoardGradeImportDataHandler
    {
        private readonly IBoardGradeRepo _boardGradeRepo;
        private readonly ILogger<BoardGradeImportDataHandler> _logger;

        public BoardGradeImportDataHandler(IBoardGradeRepo boardGradeRepo, ILogger<BoardGradeImportDataHandler> logger)
        {
            _boardGradeRepo = boardGradeRepo;
            _logger = logger;
        }

        public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
        {
            var _res = new ImportRetValue()
            {
                EntityName = "BoardGrade"
            };

            _logger.LogInformation("Received BoardGrade message. Importing Board Grade data");

            var _boardGradeDto = CoreUtils.DeserializeObject<List<BoardGradeDto>>(message.Payload ?? string.Empty, "BoardGrades", ref _res);
            if (_boardGradeDto != null)
            {
                var responsePayload = await _boardGradeRepo.SaveBoardGrades(_boardGradeDto);

                return CoreUtils.GetImportRetValue(responsePayload, "BoardGrades");
            }

            _logger.LogError("Failed to import Board Grade data.");
            return _res;
        }
    }
}