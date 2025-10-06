using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IProductionOrderDao : IScopedService
{
    Task<List<ExportData<ProductionOrderExportDto>>> GetAllProductionOrders(string query);
    Task<List<ExportData<ProductionOrderExportDto>>> GetAllProductionOrdersData(string query);

    ProductionOrderExportDto GetProductionOrder(int orderLink);
}