using System.Data;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.corrdbrepo;

public class ScheduleDao : IScheduleDao
{
    private readonly ILogger<ScheduleDao> _logger;
    private readonly IDbConnection _connection;
    public ScheduleDao(ILogger<ScheduleDao> logger, ICorrBizDBConnection connection)
    {
        _logger = logger;
        _connection = connection.GetSqlConnection();
    }

    public async Task<List<ExportData<ScheduleDto>>> GetSchedulesAsync(string query)
    {
        var result = await _connection.QueryAsync<ScheduleDto>(query);
        return result.Select(x =>
        {
            return new ExportData<ScheduleDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
}