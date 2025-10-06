using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;

namespace corr.integration.daolayer;
public class OrderDao : IOrderDao
{
    IDbConnection _connection;
    public OrderDao(ICorrBizDBConnection connection)
    {
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<OrderWrapperDto>>> GetAllOrders(string query)
    {
        var result = await _connection.QueryAsync<OrderWrapperDto>(query);
        return result.Select(x =>
        {
            return new ExportData<OrderWrapperDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}