using corr.integration.core.intgrepo;

namespace corr.integration.core.handler;

public class EntityExportHandler: IEntityExportHandler {
    IEventListenerRepo _listenerRepo;
    public EntityExportHandler(IEventListenerRepo listenerRepo) {
        _listenerRepo = listenerRepo;
    }

    public async Task StartEntityExportAsync(string eventname, string entityname) {
        await _listenerRepo.RestartExportFor(eventname, entityname);
    }
}