using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class WasteCodeDao : IWasteCodeDao
{
    IDbConnection _connection;
    public WasteCodeDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<WastReasDto>>> GetAllWasteCodes(string query)
    {
        var result = await _connection.QueryAsync<WastReasDto>(query);
        return result.Select(x =>
        {
            return new ExportData<WastReasDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}