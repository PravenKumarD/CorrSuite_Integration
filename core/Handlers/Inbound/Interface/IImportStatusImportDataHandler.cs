using corr.integration.common.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.handler
{
    public interface IImportStatusImportDataHandler : IScopedService
    {
        public ResponsePayload? GetTransactionStatus(int? transactionIndex);
    }
}