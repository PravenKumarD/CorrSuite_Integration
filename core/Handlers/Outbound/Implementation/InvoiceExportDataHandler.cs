using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;


public interface IInvoiceExportDataHandler : IExportDataHandler<InvoiceDto> { }

public class InvoiceExportDataHandler : IInvoiceExportDataHandler
{
    private readonly IInvoiceDao _InvoiceDao;
    private readonly IInvoiceRepo _InvoiceRepo;

    public InvoiceExportDataHandler(IInvoiceDao InvoiceDao, IInvoiceRepo InvoiceRepo)
    {
        _InvoiceDao = InvoiceDao;
        _InvoiceRepo = InvoiceRepo;
    }

    public async Task<List<ExportData<InvoiceDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<InvoiceDto>> Invoices = await _InvoiceDao.GetAllInvoices(_query);
        return Invoices;
    }

    public async Task<List<ExportData<InvoiceDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<InvoiceDto>> Invoices = await _InvoiceDao.GetAllInvoicesData(_query);
        
        return Invoices;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<InvoiceDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<InvoiceDto>> data)
    {
        var InvoicesDto = data.Select(x => { return x.Data; }).ToList();
        List<InvoiceDto> _InvoicesDto = await _InvoiceRepo.UpdateInvoiceAsync(InvoicesDto);
        return true;
    }
}