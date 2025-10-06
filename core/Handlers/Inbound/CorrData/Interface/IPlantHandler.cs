using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IPlantHandler: IScopedService {
    Task<ApiResponse<PlantDto>> CreatePlantAsync(PlantDto plantDto);
}