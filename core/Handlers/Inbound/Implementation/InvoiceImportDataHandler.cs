using System.Text;
using System.Text.Json;
using com.efi.eflow.netclient.data;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public interface IInvoiceImportDataHandler : IImportDataHandler<InvoiceDto>
{
}

public class InvoiceImportDataHandler : IInvoiceImportDataHandler
{
    private readonly ILogger<InvoiceImportDataHandler> _logger;
    private IConfiguration _configuration;
    CorrDataDbContext dbContext;

    public InvoiceImportDataHandler(ILogger<InvoiceImportDataHandler> logger, IConfiguration configuration, CorrDataDbContext ctiDbContext)
    {
        _logger = logger;
        _configuration = configuration;
        dbContext = ctiDbContext;
    }


    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing Invoice data");

        string InvoiceResponse = string.Empty;

        if (message.Payload != null)
        {
            try
            {
                var invoices = JsonSerializer.Deserialize<InvoiceImportDto>(message.Payload, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (invoices != null)
                {
                    foreach (var invoice in invoices.Invoices)
                    {

                        var dbInvoice = dbContext.Invoices.FirstOrDefault(i => i.InvoiceLink == invoice.InvoiceLink);
                        if (dbInvoice != null)
                        {


                            if (invoice.ActionCode != null && invoice.ActionCode.ToString() == "Rejected")
                            {
                                dbInvoice.HostTransferFlag = 128;
                            }
                            else
                            {
                                dbInvoice.HostTransferFlag = 64;
                            }

                            // Save changes to the database
                            dbContext.SaveChanges();
                        }
                    }

                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing Customer data");
            }
        }
        
        return new ImportRetValue()
        {
            EntityName = "Invoice",
            Extra = new Dictionary<string, string>() {
                { "ResponsePayload", message.Payload ?? string.Empty }
            }
        };
    }

}
