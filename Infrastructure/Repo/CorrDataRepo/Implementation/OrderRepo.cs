using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class OrderRepo : IOrderRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public OrderRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<NotifyScheduleDto>> NotifyScheduleAsync(List<NotifyScheduleDto> _NotifySchedulesDto)
    {
        var _NotifySchedulesPreferred = new List<NotifyScheduleDto>();
        
        foreach (var _NotifySchedule in _NotifySchedulesDto)
        {
            var _NotifySchedulePreferred = await _ctiDbContext.Orders.Where(x => (x.OrderLink == _NotifySchedule.OrderLink)).FirstOrDefaultAsync();
            if (_NotifySchedulePreferred is not null)
            {
                _NotifySchedulePreferred.PreferredCorrugationFlag = 1;
            }
            _NotifySchedulesPreferred.Add(_mapper.Map<NotifyScheduleDto>(_NotifySchedulePreferred));
        }
        await _ctiDbContext.SaveChangesAsync();
        return _NotifySchedulesPreferred;
    }
}