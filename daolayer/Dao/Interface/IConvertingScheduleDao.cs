using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IConvertingScheduleDao : IScopedService 
{
    Task<List<ExportData<ConvertingScheduleDto>>> GetAllConvertingSchedule(string transQuery, string convertSchedQuery);
}