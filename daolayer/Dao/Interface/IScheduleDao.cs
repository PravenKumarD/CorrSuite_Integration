using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.corrdbrepo;

public interface IScheduleDao: IScopedService {
    Task<List<ExportData<ScheduleDto>>> GetSchedulesAsync(string query);
}