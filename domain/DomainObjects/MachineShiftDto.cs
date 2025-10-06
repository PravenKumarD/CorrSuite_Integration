using corr.integration.common;

namespace corr.integration.domain;

public class MachineShiftDto: IPlantEntity 
{
    public string? MachineID { get; set; }

    public List<MachineShiftDataDto>? ShiftDetail { get;set;} = new List<MachineShiftDataDto>();

    public string? ShiftDesc { get; set; }
}