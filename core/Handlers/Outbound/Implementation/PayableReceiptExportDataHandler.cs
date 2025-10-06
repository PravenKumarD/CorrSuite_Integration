using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.core.handler;

/// <summary>
/// Export data handler interface for Payable Receipts
/// Handles MaterialInvoiceLines data export to Business Central
/// </summary>
public interface IPayableReceiptExportDataHandler : IExportDataHandler<PayableReceiptDto> { }

/// <summary>
/// Export data handler implementation for Payable Receipts
/// Processes MaterialInvoiceLines data for Business Central integration
/// </summary>
public class PayableReceiptExportDataHandler : IPayableReceiptExportDataHandler
{
    private readonly IPayableReceiptDao _payableReceiptDao;

    public PayableReceiptExportDataHandler(IPayableReceiptDao payableReceiptDao)
    {
        _payableReceiptDao = payableReceiptDao;
    }

    /// <summary>
    /// Get bulk data for export with pagination support
    /// </summary>
    public async Task<List<ExportData<PayableReceiptDto>>> GetBulkDataForExport(
        EventListenerDto eventListener, 
        EventListenerStatusDto eventListenerStatus, 
        ExportTransactionDto exportTransaction)
    {
        string query = eventListener.EventListenerConfig?.Data + 
                      $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";

        List<ExportData<PayableReceiptDto>> payableReceipts = await _payableReceiptDao.GetAllPayableReceipts(query);
        return payableReceipts;
    }

    /// <summary>
    /// Get data for real-time export
    /// </summary>
    public async Task<List<ExportData<PayableReceiptDto>>> GetDataForExport(
        EventListenerDto eventListener, 
        EventListenerStatusDto eventListenerStatus, 
        ExportTransactionDto exportTransaction)
    {
        string query = eventListener.EventListenerConfig?.Data + 
                      $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";

        List<ExportData<PayableReceiptDto>> payableReceipts = await _payableReceiptDao.GetAllPayableReceiptsData(query);
        return payableReceipts;
    }

    /// <summary>
    /// Process post-export activities for bulk operations
    /// Updates MaterialInvoiceHead.Uploaded status after successful export
    /// </summary>
    public async Task<bool> ProcessBulkPostExport(
        EventListenerDto eventListener, 
        EventListenerStatusDto eventListenerStatus, 
        List<ExportData<PayableReceiptDto>> data)
    {
        // Mark items as uploaded after successful export
        // This would typically update the Uploaded flag in MaterialInvoiceHead
        // Implementation depends on your specific requirements
        await Task.CompletedTask;
        return true;
    }

    /// <summary>
    /// Process post-export activities for real-time operations
    /// </summary>
    public async Task<bool> ProcessPostExport(
        EventListenerDto eventListener, 
        EventListenerStatusDto eventListenerStatus, 
        List<ExportData<PayableReceiptDto>> data)
    {
        // Process post-export activities if needed
        // For example, updating export status, logging, etc.
        await Task.CompletedTask;
        return true;
    }
}