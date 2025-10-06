using corr.integration.common.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IRollStockRepo : IScopedService
{
    Task<ResponsePayload> RollStockReceipt(ASNRootDto RollStocksDto);
    
}