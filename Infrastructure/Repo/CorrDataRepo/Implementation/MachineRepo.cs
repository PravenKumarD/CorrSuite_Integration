using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class MachineRepo : IMachineRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public MachineRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<MachineDto>> UpdateMachineAsync(List<MachineDto> MachinesDto)
    {
        var _MachinesDto = new List<MachineDto>();

        foreach (var _MachineDto in MachinesDto)
        {
            var _UpdateMachine = await _ctiDbContext.Machines.Where(x => (x.Arealink == _MachineDto.AreaLink)).FirstOrDefaultAsync();
            if (_UpdateMachine is not null)
            {
                _UpdateMachine.DataInt2302 = 1;
            }
            _MachinesDto.Add(_mapper.Map<MachineDto>(_UpdateMachine));
        }
        await _ctiDbContext.SaveChangesAsync();
        return _MachinesDto;
    }
}