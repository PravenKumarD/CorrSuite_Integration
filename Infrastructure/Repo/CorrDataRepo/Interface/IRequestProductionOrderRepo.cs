using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IRequestProductionOrderRepo : IScopedService
{
    Task<List<RequestProductionOrderDto>> RequestProductionOrderAsync(List<RequestProductionOrderDto> requestProductionOrderDto);
}