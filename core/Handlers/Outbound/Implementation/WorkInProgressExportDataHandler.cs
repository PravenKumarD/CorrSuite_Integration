using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.repo;
using System.Linq;

namespace corr.integration.core.handler;


public interface IWorkInProgressExportDataHandler : IExportDataHandler<WorkInProgressDto> { }

public class WorkInProgressExportDataHandler : IWorkInProgressExportDataHandler
{

    private readonly IWorkInProgressDao _workInProgressDao;
    private readonly IPSTransactionRepo _psTransactionRepo;

    public WorkInProgressExportDataHandler(IWorkInProgressDao workInProgressDao, IPSTransactionRepo psTransactionRepo)
    {
        _workInProgressDao = workInProgressDao;
        _psTransactionRepo = psTransactionRepo;
    }

    public async Task<List<ExportData<WorkInProgressDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "wip");
        var wipQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _workInProgressDao.GetWorkInProgressDao(transQuery, wipQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<List<ExportData<WorkInProgressDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "wip");
        var wipQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _workInProgressDao.GetWorkInProgressDao(transQuery, wipQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<WorkInProgressDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<WorkInProgressDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }
}