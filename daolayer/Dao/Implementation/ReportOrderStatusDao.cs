using System.Data;
using System.Data.SqlClient;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;
using Microsoft.Extensions.Logging;

namespace corr.integration.daolayer;

public class ReportOrderStatusDao : IReportOrderStatusDao
{
    private IDbConnection _dbConnection;
    private ILogger<ReportOrderStatusDao> _logger;

    public ReportOrderStatusDao(ICorrTransDBConnection corrTransactionDBConenction, ILogger<ReportOrderStatusDao> logger)
    {
        _dbConnection = corrTransactionDBConenction.GetSqlConnection();
        _logger = logger;
    }


    public async Task<List<ExportData<ReportOrderStatusDto>>> GetAllReportOrderStatuses(string transQuery, string reportOrderStatusQuery)
    {
        try
        {
            _logger.LogInformation("Loading Report Order Status data with transaction query: {TransQuery}", transQuery);
            var psTransactions = (await _dbConnection.QueryAsync<int>(transQuery)).ToList();
            _logger.LogInformation("Found {Count} transaction records for Report Order Status", psTransactions.Count);

            if (psTransactions.Count == 0)
            {
                _logger.LogWarning("No transactions found for Report Order Status. Returning empty result.");
                return new List<ExportData<ReportOrderStatusDto>>();
            }

            _logger.LogInformation("Executing Report Order Status query: {ReportOrderStatusQuery}", reportOrderStatusQuery);
            var result = await _dbConnection.QueryAsync<ReportOrderStatusDto>(reportOrderStatusQuery, new { Indexes = psTransactions });
            _logger.LogInformation("Retrieved {Count} Report Order Status records", result.Count());

            return result.Select(x =>
            {
                return new ExportData<ReportOrderStatusDto>
                {
                    Data = x
                };
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading Report Order Status data. Error message: {errorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_REPORT_ORDER_STATUS, ex.Message);
        }
    }
}