using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class OperationCodeRepo : IOperationCodeRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public OperationCodeRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<OpCodeDto>> UpdateOperationCodeAsync(List<OpCodeDto> OpCodeDto)
    {
        var _OpCodesDto = new List<OpCodeDto>();

        foreach (var _OpCodeDto in OpCodeDto)
        {
            var _UpdateOpCode = await _ctiDbContext.OpCode.Where(x => x.OpcodeLink == _OpCodeDto.OpcodeLink).FirstOrDefaultAsync();
            if (_UpdateOpCode is not null)
            {
                _UpdateOpCode.DataInt2301 = 1;
            }
            _OpCodesDto.Add(_mapper.Map<OpCodeDto>(_UpdateOpCode));
        }
        await _ctiDbContext.SaveChangesAsync();
        return _OpCodesDto;
    }
}