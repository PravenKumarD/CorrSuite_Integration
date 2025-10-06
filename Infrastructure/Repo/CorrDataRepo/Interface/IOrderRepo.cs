using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IOrderRepo : IScopedService
{
    Task<List<NotifyScheduleDto>> NotifyScheduleAsync(List<NotifyScheduleDto> SchedulePreferredDto);
}