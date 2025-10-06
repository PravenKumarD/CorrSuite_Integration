using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;

public interface IOperationCodeExportDataHandler : IExportDataHandler<OpCodeDto> { }

public class OperationCodeExportDataHandler : IOperationCodeExportDataHandler
{
    private readonly IOperationCodeDao _operationCodeDao;
    private readonly IOperationCodeRepo _operationCodeRepo;

    public OperationCodeExportDataHandler(IOperationCodeDao operationCodeDao, IOperationCodeRepo operationCodeRepo)
    {
        _operationCodeDao = operationCodeDao;
        _operationCodeRepo = operationCodeRepo;
    }

    public async Task<List<ExportData<OpCodeDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<OpCodeDto>> operationcodes = await _operationCodeDao.GetAllOperationCodes(_query);
        return operationcodes;
    }

    public async Task<List<ExportData<OpCodeDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<OpCodeDto>> operationcodes = await _operationCodeDao.GetAllOperationCodes(_query);
        return operationcodes;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<OpCodeDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<OpCodeDto>> data)
    {
        var OpCodeDto = data.Select(x => { return x.Data; }).ToList();
        List<OpCodeDto> _OpCodeDto = await _operationCodeRepo.UpdateOperationCodeAsync(OpCodeDto);
        return true;
    }
}