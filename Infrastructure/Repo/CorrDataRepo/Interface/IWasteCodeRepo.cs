using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IWasteCodeRepo : IScopedService
{
    Task<List<WastReasDto>> UpdateWasteCodeAsync(List<WastReasDto> WastReasDto);
}