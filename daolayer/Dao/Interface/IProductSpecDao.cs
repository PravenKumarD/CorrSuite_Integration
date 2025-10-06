using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IProductSpecDao : IScopedService
{
    Task<List<ExportData<ProductSpecDto>>> GetAllProductSpecs(string query);
    Task<List<ExportData<ProductSpecDto>>> GetAllProductSpecsData(string query);
    ProductSpecDto GetProductSpec(int productLink, int productRevisionLink = 0, int? estimateLink = 0);

    ProductSpecDto GetProductSpecAPI(int productLink);
}