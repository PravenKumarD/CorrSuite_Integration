using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IProductSpecRepo : IScopedService
{
    Task<List<ProductSpecDto>> UpdateProductSpecAsync(List<ProductSpecDto> ProductSpecsDto);
}