using System.Data;
using AutoMapper;
using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;
using datamodel.Models;
using Microsoft.Extensions.Logging;

namespace corr.integration.daolayer;

public class CorrugatorSchedulesDao : ICorrugatorSchedulesDao
{


    private readonly IMapper _mapper;
    private IDbConnection _dbConnection;
    private ILogger<CorrugatorSchedulesDao> _logger;

    public CorrugatorSchedulesDao(ICorrTransDBConnection corrTransactionDBConenction, IMapper mapper, ILogger<CorrugatorSchedulesDao> logger)
    {
        _dbConnection = corrTransactionDBConenction.GetSqlConnection();
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<ExportData<CorrugatorSchedulesDto>>> GetAllCorrugatorSchedules(string transQuery, string corrSchedulesQueries)
    {
        try
        {
            _logger.LogInformation("Loading Corrugator Schedules data with transaction query: {TransQuery}", transQuery);
            var psTransactions = (await _dbConnection.QueryAsync<int>(transQuery)).ToList();
            _logger.LogInformation("Found {Count} transaction records for Corrugator Schedules", psTransactions.Count);

            if (psTransactions.Count == 0)
            {
                _logger.LogWarning("No transactions found for Corrugator Schedules. Returning empty result.");
                return new List<ExportData<CorrugatorSchedulesDto>>();
            }

            _logger.LogInformation("Executing Corrugator Schedules query: {CorrSchedulesQueries}", corrSchedulesQueries);
            var _corrSchedules = await _dbConnection.QueryAsync<CorrugatorSchedule>(corrSchedulesQueries, new { Indexes = psTransactions });
            _logger.LogInformation("Retrieved {Count} Corrugator Schedules records", _corrSchedules.Count());

            var result = new List<CorrugatorSchedulesDto>();

            foreach (var schedule in _corrSchedules)
            {
                var setup = _mapper.Map<CorrScheduleSetupDto>(schedule);
                var dto = new CorrugatorSchedulesDto
                {
                    TRANSACTIONINDEX = schedule.TRANSACTIONINDEX,
                    PLANTID = schedule.PLANTID,
                    CORRCODE = schedule.CORRCODE,
                    Setup = setup
                };

                result.Add(dto);
            }

            _logger.LogInformation("Returning {Count} Corrugator Schedules export data records", result.Count);

            return result.Select(x =>
            {
                return new ExportData<CorrugatorSchedulesDto>
                {
                    Data = x
                };
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading Corrugator Schedules data. Error message: {errorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_CORRUGATOR_SCHEDULES, ex.Message);
        }
    }
}