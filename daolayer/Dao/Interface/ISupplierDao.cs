using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface ISupplierDao : IScopedService 
{
    Task<List<ExportData<SupplierExportDto>>> GetAllSuppliers(string query);
    Task<List<ExportData<SupplierExportDto>>> GetAllSuppliersData(string query);

    SupplierExportDto GetSupplier(int suppKey);
}