using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IReceiptDao : IScopedService
{
    Task<List<ExportData<ReceiptDto>>> GetAllReceipts(string query);
    Task<List<ExportData<ReceiptDto>>> GetAllReceiptsData(string query);

    Task UpdateOperationsUploadedStatusBatch(List<int> operationLinks, bool status);
    
}