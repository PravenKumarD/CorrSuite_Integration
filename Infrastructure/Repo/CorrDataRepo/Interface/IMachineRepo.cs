using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IMachineRepo : IScopedService
{
    Task<List<MachineDto>> UpdateMachineAsync(List<MachineDto> MachinesDto);
}