using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IScheduleHandler : IScopedService
{
    Task<BODResponse<List<NotifyScheduleDto>>> NotifySchedulePreferredAsync(List<NotifyScheduleDto> SchedulePreferredDto);    
}