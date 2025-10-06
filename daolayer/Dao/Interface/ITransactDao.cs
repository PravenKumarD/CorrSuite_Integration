using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface ITransactDao : IScopedService
{
    Task<List<ExportData<TransactDto>>> GetAllTransactions(string query);
}