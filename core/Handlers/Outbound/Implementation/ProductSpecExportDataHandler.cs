using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;


public interface IProductSpecExportDataHandler : IExportDataHandler<ProductSpecDto> { }

public class ProductSpecExportDataHandler : IProductSpecExportDataHandler
{
    private readonly IProductSpecDao _ProductSpecDao;
    private readonly IProductSpecRepo _ProductSpecRepo;

    public ProductSpecExportDataHandler(IProductSpecDao ProductSpecDao, IProductSpecRepo ProductSpecRepo)
    {
        _ProductSpecDao = ProductSpecDao;
        _ProductSpecRepo = ProductSpecRepo;
    }

    public async Task<List<ExportData<ProductSpecDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<ProductSpecDto>> ProductSpecs = await _ProductSpecDao.GetAllProductSpecs(_query);
        return ProductSpecs;
    }

    public async Task<List<ExportData<ProductSpecDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<ProductSpecDto>> ProductSpecs = await _ProductSpecDao.GetAllProductSpecsData(_query);
        
        return ProductSpecs;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ProductSpecDto>> data)
    {
        var ProductSpecsDto = data.Select(x => { return x.Data; }).ToList();
        List<ProductSpecDto> _ProductSpecsDto = await _ProductSpecRepo.UpdateProductSpecAsync(ProductSpecsDto);
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ProductSpecDto>> data)
    {
        var ProductSpecsDto = data.Select(x => { return x.Data; }).ToList();
        List<ProductSpecDto> _ProductSpecsDto = await _ProductSpecRepo.UpdateProductSpecAsync(ProductSpecsDto);
        return true;
    }
}