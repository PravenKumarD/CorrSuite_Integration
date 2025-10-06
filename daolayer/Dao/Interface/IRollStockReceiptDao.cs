using corr.integration.common;
using corr.integration.domain;
using System.Collections.Generic;
using System.Threading.Tasks;
using eps.radius.common.Interface;


namespace corr.integration.daolayer;

public interface IRollStockReceiptDao : IScopedService
{
    Task<List<ExportData<RollStockReceiptDto>>> GetAllRollStockReceipts(string headQuery);
    Task<List<ExportData<RollStockReceiptDto>>> GetAllRollStockReceiptsData(string headQuery);
    Task MarkUploadedAsync(IEnumerable<int> rollRcptLinks);
}