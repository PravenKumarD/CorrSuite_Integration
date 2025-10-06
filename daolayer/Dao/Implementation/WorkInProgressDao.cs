using System.Data;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;
using Microsoft.Extensions.Logging;


namespace corr.integration.daolayer;

public class WorkInProgressDao : IWorkInProgressDao
{
    private IDbConnection _dbConnection;
    private ILogger<WorkInProgressDao> _logger;

    public WorkInProgressDao(ICorrTransDBConnection corrTransactionDBConenction, ILogger<WorkInProgressDao> logger)
    {
        _dbConnection = corrTransactionDBConenction.GetSqlConnection();
        _logger = logger;
    }

    public async Task<List<ExportData<WorkInProgressDto>>> GetWorkInProgressDao(string transQuery, string wipQuery)
    {
        try
        {
            _logger.LogInformation("Loading Work In Progress data with transaction query: {TransQuery}", transQuery);
            var psTransactions = (await _dbConnection.QueryAsync<int>(transQuery)).ToList();
            _logger.LogInformation("Found {Count} transaction records for Work In Progress", psTransactions.Count);

            if (psTransactions.Count == 0)
            {
                _logger.LogWarning("No transactions found for Work In Progress. Returning empty result.");
                return new List<ExportData<WorkInProgressDto>>();
            }

            _logger.LogInformation("Executing WIP query: {WipQuery}", wipQuery);
            var result = await _dbConnection.QueryAsync<WorkInProgressDto>(wipQuery, new { Indexes = psTransactions });
            _logger.LogInformation("Retrieved {Count} Work In Progress records", result.Count());

            return result.Select(x =>
            {
                return new ExportData<WorkInProgressDto>
                {
                    Data = x
                };
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading Work In Progress data. Error message: {errorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_WORK_IN_PROGRESS, ex.Message);
        }
    }
}