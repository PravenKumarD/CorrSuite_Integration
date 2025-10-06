using System.Data;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class MachineShiftDao : IMachineShiftDao
{
    IDbConnection _connection;
    
    public MachineShiftDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<AreaShiftDto>> GetRawMachineShftData(string query)
    {
        return (List<AreaShiftDto>)await _connection.QueryAsync<AreaShiftDto>(query);
    }
}
