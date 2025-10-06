using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class InventoryBalanceDao : IInventoryBalanceDao
{
    IDbConnection _connection;
    public InventoryBalanceDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<InventoryBalanceDto>>> GetAllInventoryBalances(string query)
    {
        var result = await _connection.QueryAsync<InventoryBalanceDto>(query);
        return result.Select(x =>
        {
            return new ExportData<InventoryBalanceDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}