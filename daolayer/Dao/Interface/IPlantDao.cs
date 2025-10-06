using corr.integration.domain;
using corr.integration.common;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IPlantDao: IScopedService {
    Task<PlantDto> CreatePlantAsync(PlantDto plantDto);
    Task<PlantDto?> GetPlantByCode(string plantCode);
    Task<List<ExportData<PlantDto>>> GetAllPlants(string query);
}