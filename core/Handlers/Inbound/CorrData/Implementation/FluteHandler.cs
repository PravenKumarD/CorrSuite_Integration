using corr.integration.common;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public class FluteHandler : IFluteHandler
{
    private readonly IFluteRepo _fluteRepo;
    private readonly ILogger<FluteHandler> _logger;

    public FluteHandler(IFluteRepo fluteRepo, ILogger<FluteHandler> logger)
    {
        _fluteRepo = fluteRepo;
        _logger = logger;
    }

    public async Task<ApiResponse<List<FluteDto>>> CreateOrupdateFluteAsync(FluteDto[] fluteDto)
    {
        List<FluteDto> _fluteDto = await _fluteRepo.CreateOrUpdateFluteAsync(fluteDto);
        return new ApiResponse<List<FluteDto>>(_fluteDto);
    }
}