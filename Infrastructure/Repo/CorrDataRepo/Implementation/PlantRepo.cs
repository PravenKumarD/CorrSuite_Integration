using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class PlantRepo : IPlantRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public PlantRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<PlantDto>> UpdatePlantAsync(List<PlantDto> PlantsDto)
    {
        var _PlantsDto = new List<PlantDto>();
        
        foreach (var _PlantDto in PlantsDto)
        {
            var _UpdatePlant = await _ctiDbContext.Plants.Where(x => (x.Plantlink == _PlantDto.PlantLink)).FirstOrDefaultAsync();
            if (_UpdatePlant is not null)
            {
                _UpdatePlant.DataInt2302 = 1;
            }
            _PlantsDto.Add(_mapper.Map<PlantDto>(_UpdatePlant));
        }
        await _ctiDbContext.SaveChangesAsync();
        return _PlantsDto;
    }
}