using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class OpCodeRepo : IOpCodeRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public OpCodeRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<StopReasDto>> UpdateOpCodesAsync(List<StopReasDto> StopReasDto)
    {
        var _StopReasonsDto = new List<StopReasDto>();

        foreach (var _StopReasDto in StopReasDto)
        {
            var _UpdateStopReas = await _ctiDbContext.StopReas.Where(x => (x.StopReasonLink == _StopReasDto.StopReasonLink)).FirstOrDefaultAsync();
            if (_UpdateStopReas is not null)
            {
                _UpdateStopReas.DataInt2301 = 1;
            }
            _StopReasonsDto.Add(_mapper.Map<StopReasDto>(_UpdateStopReas));
        }
        await _ctiDbContext.SaveChangesAsync();
        return _StopReasonsDto;
    }
}