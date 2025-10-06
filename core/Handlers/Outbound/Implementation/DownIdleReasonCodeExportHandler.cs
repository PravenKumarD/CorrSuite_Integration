using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;

public interface IDownIdleReasonCodeExportHandler : IExportDataHandler<StopReasDto> { }

public class DownIdleReasonCodeExportHandler : IDownIdleReasonCodeExportHandler
{
    private readonly IOpCodeDao _opCodeDao;
    private readonly IOpCodeRepo _opCodeRepo;

    public DownIdleReasonCodeExportHandler(IOpCodeDao opCodeDao, IOpCodeRepo opCodeRepo)
    {
        _opCodeDao = opCodeDao;
        _opCodeRepo = opCodeRepo;
    }

    public async Task<List<ExportData<StopReasDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<StopReasDto>> opcodes = await _opCodeDao.GetAllOpCodes(_query);
        return opcodes;
    }

    public async Task<List<ExportData<StopReasDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<StopReasDto>> opcodes = await _opCodeDao.GetAllOpCodes(_query);
        return opcodes;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<StopReasDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<StopReasDto>> data)
    {
        var StopReasDto = data.Select(x => { return x.Data; }).ToList();
        List<StopReasDto> _StopReasDto = await _opCodeRepo.UpdateOpCodesAsync(StopReasDto);
        return true;
    }
}