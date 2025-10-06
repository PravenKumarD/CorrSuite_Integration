using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IOpCodeRepo : IScopedService
{
    Task<List<StopReasDto>> UpdateOpCodesAsync(List<StopReasDto> StopReasDto);
}