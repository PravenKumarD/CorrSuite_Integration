using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IMachineShiftDao : IScopedService
{
    Task<List<AreaShiftDto>> GetRawMachineShftData(string query);
}