using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IFinishedGoodsDao : IScopedService
{
    Task<List<ExportData<UnitDto>>> GetAllFinishedGoodss(string query);
    Task<List<ExportData<UnitDto>>> GetAllFinishedGoodssData(string query);
}