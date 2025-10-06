using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class MachineDao : IMachineDao
{
    IDbConnection _connection;
    public MachineDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<MachineDto>>> GetAllMachines(string query)
    {
        var result = await _connection.QueryAsync<MachineDto>(query);
        return result.Select(x =>
        {
            return new ExportData<MachineDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}