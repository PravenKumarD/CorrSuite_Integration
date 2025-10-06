using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class TransactDao : ITransactDao
{
    IDbConnection _connection;
    public TransactDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<TransactDto>>> GetAllTransactions(string query)
    {
        var result = await _connection.QueryAsync<TransactDto>(query);
        return result.Select(x =>
        {
            return new ExportData<TransactDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}