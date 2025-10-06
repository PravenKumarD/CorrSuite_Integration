using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IExportConfigRepo: IScopedService {
    Task<ExportConfig?> GetExportConfig(string entityName);
    Task<ExportConfig> Save(ExportConfig exportConfig);
    Task<ExportConfig> Update(ExportConfig exportConfig);
}