using corr.integration.common.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.repo
{
    public interface IPSTransactionRepo : IScopedService
    {
        public Task<bool> UpdateTransactionProcessed(int transactionIndex);
        public Task<bool> UpdateTransactionProcessed(List<int> transactionIndexes);
        public Task<List<int>> GetTransactionIndexes(string transQuery);
    }
}