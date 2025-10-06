using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.context;
using corr.integration.infra.model;

namespace corr.integration.core.handler;


public interface ISalesOrderExportDataHandler : IExportDataHandler<SalesOrderDto> { }

public class SalesOrderExportDataHandler : ISalesOrderExportDataHandler
{
    private readonly ISalesOrderDao _SalesOrderDao;
    private readonly ISalesOrderRepo _SalesOrderRepo;
    IntgDbContext _context;

    public SalesOrderExportDataHandler(ISalesOrderDao SalesOrderDao, ISalesOrderRepo SalesOrderRepo, IntgDbContext context)
    {
        _context = context;
        _SalesOrderDao = SalesOrderDao;
        _SalesOrderRepo = SalesOrderRepo;
    }

    public async Task<List<ExportData<SalesOrderDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<SalesOrderDto>> SalesOrders = await _SalesOrderDao.GetAllSalesOrders(_query);
        return SalesOrders;
    }

    public async Task<List<ExportData<SalesOrderDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data;                
        
        _query = _query + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<SalesOrderDto>> SalesOrders = await _SalesOrderDao.GetAllSalesOrdersData(_query);

        return SalesOrders;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<SalesOrderDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<SalesOrderDto>> data)
    {
        List<SalesOrderDto> _SalesOrderDto = await _SalesOrderRepo.UpdateSalesOrderAsync(data.Select(x => { return x.Data; }).ToList());
        return true;
    }
}