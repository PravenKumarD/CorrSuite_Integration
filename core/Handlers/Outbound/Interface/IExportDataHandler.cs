using corr.integration.common;
using corr.integration.domain;
using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IExportDataHandler<T>: IScopedService where T : IPlantEntity {
    Task<List<ExportData<T>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction);
    Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<T>> data);
    Task<List<ExportData<T>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction);
    Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<T>> data);
}
