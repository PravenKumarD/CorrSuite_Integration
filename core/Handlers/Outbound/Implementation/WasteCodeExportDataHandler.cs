using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;


public interface IWasteCodeExportDataHandler : IExportDataHandler<WastReasDto> { }

public class WasteCodeExportDataHandler : IWasteCodeExportDataHandler
{
    private readonly IWasteCodeDao _wasteCodeDao;
    private readonly IWasteCodeRepo _wasteCodeRepo;

    public WasteCodeExportDataHandler(IWasteCodeDao wasteCodeDao, IWasteCodeRepo wasteCodeRepo)
    {
        _wasteCodeDao = wasteCodeDao;
        _wasteCodeRepo = wasteCodeRepo;
    }

    public async Task<List<ExportData<WastReasDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<WastReasDto>> wasteCodes = await _wasteCodeDao.GetAllWasteCodes(_query);
        return wasteCodes;
    }

    public async Task<List<ExportData<WastReasDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<WastReasDto>> wasteCodes = await _wasteCodeDao.GetAllWasteCodes(_query);
        return wasteCodes;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<WastReasDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<WastReasDto>> data)
    {
        var WasteReasDto = data.Select(x => { return x.Data; }).ToList();
        List<WastReasDto> _WasteReasDto = await _wasteCodeRepo.UpdateWasteCodeAsync(WasteReasDto);
        return true;
    }
}