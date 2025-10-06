using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IMachDownDao : IScopedService
{
    Task<List<ExportData<MachDownDto>>> GetAllMachDownData(string query);
}