using corr.integration.common;
using corr.integration.domain;
using corr.integration.infrastructure.corrdbrepo;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;


public interface IScheduleExportDataHandler: IExportDataHandler<ScheduleDto> {}

public class ScheduleExportDataHandler : IScheduleExportDataHandler
{
    private readonly IScheduleDao _scheduleDao;
    private readonly ILogger<ScheduleExportDataHandler> _logger;
    public ScheduleExportDataHandler(IScheduleDao scheduleDao, ILogger<ScheduleExportDataHandler> logger) {
        _scheduleDao = scheduleDao;
        _logger = logger;
    }

    public async Task<List<ExportData<ScheduleDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<ScheduleDto>> schedules = await _scheduleDao.GetSchedulesAsync(_query);
        return schedules;
    }

    public async Task<List<ExportData<ScheduleDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction) {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<ScheduleDto>> schedules = await _scheduleDao.GetSchedulesAsync(_query);
        return schedules;       
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ScheduleDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ScheduleDto>> data)
    {
        return true;
    }
}