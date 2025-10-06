using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IImportDataHandler<T>: IScopedService where T : IPlantEntity {

    Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener,
        ImportEventHandlerDto handlerDto,
        eFlowMessage message);
}
