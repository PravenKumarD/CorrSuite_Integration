using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IFinishedGoodsChangeDao : IScopedService 
{
    Task<List<ExportData<FinishedGoodsChangeDto>>> GetAllFinishedGoodsChanges(string transQuery, string fgQuery);
}