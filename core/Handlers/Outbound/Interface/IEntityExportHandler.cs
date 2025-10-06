using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IEntityExportHandler: IScopedService {
    Task StartEntityExportAsync(string eventname, string entityname);
}