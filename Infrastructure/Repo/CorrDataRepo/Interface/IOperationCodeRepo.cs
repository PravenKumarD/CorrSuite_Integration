using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IOperationCodeRepo : IScopedService
{
    Task<List<OpCodeDto>> UpdateOperationCodeAsync(List<OpCodeDto> OpCodeDto);
}