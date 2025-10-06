using corr.integration.common.model;
using eps.radius.common.Interface;

namespace corr.integration.core.repo
{ 
    public interface IImportStatusRepo : IScopedService
    {
        public ResponsePayload? GetTransactionStatus(int? transactionIndex);
    }
}