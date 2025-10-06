using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IInventoryBalanceDao : IScopedService
{
    Task<List<ExportData<InventoryBalanceDto>>> GetAllInventoryBalances(string query);
}