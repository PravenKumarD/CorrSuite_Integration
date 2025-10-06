using System.Data;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;
using Microsoft.Extensions.Logging;

namespace corr.integration.daolayer;

public class ConvertingScheduleDao : IConvertingScheduleDao
{
    private IDbConnection _dbConnection;
    private ILogger<ConvertingScheduleDao> _logger;

    public ConvertingScheduleDao(ICorrTransDBConnection corrTransactionDBConenction, ILogger<ConvertingScheduleDao> logger)
    {
        _dbConnection = corrTransactionDBConenction.GetSqlConnection();
        _logger = logger;
    }

    public async Task<List<ExportData<ConvertingScheduleDto>>> GetAllConvertingSchedule(string transQuery, string convertSchedQuery)
    {
        try
        {
            _logger.LogInformation("Loading Converting Schedule data with transaction query: {TransQuery}", transQuery);
            var psTransactions = (await _dbConnection.QueryAsync<int>(transQuery)).ToList();
            _logger.LogInformation("Found {Count} transaction records for Converting Schedule", psTransactions.Count);

            if (psTransactions.Count == 0)
            {
                _logger.LogWarning("No transactions found for Converting Schedule. Returning empty result.");
                return new List<ExportData<ConvertingScheduleDto>>();
            }

            _logger.LogInformation("Executing Converting Schedule query: {ConvertSchedQuery}", convertSchedQuery);
            var result = await _dbConnection.QueryAsync<ConvertingScheduleDto>(convertSchedQuery, new { Indexes = psTransactions });
            _logger.LogInformation("Retrieved {Count} Converting Schedule records", result.Count());

            return result.Select(x =>
            {
                return new ExportData<ConvertingScheduleDto>
                {
                    Data = x
                };
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading Converting Schedule data. Error message: {errorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_CONVERTING_SCHEDULES, ex.Message);
        }
    }
}