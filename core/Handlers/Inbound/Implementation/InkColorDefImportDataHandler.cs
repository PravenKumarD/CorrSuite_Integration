using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler
{
    public class InkColorDefImportDataHandler : IInkColorDefImportDataHandler
    {


        private readonly IInkColorDefRepo _inkColorDefRepo;
        private readonly ILogger<InkColorDefImportDataHandler> _logger;

        public InkColorDefImportDataHandler(IInkColorDefRepo inkColorDefImportRepo, ILogger<InkColorDefImportDataHandler> logger)
        {
            _inkColorDefRepo = inkColorDefImportRepo;
            _logger = logger;
        }

        public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
        {
            var _res = new ImportRetValue()
            {
                EntityName = "InkColorDef"
            };

            _logger.LogInformation("Received InkColorDef message. Importing Ink Color Definition data");

            var _inkColorDefTranDto = CoreUtils.DeserializeObject<List<InkColorDefTranDto>>(message.Payload ?? string.Empty, "Inks", ref _res);
            if (_inkColorDefTranDto != null)
            {
                var responsePayload = await _inkColorDefRepo.SaveInkColorDefImport(_inkColorDefTranDto);

                return CoreUtils.GetImportRetValue(responsePayload, "Inks");
            }

            _logger.LogError("Failed to import Ink Color Definition data.");
            return _res;
        }
    }
}