using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;


public interface ISupplierExportDataHandler : IExportDataHandler<SupplierExportDto> { }

public class SupplierExportDataHandler : ISupplierExportDataHandler
{
    private readonly ISupplierDao _SupplierDao;
    private readonly ISupplierRepo _SupplierRepo;

    public SupplierExportDataHandler(ISupplierDao SupplierDao, ISupplierRepo SupplierRepo)
    {
        _SupplierDao = SupplierDao;
        _SupplierRepo = SupplierRepo;
    }

    public async Task<List<ExportData<SupplierExportDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<SupplierExportDto>> Suppliers = await _SupplierDao.GetAllSuppliers(_query);
        return Suppliers;
    }

    public async Task<List<ExportData<SupplierExportDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<SupplierExportDto>> Suppliers = await _SupplierDao.GetAllSuppliersData(_query);
        
        return Suppliers;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<SupplierDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<SupplierExportDto>> data)
    {
        var SuppliersDto = data.Select(x => { return x.Data; }).ToList();
        List<SupplierExportDto> SupplierExportDto = await _SupplierRepo.UpdateSupplierAsync(SuppliersDto);
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<SupplierExportDto>> data)
    {
        var SuppliersDto = data.Select(x => { return x.Data; }).ToList();
        List<SupplierExportDto> SupplierExportDto = await _SupplierRepo.UpdateSupplierAsync(SuppliersDto);
        return true;
    }
    
}