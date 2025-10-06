using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IFluteHandler : IScopedService
{
    Task<ApiResponse<List<FluteDto>>> CreateOrupdateFluteAsync(FluteDto[] fluteDto);
}