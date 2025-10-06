using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IEntityToExportRepo: IScopedService {
    Task<List<EntityToExport>> GetEntitiesToExport(string entityName);
    Task<EntityToExport> StartEntityToExportAsync(EntityToExport entityToExport);
    Task<EntityToExport?> UpdateEntityToExport(EntityToExport entityToExport);
}