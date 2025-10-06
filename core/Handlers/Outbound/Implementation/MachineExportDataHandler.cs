using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;


public interface IMachineExportDataHandler : IExportDataHandler<MachineDto> { }

public class MachineExportDataHandler : IMachineExportDataHandler
{
    private readonly IMachineDao _machineDao;
    private readonly IMachineRepo _machineRepo;

    public MachineExportDataHandler(IMachineDao machineDao, IMachineRepo machineRepo)
    {
        _machineDao = machineDao;
        _machineRepo = machineRepo;
    }

    public async Task<List<ExportData<MachineDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<MachineDto>> machines = await _machineDao.GetAllMachines(_query);
        return machines;
    }

    public async Task<List<ExportData<MachineDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<MachineDto>> machines = await _machineDao.GetAllMachines(_query);
        return machines;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<MachineDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<MachineDto>> data)
    {
        var MachinesDto = data.Select(x => { return x.Data; }).ToList();
        List<MachineDto> _MachinesDto = await _machineRepo.UpdateMachineAsync(MachinesDto);
        return true;
    }
}