using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public interface IPlantImportDataHandler: IImportDataHandler<PlantDto>
{
}

public class PlantImportDataHandler: IPlantImportDataHandler
{
    private readonly ILogger<PlantImportDataHandler> _logger;
    public PlantImportDataHandler(ILogger<PlantImportDataHandler> logger)
    {
        _logger = logger;
    }

    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing Plant data");
        return new ImportRetValue() {
            EntityName = "Plant",
            Pkey1 = "123",
            Pkey2 = "456",
            Extra = new Dictionary<string, string>() {
                { "Key1", "Value1" },
                { "Key2", "Value2" }
            }
        };
    }
}