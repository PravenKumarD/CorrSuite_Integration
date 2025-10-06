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

public class CorrugatorProductionDao : ICorrugatorProductionDao
{

    private readonly IMapper _mapper;
    private IDbConnection _dbConnection;
    private ILogger<CorrugatorProductionDao> _logger;

    private async Task<List<T>> GetDataFromQuery<T>(Dictionary<string, string> corrProdQueries, string key, List<int> psTransactions)
    {
        if (corrProdQueries.TryGetValue(key, out string? _query) && (_dbConnection != null))
        {
            _logger.LogInformation("Executing query {Key}: {Query}", key, _query);
            return (await _dbConnection.QueryAsync<T>(_query, new { Indexes = psTransactions })).ToList();
        }

        return new List<T>();
    }

    public CorrugatorProductionDao(ICorrTransDBConnection corrTransactionDBConenction, IMapper mapper, ILogger<CorrugatorProductionDao> logger)
    {
        _dbConnection = corrTransactionDBConenction.GetSqlConnection();
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<ExportData<CorrugatorProductionsDto>>> GetAllCorrugatorProductions(string transQuery, Dictionary<string, string> corrProdQueries)
    {
        try
        {
            _logger.LogInformation("Loading Corrugator Productions data with transaction query: {TransQuery}", transQuery);
            var psTransactions = (await _dbConnection.QueryAsync<int>(transQuery)).ToList();
            _logger.LogInformation("Found {Count} transaction records for Corrugator Productions", psTransactions.Count);

            if (psTransactions.Count == 0)
            {
                _logger.LogWarning("No transactions found for Corrugator Productions. Returning empty result.");
                return new List<ExportData<CorrugatorProductionsDto>>();
            }

            var corrProductions = await GetDataFromQuery<CorrugatorProd>(corrProdQueries, "corrproduction", psTransactions);
            _logger.LogInformation("Retrieved {Count} Corrugator Productions records", corrProductions.Count);
            var corrDownTime = await GetDataFromQuery<CorrugatorDown>(corrProdQueries, "corrdown", psTransactions);
            _logger.LogInformation("Retrieved {Count} Corrugator Down Time records", corrDownTime.Count);
            var corrWaste = await GetDataFromQuery<CorrugatorWaste>(corrProdQueries, "corrwaste", psTransactions);
            _logger.LogInformation("Retrieved {Count} Corrugator Waste records", corrWaste.Count);

            var exportDataList = new List<ExportData<CorrugatorProductionsDto>>();

            foreach (var index in psTransactions)
            {
                var prod = corrProductions.FirstOrDefault(x => x.TRANSACTIONINDEX == index);

                var downTimes = corrDownTime
                    .Where(x => x.TRANSACTIONINDEX == index)
                    .Select(dt => _mapper.Map<DownTimeDto>(dt))
                    .ToList();

                var wastes = corrWaste
                    .Where(x => x.TRANSACTIONINDEX == index)
                    .Select(w => _mapper.Map<WasteDto>(w))
                    .ToList();

                _logger.LogInformation("Mapping Corrugator Production for transaction index: {Index}", index);
                var corrProdDto = _mapper.Map<CorrugatorProductionsDto>(prod);

                corrProdDto.Setup = new SetupDto();
                _mapper.Map(prod, corrProdDto.Setup);

                corrProdDto.DownTime = downTimes;
                corrProdDto.Waste = wastes;

                exportDataList.Add(new ExportData<CorrugatorProductionsDto> { Data = corrProdDto });
            }

            _logger.LogInformation("Returning {Count} Corrugator Production export data records", exportDataList.Count);
            return exportDataList;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading Corrugator Productions data. Error message: {errorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_CORRUGATOR_PRODUCTIONS, ex.Message);
        }
    }
}