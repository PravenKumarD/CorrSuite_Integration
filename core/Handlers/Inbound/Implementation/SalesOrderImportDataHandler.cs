using System.Text;
using System.Text.Json;
using com.efi.eflow.netclient.data;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public interface ISalesOrderImportDataHandler : IImportDataHandler<SalesOrderDto>
{
}

public class SalesOrderImportDataHandler : ImportBaseRepo, ISalesOrderImportDataHandler
{
    private readonly ILogger<SalesOrderImportDataHandler> _logger;
    private IConfiguration _configuration;
    CorrDataDbContext dbContext;

    public SalesOrderImportDataHandler(ILogger<SalesOrderImportDataHandler> logger, IConfiguration configuration, CorrDataDbContext ctiDbContext): base(ctiDbContext)
    {
        _logger = logger;
        _configuration = configuration;
        dbContext = ctiDbContext;
    }


    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing SalesOrder data");

        
        string SalesOrderResponse = string.Empty;
        try
        {
            // Deserialize the incoming message payload to SalesOrderDto
            SalesOrderImportDto salesOrders = JsonSerializer.Deserialize<SalesOrderImportDto>(message.Payload);
            var result = ReleaseHold(salesOrders);
            return new ImportRetValue()
            {
                EntityName = "SalesOrder",
                Extra = new Dictionary<string, string>() {
                    { "ResponsePayload", JsonSerializer.Serialize(result) }
                }
            };
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error deserializing Sales Oorder data");
            throw ex;
        }        
    }

    public object ReleaseHold(SalesOrderImportDto salesOrders)
    {
        foreach (var salesOrder in salesOrders.SalesOrders)
        {
            var salesOrderLink = salesOrder.OrderID;
            bool isErpOrderHold = false;

            int orderERPHoldReasonLink = OrderHoldReason.ConfigERPHoldReasonLink(dbContext);

            var holdreason = dbContext.OrderHoldReasons
                .FirstOrDefault(o => o.OrderHoldReasonLink == orderERPHoldReasonLink);

            if (holdreason != null)
            {
                foreach (var salesOrderLine in salesOrder.SalesOrderLine)
                {
                    var orders = dbContext.Orders
                        .Include(x => x.OrderHolds)
                            .ThenInclude(x => x.OrderHoldReason)
                        .Where(x => x.SalesLineLink == salesOrderLine.SalesLineLink)
                        .ToList();

                    foreach (var order in orders)
                    {
                        var ordHoldToRemove = order.OrderHolds
                            .FirstOrDefault(x => x.OrderHoldReasonLink == orderERPHoldReasonLink);

                        if (ordHoldToRemove != null)
                        {
                            isErpOrderHold = true;

                            // Only remove the hold, not the reason
                            ordHoldToRemove.OrderHoldReasonLink = 0;
                            order.OrderHolds.Remove(ordHoldToRemove);
                            dbContext.OrderHolds.Remove(ordHoldToRemove);
                        }
                    }
                }

                if (isErpOrderHold)
                {
                    dbContext.SaveChanges();
                }
            }
        }

        return salesOrders;
    }

}
