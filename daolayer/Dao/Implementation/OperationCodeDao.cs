using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class OperationCodeDao : IOperationCodeDao
{
    IDbConnection _connection;
    public OperationCodeDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<OpCodeDto>>> GetAllOperationCodes(string query)
    {
        var result = await _connection.QueryAsync<OpCodeDto>(query);
        return result.Select(x =>
        {
            return new ExportData<OpCodeDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}