using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.core.handler;

public interface IRollStockReceiptExportDataHandler : IExportDataHandler<RollStockReceiptDto> { }

public class RollStockReceiptExportDataHandler : IRollStockReceiptExportDataHandler
{
    private readonly IRollStockReceiptDao _rollStockReceiptDao;

    public RollStockReceiptExportDataHandler(IRollStockReceiptDao rollStockReceiptDao)
    {
        _rollStockReceiptDao = rollStockReceiptDao;
    }

    public async Task<List<ExportData<RollStockReceiptDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        var baseQuery = eventListener.EventListenerConfig?.Data;
        if (string.IsNullOrWhiteSpace(baseQuery))
            throw new InvalidOperationException("Rollstock event listener must supply combined head/line query in EventListenerConfig.Data");
        var query = baseQuery + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        return await _rollStockReceiptDao.GetAllRollStockReceipts(query);
    }

    public async Task<List<ExportData<RollStockReceiptDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        var baseQuery = eventListener.EventListenerConfig?.Data;
        if (string.IsNullOrWhiteSpace(baseQuery))
            throw new InvalidOperationException("Rollstock event listener must supply combined head/line query in EventListenerConfig.Data");
        var query = baseQuery + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        return await _rollStockReceiptDao.GetAllRollStockReceiptsData(query);
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<RollStockReceiptDto>> data)
    {
        await MarkUploaded(data);
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<RollStockReceiptDto>> data)
    {
        await MarkUploaded(data);
        return true;
    }

    private async Task MarkUploaded(List<ExportData<RollStockReceiptDto>> data)
    {
        if (data == null || data.Count == 0) return;
        var ids = data.Select(d => d.Data?.RollRcptLink)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .ToList();
        if (ids.Count == 0) return;
        await _rollStockReceiptDao.MarkUploadedAsync(ids);
    }
}