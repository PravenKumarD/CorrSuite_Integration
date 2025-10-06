using System.Data;
using corr.integration.domain;
using corr.integration.common;
using Dapper;
using Microsoft.Extensions.Logging;
using corr.integration.core.repo;
//using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.daolayer;

public class PlantDao: IPlantDao {
    private readonly ILogger<PlantDao> _logger;
    private readonly IDbConnection _connection;

    public PlantDao(ILogger<PlantDao> logger, ICorrBizDBConnection connection) {
        _logger = logger;
        _connection = connection.GetSqlConnection();
    }

    public async Task<PlantDto> CreatePlantAsync(PlantDto plantDto) {
        _logger.LogInformation("CreatePlantAsync called with plantDto: {plantDto}", plantDto);
        var result = await _connection.QueryAsync<PlantDto>("""
            INSERT INTO Plant (PlantLink, PlantID, PlantName, BPOverheadCostPerArea, BPDefShipCostPerEquivalentArea) VALUES
            (@PlantLink, @PlantID, @PlantName, @BPOverheadCostPerArea, @BPDefShipCostPerEquivalentArea)
            """, plantDto);
        var retVal = result.FirstOrDefault();
        _logger.LogInformation("CreatePlantAsync Created plant successfully");
        return plantDto;
    }

    public async Task<PlantDto?> GetPlantByCode(string plantCode) {
        var result = await _connection.QueryAsync<PlantDto>("SELECT top 1 * FROM Plant where PlantCode = @PlantCode", new { PlantCode = plantCode });
        return result.FirstOrDefault();
    }

    public async Task<List<ExportData<PlantDto>>> GetAllPlants(string query) {        
        var result = await _connection.QueryAsync<PlantDto>(query);
        return result.Select(x => {
            return new ExportData<PlantDto> {Data = x, Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }};
        }).ToList();
    }
}