using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

/// <summary>
/// Data Access Object interface for Payable Receipt operations
/// Handles MaterialInvoiceLines data for Business Central integration
/// </summary>
public interface IPayableReceiptDao:IScopedService
{
    /// <summary>
    /// Get all payable receipts for bulk export with pagination
    /// </summary>
    /// <param name="query">SQL query with pagination parameters</param>
    /// <returns>List of payable receipts wrapped in ExportData</returns>
    Task<List<ExportData<PayableReceiptDto>>> GetAllPayableReceipts(string query);

    /// <summary>
    /// Get payable receipts data for real-time export
    /// </summary>
    /// <param name="query">SQL query with limit parameters</param>
    /// <returns>List of payable receipts wrapped in ExportData</returns>
    Task<List<ExportData<PayableReceiptDto>>> GetAllPayableReceiptsData(string query);

    /// <summary>
    /// Get a specific payable receipt by MaterialInvoiceHeadLink
    /// </summary>
    /// <param name="materialInvoiceHeadLink">The MaterialInvoiceHeadLink identifier</param>
    /// <returns>PayableReceiptDto or null if not found</returns>
}