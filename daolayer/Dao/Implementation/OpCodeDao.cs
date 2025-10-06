using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class OpCodeDao : IOpCodeDao
{
    IDbConnection _connection;
    public OpCodeDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<StopReasDto>>> GetAllOpCodes(string query)
    {
        var result = await _connection.QueryAsync<StopReasDto>(query);
        return result.Select(x =>
        {
            return new ExportData<StopReasDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}