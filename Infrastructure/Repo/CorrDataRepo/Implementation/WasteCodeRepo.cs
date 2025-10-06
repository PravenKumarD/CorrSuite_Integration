using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class WasteCodeRepo : IWasteCodeRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public WasteCodeRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<WastReasDto>> UpdateWasteCodeAsync(List<WastReasDto> WastReasDto)
    {
        var _WasteReasonDto = new List<WastReasDto>();

        foreach (var _WastReasDto in WastReasDto)
        {
            var _UpdateWastReas = await _ctiDbContext.WastReas.Where(x => (x.WasteReasonLink == _WastReasDto.WasteReasonLink)).FirstOrDefaultAsync();
            if (_UpdateWastReas is not null)
            {
                _UpdateWastReas.DataInt2301 = 1;
            }
            _WasteReasonDto.Add(_mapper.Map<WastReasDto>(_UpdateWastReas));
        }
        await _ctiDbContext.SaveChangesAsync();
        return _WasteReasonDto;
    }
}