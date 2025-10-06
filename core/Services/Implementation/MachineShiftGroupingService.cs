using AutoMapper;
using corr.integration.common;
using corr.integration.domain;

namespace corr.integration.core.handler;

public class MachineShiftGroupingService : IMachineShiftGroupingService
{
    private readonly IMapper _mapper;

    public MachineShiftGroupingService(IMapper mapper)
    {
        _mapper = mapper;
    }
    public List<ExportData<MachineShiftDto>>GroupAndMap(List<AreaShiftDto> rawData)
    {
        var groupedData = rawData.GroupBy(x => new { x.MachineID, x.PlantId })
            .Select(g => new MachineShiftDto
            {
                MachineID = g.Key.MachineID,
                PlantId = g.Key.PlantId,
                ShiftDesc = g.FirstOrDefault()?.ShiftDesc,
                ShiftDetail =  _mapper.Map<List<MachineShiftDataDto>>(g.ToList()).ToList()
            }).ToList();

        return groupedData.Select(x =>
        {
            return new ExportData<MachineShiftDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }
   
}