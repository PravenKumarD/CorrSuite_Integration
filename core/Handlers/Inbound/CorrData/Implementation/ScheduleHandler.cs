using corr.integration.common;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public class ScheduleHandler : IScheduleHandler
{
    private readonly IOrderRepo _OrderRepo;                     
    private readonly ILogger<ScheduleHandler> _logger;

    public ScheduleHandler(IOrderRepo OrderRepo, ILogger<ScheduleHandler> logger)
    {
        _OrderRepo = OrderRepo;
        _logger = logger;
    }

    public async Task<BODResponse<List<NotifyScheduleDto>>> NotifySchedulePreferredAsync(List<NotifyScheduleDto> NotifySchedulesDto)
    {
        List<NotifyScheduleDto> _NotifySchedulesDto = await _OrderRepo.NotifyScheduleAsync(NotifySchedulesDto);        
        return new BODResponse<List<NotifyScheduleDto>>(_NotifySchedulesDto);
    }
}