using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.interceptor;
using corr.integration.daolayer;
using corr.integration.domain;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public class PlantHandler: IPlantHandler {
    private readonly ILogger<PlantHandler> _logger;
    private readonly IPlantDao _plantDao;
    private readonly IAutomator<PlantDto> _automator;

    public PlantHandler(ILogger<PlantHandler> logger, IPlantDao plantDao, IAutomator<PlantDto> automator)
    {
        _logger = logger;
        _plantDao = plantDao;
        _automator = automator;
    }

    public async Task<ApiResponse<PlantDto>> CreatePlantAsync(PlantDto plantDto)
    {
        _logger.LogInformation("CreatePlantAsync called with plantDto: {plantDto}", plantDto);
        // Call Automator before creating plant
        List<ExportData<PlantDto>> plantList = new List<ExportData<PlantDto>> { new ExportData<PlantDto> { Data = plantDto } };
        var request = new AutomatorRequest<PlantDto>(plantList, AutomatorClass.CREATE_PLANT_CLASS);
        AutomatorResponse<PlantDto> automatorResp = await _automator.AskAutomator(request);
        if (!automatorResp.IsSuccess()) {
            _logger.LogError("CreatePlantAsync Automator failed with error: {error}", automatorResp.GetError());
            throw new CorrIntgException(ErrorCode.AUTOMATOR_ERROR_CODE, automatorResp.GetError());
        } else {
            plantDto = automatorResp.GetData()?[0]?.Data;
        }

        var result = await _plantDao.CreatePlantAsync(plantDto);
        _logger.LogInformation("CreatePlantAsync Created plant successfully");
        return new ApiResponse<PlantDto> (result);
    }
}