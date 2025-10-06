using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IOrderDao : IScopedService
{
    Task<List<ExportData<OrderWrapperDto>>> GetAllOrders(string query);
}