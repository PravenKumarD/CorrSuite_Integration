using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IEntityStatusRepo: IScopedService {
    Task<EntityExportStatus?> GetEntityExportStatus(string entityName, int entityId);
    Task<EntityExportStatus> Save(EntityExportStatus entityExportStatus);
    Task<EntityExportStatus> Update(EntityExportStatus entityExportStatus);
}