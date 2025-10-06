using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.context;
using corr.integration.infra.model;

namespace corr.integration.core.handler;


public interface IFinishedGoodsExportDataHandler : IExportDataHandler<UnitDto> { }

public class FinishedGoodsExportDataHandler : IFinishedGoodsExportDataHandler
{
    private readonly IFinishedGoodsDao _FinishedGoodsDao;
    private readonly IFinishedGoodsRepo _FinishedGoodsRepo;
    IntgDbContext _context;

    public FinishedGoodsExportDataHandler(IFinishedGoodsDao FinishedGoodsDao, IFinishedGoodsRepo FinishedGoodsRepo, IntgDbContext context)
    {
        _context = context;
        _FinishedGoodsDao = FinishedGoodsDao;
        _FinishedGoodsRepo = FinishedGoodsRepo;
    }

    public async Task<List<ExportData<UnitDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<UnitDto>> FinishedGoodss = await _FinishedGoodsDao.GetAllFinishedGoodss(_query);
        return FinishedGoodss;
    }

    public async Task<List<ExportData<UnitDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data;

        ///DbAppConfig settingRec = _context.AppConfig.Where(a => a.Key == "CorrSuiteIntg;ExportFinishedGoods").FirstOrDefault();
        // if (settingRec != null)
        // {
        //     _query = _query.Replace("{CorrSuiteIntg;ExportFinishedGoods}", settingRec.Value.ToString());
        // }        
        // else
        // {
        //     _query = _query.Replace("{CorrSuiteIntg;ExportFinishedGoods}", 0.ToString());
        // }

        _query = _query.Replace("{CorrSuiteIntg;ExportFinishedGoods}", eventListenerStatus.lastreadindex.ToString());
        
        
        _query = _query + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<UnitDto>> FinishedGoodss = await _FinishedGoodsDao.GetAllFinishedGoodssData(_query);

        return FinishedGoodss;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<UnitDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<UnitDto>> data)
    {
        var validItems = data.Where(x => x?.Data?.TransactionLink != null);
        if (validItems.Any())
        {
            eventListenerStatus.lastreadindex = validItems.Max(x => x.Data.TransactionLink);
        }

        return true;
    }
}