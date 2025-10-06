using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IConvertingMachinePerformanceRepo : IScopedService
{
    Task<List<ConvertingMachinePerformanceDto>> CreateOrUpdateMachineProgressTxn(List<ConvertingMachinePerformanceDto> _ConvertingMachinePerformancesDto);

    Task<List<ConvertingMachinePerformanceDto>> CreateOrUpdateMachineTransactTxn(List<ConvertingMachinePerformanceDto> _ConvertingMachinePerformancesDto);
}