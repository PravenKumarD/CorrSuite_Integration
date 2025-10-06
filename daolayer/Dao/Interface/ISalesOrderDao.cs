using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface ISalesOrderDao : IScopedService
{
    Task<List<ExportData<SalesOrderDto>>> GetAllSalesOrders(string query);
    Task<List<ExportData<SalesOrderDto>>> GetAllSalesOrdersData(string query);
}