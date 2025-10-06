using corr.integration.common.model;
using corr.integration.domain;
using eps.radius.common.Interface;


namespace corr.integration.core.repo;

public interface IOrderStatusRepo: IScopedService
{
    public Task<ResponsePayload> SaveOrderStatusSet(List<OrderStatusDto> orderStatusDto);
}

