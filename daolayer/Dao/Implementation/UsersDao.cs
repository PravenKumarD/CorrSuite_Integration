using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class UsersDao : IUsersDao
{
    IDbConnection _connection;
    public UsersDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<UsersDto>>> GetAllUsers(string query)
    {
        var result = await _connection.QueryAsync<UsersDto>(query);
        return result.Select(x =>
        {
            return new ExportData<UsersDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}