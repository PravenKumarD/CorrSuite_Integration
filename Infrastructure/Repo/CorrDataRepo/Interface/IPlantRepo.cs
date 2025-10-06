using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IPlantRepo : IScopedService
{
    Task<List<PlantDto>> UpdatePlantAsync(List<PlantDto> PlantsDto);
}