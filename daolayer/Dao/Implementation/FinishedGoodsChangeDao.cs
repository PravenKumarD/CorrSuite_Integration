using System.Data;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;
using Microsoft.Extensions.Logging;

namespace corr.integration.daolayer;

public class FinishedGoodsChangeDao : IFinishedGoodsChangeDao
{
    private IDbConnection _dbConnection;
    private ILogger<FinishedGoodsChangeDao> _logger;

    public FinishedGoodsChangeDao(ICorrTransDBConnection corrTransactionDBConenction, ILogger<FinishedGoodsChangeDao> logger)
    {
        _dbConnection = corrTransactionDBConenction.GetSqlConnection();
        _logger = logger;
    }

    public async Task<List<ExportData<FinishedGoodsChangeDto>>> GetAllFinishedGoodsChanges(string transQuery, string fgQuery)
    {
        try
        {
            _logger.LogInformation("Loading Finished Goods data with transaction query: {TransQuery}", transQuery);
            var psTransactions = (await _dbConnection.QueryAsync<int>(transQuery)).ToList();
            _logger.LogInformation("Found {Count} transaction records for Finished Goods", psTransactions.Count);

            if (psTransactions.Count == 0)
            {
                _logger.LogWarning("No transactions found for Finished Goods. Returning empty result.");
                return new List<ExportData<FinishedGoodsChangeDto>>();
            }

            _logger.LogInformation("Executing Finished Goods query: {FgQuery}", fgQuery);
            var result = await _dbConnection.QueryAsync<FinishedGoodsChangeDto>(fgQuery, new { Indexes = psTransactions });
            _logger.LogInformation("Retrieved {Count} Finished Goods records", result.Count());

            return result.Select(x =>
            {
                return new ExportData<FinishedGoodsChangeDto>
                {
                    Data = x
                };
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading Finished Goods data. Error message: {errorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_FINISHED_GOODS, ex.Message);
        }
    }
}