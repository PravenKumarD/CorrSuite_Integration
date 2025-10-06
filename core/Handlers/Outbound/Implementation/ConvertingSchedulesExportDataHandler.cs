using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.repo;

namespace corr.integration.core.handler;


public interface IConvertingScheduleExportDataHandler : IExportDataHandler<ConvertingScheduleDto> { }

public class ConvertingScheduleExportDataHandler : IConvertingScheduleExportDataHandler
{
    private readonly IConvertingScheduleDao _convertingScheduleDao;
    private readonly IPSTransactionRepo _psTransactionRepo;

    public ConvertingScheduleExportDataHandler(IConvertingScheduleDao convertingScheduleDao, IPSTransactionRepo psTransactionRepo)
    {
        _convertingScheduleDao = convertingScheduleDao;
        _psTransactionRepo = psTransactionRepo;
    }

    public async Task<List<ExportData<ConvertingScheduleDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "convertingschedule");
        var convertingscheduleQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _convertingScheduleDao.GetAllConvertingSchedule(transQuery, convertingscheduleQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }
        
        return result;
    }

    public async Task<List<ExportData<ConvertingScheduleDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "convertingschedule");
        var convertingscheduleQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _convertingScheduleDao.GetAllConvertingSchedule(transQuery, convertingscheduleQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ConvertingScheduleDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ConvertingScheduleDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }
}