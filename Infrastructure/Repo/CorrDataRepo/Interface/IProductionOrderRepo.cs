using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IProductionOrderRepo : IScopedService
{
    Task<List<ProductionOrderExportDto>> UpdateProductionOrderAsync(List<ProductionOrderExportDto> ProductionOrdersDto);
}