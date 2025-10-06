using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;

namespace corr.integration.core.handler;

public interface IMachineShiftExportDataHandler : IExportDataHandler<MachineShiftDto> { }

public class MachineShiftExportDataHandler : IMachineShiftExportDataHandler
{
    private readonly IMachineShiftDao _machineShiftDao;
    private readonly IMachineShiftGroupingService _machineShiftGroupingService;

    public MachineShiftExportDataHandler(IMachineShiftDao machineShiftDao, IMachineShiftGroupingService machineShiftGroupingService)
    {
        _machineShiftDao = machineShiftDao;
        _machineShiftGroupingService = machineShiftGroupingService;
    }

    public async Task<List<ExportData<MachineShiftDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        var rawData = await _machineShiftDao.GetRawMachineShftData(_query);
        List<ExportData<MachineShiftDto>> machineShifts = _machineShiftGroupingService.GroupAndMap(rawData);
        exportTransaction.TransactionCount = rawData.Count;
        return machineShifts; 
        
    }

    public async Task<List<ExportData<MachineShiftDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        var rawData = await _machineShiftDao.GetRawMachineShftData(_query);
        List<ExportData<MachineShiftDto>> machineShifts = _machineShiftGroupingService.GroupAndMap(rawData);
        return machineShifts;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<MachineShiftDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<MachineShiftDto>> data)
    {
        return true;
    }
}