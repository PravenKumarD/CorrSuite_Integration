using System.Text;
using System.Text.Json;
using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.common.model;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public interface IRollStockImportDataHandler : IImportDataHandler<ASNRootDto>
{
}

public class RollStockImportDataHandler : IRollStockImportDataHandler
{
    private readonly ILogger<RollStockImportDataHandler> _logger;
    private IConfiguration _configuration;
    private IRollStockRepo _rollStockRepo;

    public RollStockImportDataHandler(ILogger<RollStockImportDataHandler> logger, IConfiguration configuration, IRollStockRepo rollStockRepo)
    {
        _logger = logger;
        _configuration = configuration;
        _rollStockRepo = rollStockRepo;
    }


    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing RollStock data");

        string RollStockResponse = string.Empty;

        if (message.Payload != null)
        {
            try
            {
                var rollStockDto = JsonSerializer.Deserialize<ASNRootDto>(message.Payload, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (rollStockDto != null && rollStockDto.ASN != null && rollStockDto.ASN.Count > 0)
                {
                    var responsePayload = await _rollStockRepo.RollStockReceipt(rollStockDto);

                    if (responsePayload.Status == "REJECTED")
                    {
                        RollStockResponse = JsonSerializer.Serialize(responsePayload, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                        return new ImportRetValue()
                        {
                            EntityName = "RollStock",
                            Extra = new Dictionary<string, string>() {
                                    { "ResponsePayload", RollStockResponse }
                                },
                            status = ImportIntegrationMessageStatus.PermanentlyFailed
                        };
                    }
                    else
                    {
                        RollStockResponse = JsonSerializer.Serialize(responsePayload.data, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                    }
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing RollStock data");
                throw ex;
            }
        }


        return new ImportRetValue()
        {
            EntityName = "RollStock",
            Extra = new Dictionary<string, string>() {
                { "ResponsePayload", RollStockResponse }
            }
        };
    }

}
