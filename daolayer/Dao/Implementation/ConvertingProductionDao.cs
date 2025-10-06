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

public class ConvertingProductionDao : IConvertingProductionDao
{

    private readonly IMapper _mapper;
    private IDbConnection _dbConnection;
    private ILogger<ConvertingProductionDao> _logger;

    private async Task<List<T>> GetDataFromQuery<T>(Dictionary<string, string> queries, string key, List<int> indexes)
    {
        if (queries.TryGetValue(key, out string? _query) && (_dbConnection != null))
        {
            _logger.LogInformation("Executing query {Key}: {Query}", key, _query);
            return (await _dbConnection.QueryAsync<T>(_query, new { Indexes = indexes })).ToList();
        }
        return new List<T>();
    }

    public ConvertingProductionDao(ICorrTransDBConnection corrTransactionDBConenction, IMapper mapper, ILogger<ConvertingProductionDao> logger)
    {
        _dbConnection = corrTransactionDBConenction.GetSqlConnection();
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<ExportData<ConvertingProductionsDto>>> GetAllConvertingProductions(string transQuery, Dictionary<string, string> convProdQueries)
    {
        try
        {
            _logger.LogInformation("Loading Converting Productions data with transaction query: {TransQuery}", transQuery);
            var psTransactions = (await _dbConnection.QueryAsync<int>(transQuery)).ToList();
            _logger.LogInformation("Found {Count} transaction records for Converting Productions", psTransactions.Count);

            if (psTransactions.Count == 0)
            {
                _logger.LogWarning("No transactions found for Converting Productions. Returning empty result.");
                return new List<ExportData<ConvertingProductionsDto>>();
            }

            var convProductions = await GetDataFromQuery<ConvertProd>(convProdQueries, "convertingproduction", psTransactions);
            _logger.LogInformation("Retrieved {Count} Converting Productions records", convProductions.Count);
            var convDownTime = await GetDataFromQuery<ConvertDown>(convProdQueries, "convertingdown", psTransactions);
            _logger.LogInformation("Retrieved {Count} Converting Down Time records", convDownTime.Count);
            var convWaste = await GetDataFromQuery<ConvertWaste>(convProdQueries, "convertingwaste", psTransactions);
            _logger.LogInformation("Retrieved {Count} Converting Waste records", convWaste.Count);

            var exportDataList = new List<ExportData<ConvertingProductionsDto>>();

            foreach (var index in psTransactions)
            {
                var prod = convProductions.FirstOrDefault(x => x.TRANSACTIONINDEX == index);

                var downTimes = convDownTime
                    .Where(x => x.TRANSACTIONINDEX == index)
                    .Select(dt => _mapper.Map<ConvProdDownTimeDto>(dt))
                    .ToList();

                var wastes = convWaste
                    .Where(x => x.TRANSACTIONINDEX == index)
                    .Select(w => _mapper.Map<ConvProdWasteDto>(w))
                    .ToList();

                _logger.LogInformation("Mapping Converting Production data ConvertingProductionsDto for transaction: {TransactionIndex}", index);
                var convProdDto = _mapper.Map<ConvertingProductionsDto>(prod);

                convProdDto.Production = new ConvProdDto();
                _mapper.Map(prod, convProdDto.Production);

                convProdDto.DownTime = downTimes;
                convProdDto.Waste = wastes;

                exportDataList.Add(new ExportData<ConvertingProductionsDto> { Data = convProdDto });
            }

            _logger.LogInformation("Returning {Count} Converting Production export data records", exportDataList.Count);

            return exportDataList;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading Converting Productions data. Error message: {errorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_CONVERTING_PRODUCTIONS, ex.Message);
        }
    }
}