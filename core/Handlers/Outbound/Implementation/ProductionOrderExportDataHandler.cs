using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;


public interface IProductionOrderExportDataHandler : IExportDataHandler<ProductionOrderExportDto> { }

public class ProductionOrderExportDataHandler : IProductionOrderExportDataHandler
{
    private readonly IProductionOrderDao _ProductionOrderDao;
    private readonly IProductionOrderRepo _ProductionOrderRepo;

    public ProductionOrderExportDataHandler(IProductionOrderDao ProductionOrderDao, IProductionOrderRepo ProductionOrderRepo)
    {
        _ProductionOrderDao = ProductionOrderDao;
        _ProductionOrderRepo = ProductionOrderRepo;
    }

    public async Task<List<ExportData<ProductionOrderExportDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<ProductionOrderExportDto>> ProductionOrders = await _ProductionOrderDao.GetAllProductionOrders(_query);

        return ProductionOrders;
    }

    public async Task<List<ExportData<ProductionOrderExportDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data;

        _query = _query.Replace("{CorrSuiteIntg;ExportProductionOrder}", eventListenerStatus.lastreadindex.ToString());
        
        
        _query = _query + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";

        List<ExportData<ProductionOrderExportDto>> ProductionOrders = await _ProductionOrderDao.GetAllProductionOrdersData(_query);
        
        return ProductionOrders;
    }
    

    public Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ProductionOrderExportDto>> data)
    {
        return Task.FromResult(true); // This method is not implemented in this handler, so we return true.
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ProductionOrderExportDto>> data)
    {
        var ProductionOrdersDto = data.Select(x => { return x.Data; }).ToList();
        eventListenerStatus.lastreadindex =  data.Max(x => x.Data.TransactionLink);
        
        return true;
    }
    
}