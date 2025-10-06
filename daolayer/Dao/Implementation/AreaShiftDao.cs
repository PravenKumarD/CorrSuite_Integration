using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class AreaShiftDao : IAreaShiftDao
{
    IDbConnection _connection;
    public AreaShiftDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();    
    }

    public async Task<List<ExportData<AreaShiftDto>>> GetAllAreaShft(string query)
    {
        var result = await _connection.QueryAsync<AreaShiftDto>(query);
        return result.Select(x =>
        {
            return new ExportData<AreaShiftDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}