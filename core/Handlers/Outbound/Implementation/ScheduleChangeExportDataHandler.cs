using corr.integration.common;
using corr.integration.domain;
using corr.integration.infrastructure.corrdbrepo;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;


public interface IScheduleChangeExportDataHandler: IExportDataHandler<ScheduleDto> {}

public class ScheduleChangeExportDataHandler : IScheduleChangeExportDataHandler
{
    private readonly IScheduleDao _scheduleDao;
    private readonly ILogger<ScheduleExportDataHandler> _logger;
    public ScheduleChangeExportDataHandler(IScheduleDao scheduleDao, ILogger<ScheduleExportDataHandler> logger) {
        _scheduleDao = scheduleDao;
        _logger = logger;
    }

    public async Task<List<ExportData<ScheduleDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        return new List<ExportData<ScheduleDto>>();
    }

    public async Task<List<ExportData<ScheduleDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction) {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        string txnQuery = _query.Replace("parameterPlaceholders", $"{eventListenerStatus.lastreadindex.ToString()}");  
        List<ExportData<ScheduleDto>> schedules = await _scheduleDao.GetSchedulesAsync(txnQuery);
        exportTransaction.TransactionCount = schedules.Count();
        EventListenerQueryDto _EventListenerOrderQueryDto = eventListener.EventListenerQueries?.FirstOrDefault(query => query.Name == "schedulechange");
        string cScheduleQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;
        if (string.IsNullOrEmpty(cScheduleQuery))
        {
           _logger.LogWarning("Schedule Change query is not defined in the event listener configuration.");
        }

        List<ExportData<ScheduleDto>> Firstschedule = await _scheduleDao.GetSchedulesAsync(cScheduleQuery);

        if (schedules.Count > 0)
        {
            schedules[0].Data.Schedules = Firstschedule;
            for (int i = 1; i < schedules.Count; i++)
            {
                schedules[i].Data.Schedules = null;
            }
        }
        var _readtransactions = schedules.Select(o => new { o.Data.TransactionLink}).Distinct().ToList();        
        eventListenerStatus.lastreadindex = _readtransactions?.Select(x => x.TransactionLink)
                                                              .DefaultIfEmpty(eventListenerStatus.lastreadindex)
                                                              .Max() ?? eventListenerStatus.lastreadindex;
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