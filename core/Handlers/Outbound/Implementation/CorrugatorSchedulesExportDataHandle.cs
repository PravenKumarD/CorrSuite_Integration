using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.repo;
using System.Linq;

namespace corr.integration.core.handler;


public interface ICorrugatorSchedulesExportDataHandler : IExportDataHandler<CorrugatorSchedulesDto> { }

public class CorrugatorSchedulesExportDataHandler : ICorrugatorSchedulesExportDataHandler
{
    private readonly ICorrugatorSchedulesDao _corrugatorSchedulesDao;
    private readonly IPSTransactionRepo _psTransactionRepo;

    public CorrugatorSchedulesExportDataHandler(ICorrugatorSchedulesDao corrugatorSchedulesDao, IPSTransactionRepo psTransactionRepo)
    {
        _corrugatorSchedulesDao = corrugatorSchedulesDao;
        _psTransactionRepo = psTransactionRepo;
    }

    public async Task<List<ExportData<CorrugatorSchedulesDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "corrugatorschedule");
        var corrugatorscheduleQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _corrugatorSchedulesDao.GetAllCorrugatorSchedules(transQuery, corrugatorscheduleQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<List<ExportData<CorrugatorSchedulesDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "corrugatorschedule");
        var corrugatorscheduleQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _corrugatorSchedulesDao.GetAllCorrugatorSchedules(transQuery, corrugatorscheduleQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<CorrugatorSchedulesDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<CorrugatorSchedulesDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }
}