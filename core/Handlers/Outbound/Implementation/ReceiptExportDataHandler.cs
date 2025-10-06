using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.core.handler;

public interface IReceiptExportDataHandler : IExportDataHandler<ReceiptDto> { }

public class ReceiptExportDataHandler : IReceiptExportDataHandler
{
    private readonly IReceiptDao _receiptDao;

    public ReceiptExportDataHandler(IReceiptDao receiptDao)
    {
        _receiptDao = receiptDao;
    }

    public async Task<List<ExportData<ReceiptDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<ReceiptDto>> receipts = await _receiptDao.GetAllReceipts(_query);
        return receipts;
    }

    public async Task<List<ExportData<ReceiptDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
            string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<ReceiptDto>> receipts = await _receiptDao.GetAllReceiptsData(_query);
        
        return receipts;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ReceiptDto>> data)
    {
        try
        {
            // Collect all operation links from all receipt lines in the batch
            var operationLinks = data
                .SelectMany(d => d.Data.ReceiptLines)
                .Where(line => line.OperationLink.HasValue)
                .Select(line => line.OperationLink.Value)
                .Distinct()
                .ToList();

            if (operationLinks.Any())
            {

                await _receiptDao.UpdateOperationsUploadedStatusBatch(operationLinks, true);
            }

            return true;
        }
        catch (Exception ex)
        {
            // Log error if needed
            Console.WriteLine($"Error in ProcessBulkPostExport: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ReceiptDto>> data)
    {
        try
        {
            foreach (var exportData in data)
            {
                foreach (var line in exportData.Data.ReceiptLines)
                {
                    if (line.OperationLink.HasValue)
                    {
                        await _receiptDao.UpdateOperationsUploadedStatusBatch(new List<int> { line.OperationLink.Value }, true);
                    }
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in ProcessPostExport: {ex.Message}");
            return false;
        }
    }
}
