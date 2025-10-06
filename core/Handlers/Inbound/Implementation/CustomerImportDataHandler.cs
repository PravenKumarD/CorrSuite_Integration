using System.Text;
using System.Text.Json;
using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public interface ICustomerImportDataHandler : IImportDataHandler<CustomerDto>
{
}

public class CustomerImportDataHandler : ICustomerImportDataHandler
{
    private readonly ILogger<CustomerImportDataHandler> _logger;
    private IConfiguration _configuration;
    ICustomerRepo _customerRepo;

    public CustomerImportDataHandler(ILogger<CustomerImportDataHandler> logger, IConfiguration configuration, ICustomerRepo customerRepo)
    {
        _logger = logger;
        _configuration = configuration;
        _customerRepo = customerRepo;
    }


    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing Customer data");

        string CustomerResponse = string.Empty;

        if (message.Payload != null)
        {
            try
            {
                var customer = JsonSerializer.Deserialize<CustomerImportDto>(message.Payload, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (customer != null)
                {
                    var result = await _customerRepo.ImportCustomer(customer);

                    if (result.Status == "REJECTED")
                    {
                        CustomerResponse = JsonSerializer.Serialize(result, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                        return new ImportRetValue()
                        {
                            EntityName = "Customer",
                            Extra = new Dictionary<string, string>() {
                                    { "ResponsePayload", CustomerResponse }
                                },
                            status = ImportIntegrationMessageStatus.PermanentlyFailed
                        };
                    }
                    else
                    {
                        CustomerResponse = JsonSerializer.Serialize(result.data, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                    }


                }
                return new ImportRetValue()
                {
                    EntityName = "Customer",
                    Extra = new Dictionary<string, string>() {
                                    { "ResponsePayload", CustomerResponse }
                                },
                    status = ImportIntegrationMessageStatus.Processed
                };
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing Customer data");
                throw ex;
            }
        }

        else
        {
            throw new JsonException("Message payload is null or empty");
        }

    }

}
