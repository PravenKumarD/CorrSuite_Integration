using corr.integration.common.model;
using corr.integration.core.repo;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler
{
    public class ImportStatusImportDataHandler : IImportStatusImportDataHandler
    {
        private readonly IImportStatusRepo _importStatusRepo;
        private readonly ILogger<ImportStatusImportDataHandler> _logger;

        public ImportStatusImportDataHandler(IImportStatusRepo importStatusRepo, ILogger<ImportStatusImportDataHandler> logger)
        {
            _importStatusRepo = importStatusRepo;
            _logger = logger;
        }

        public ResponsePayload? GetTransactionStatus(int? transactionIndex)
        {
            if (transactionIndex.HasValue)
            {
                return _importStatusRepo.GetTransactionStatus(transactionIndex.Value);
            }

            return null;
        }
    }
}