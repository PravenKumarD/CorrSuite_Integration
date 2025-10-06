using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.core.handler;

public interface IDownTimeExportDataHandler : IExportDataHandler<MachDownDto> { }

public class DownTimeExportDataHandler : IDownTimeExportDataHandler
{
    private readonly IMachDownDao _machDownDao;
    

    public DownTimeExportDataHandler(IMachDownDao machDownDao)
    {
        _machDownDao = machDownDao;
        
    }

    public async Task<List<ExportData<MachDownDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<MachDownDto>> machDownData = await _machDownDao.GetAllMachDownData(_query);
        return machDownData;
    }

    public async Task<List<ExportData<MachDownDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<MachDownDto>> machDownData = await _machDownDao.GetAllMachDownData(_query);
        return machDownData;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<MachDownDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<MachDownDto>> data)
    {
        return true;
    }
}