using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface ILoadTagRepo : IScopedService
{
    Task<List<LoadTagDto>> CreateOrUpdateLoadTag(List<LoadTagDto> loadTagsDto);

    Task<List<LoadTagDto>> CreateOrUpdateMaterialTxn(List<LoadTagDto> loadTagsDto);
}