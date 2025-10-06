using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.repo;
using System.Linq;

namespace corr.integration.core.handler;


public interface IFinishedGoodsChangeExportDataHandler : IExportDataHandler<FinishedGoodsChangeDto> { }

public class FinishedGoodsChangeExportDataHandler : IFinishedGoodsChangeExportDataHandler
{
    private readonly IFinishedGoodsChangeDao _finishedGoodsChangeDao;
    private readonly IPSTransactionRepo _psTransactionRepo;

    public FinishedGoodsChangeExportDataHandler(IFinishedGoodsChangeDao finishedGoodsChangeDao, IPSTransactionRepo psTransactionRepo)
    {
        _finishedGoodsChangeDao = finishedGoodsChangeDao;
        _psTransactionRepo = psTransactionRepo;
    }

    public async Task<List<ExportData<FinishedGoodsChangeDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "fg");
        var fgQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _finishedGoodsChangeDao.GetAllFinishedGoodsChanges(transQuery, fgQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<List<ExportData<FinishedGoodsChangeDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "fg");
        var fgQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _finishedGoodsChangeDao.GetAllFinishedGoodsChanges(transQuery, fgQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }
        return result;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<FinishedGoodsChangeDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<FinishedGoodsChangeDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }

    
}
