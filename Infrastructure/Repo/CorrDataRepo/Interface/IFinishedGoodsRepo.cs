using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IFinishedGoodsRepo : IScopedService
{
    Task<List<FinishedGoodsDto>> UpdateFinishedGoodsAsync(List<FinishedGoodsDto> FinishedGoodssDto);
}