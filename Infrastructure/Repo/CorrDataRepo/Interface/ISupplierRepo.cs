using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface ISupplierRepo : IScopedService
{
    Task<List<SupplierExportDto>> UpdateSupplierAsync(List<SupplierExportDto> SuppliersDto);
}