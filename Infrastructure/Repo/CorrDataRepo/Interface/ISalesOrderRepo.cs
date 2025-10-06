using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface ISalesOrderRepo : IScopedService
{
    Task<List<SalesOrderDto>> UpdateSalesOrderAsync(List<SalesOrderDto> SalesOrdersDto);
}