using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class MachDownDao : IMachDownDao
{
    IDbConnection _connection;
    public MachDownDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<MachDownDto>>> GetAllMachDownData(string query)
    {
        var result = await _connection.QueryAsync<MachDownDto>(query);
        return result.Select(x =>
        {
            return new ExportData<MachDownDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}