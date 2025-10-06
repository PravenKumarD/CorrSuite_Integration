using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IRollStockDao : IScopedService
{
    Task<List<ExportData<ASNRootDto>>> GetAllRollStocks(string query);
    Task<List<ExportData<ASNRootDto>>> GetAllRollStocksData(string query);
    
}