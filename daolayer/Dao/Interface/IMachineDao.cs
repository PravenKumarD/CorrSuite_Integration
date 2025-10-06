using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IMachineDao : IScopedService
{
    Task<List<ExportData<MachineDto>>> GetAllMachines(string query);
}