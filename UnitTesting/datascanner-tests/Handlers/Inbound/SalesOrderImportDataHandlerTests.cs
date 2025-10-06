using com.efi.eflow.netclient.data;
using corr.ctidb.dbcontext;
using corr.integration.core.handler;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text.Json;
using Xunit;

namespace corr.integration.core.tests.handler
{
    public class SalesOrderImportDataHandlerTests
    {
        private readonly Mock<ILogger<SalesOrderImportDataHandler>> _loggerMock;
        private readonly Mock<IConfiguration> _configurationMock;

        private readonly CorrDataDbContext _dbContext;
        private readonly SalesOrderImportDataHandler _handler;

        public SalesOrderImportDataHandlerTests()
        {
            _loggerMock = new Mock<ILogger<SalesOrderImportDataHandler>>();
            _configurationMock = new Mock<IConfiguration>();

            var options = new DbContextOptionsBuilder<CorrDataDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new CorrDataDbContext(options);

            // Seed Hold Reason
            _dbContext.OrderHoldReasons.Add(new corr.integration.ctidb.model.OrderHoldReason
            {
                OrderHoldReasonLink = 1,
                HoldDescription = "ERP Hold",
                CategoryFlag = 1    
            });
            _dbContext.SaveChanges();

            _handler = new SalesOrderImportDataHandler(
                _loggerMock.Object,
                _configurationMock.Object,
                _dbContext
            );
        }

        [Fact]
        public async Task ImportData_ShouldReturnSalesOrderEntityName()
        {
        // Arrange
        var erpHoldReasonLink = OrderHoldReason.ConfigERPHoldReasonLink(_dbContext);

        // Seed Hold Reason
        _dbContext.OrderHoldReasons.Add(new corr.integration.ctidb.model.OrderHoldReason
        {
            OrderHoldReasonLink = erpHoldReasonLink,
            HoldDescription = "ERP Hold"
        });
        _dbContext.SaveChanges();

        var dto = new SalesOrderImportDto
        {
            SalesOrders = new List<SalesOrderDto>
            {
                new SalesOrderDto
                {
                    OrderID = "101",
                    SalesOrderLine = new List<SalesOrderLineDto>
                    {
                        new SalesOrderLineDto { SalesLineLink = 5001 }
                    }
                }
            }
        };

        var jsonPayload = JsonSerializer.Serialize(dto);
        var message = new eFlowMessage { Payload = jsonPayload };

        // Seed Order with hold
        var order = new corr.integration.ctidb.model.Order
        {
            SalesLineLink = 5001,
            OrderId = "102",
            OrderHolds = new List<corr.integration.ctidb.model.OrderHold>
            {
                new corr.integration.ctidb.model.OrderHold
                {
                    OrderHoldReasonLink = erpHoldReasonLink
                }
            }
        };
        _dbContext.Orders.Add(order);
        _dbContext.SaveChanges();

        // Act
        var result = await _handler.ImportData(
            new ImportEventListenerDto(),
            new ImportEventHandlerDto(),
            message
        );

        // Assert
        Assert.Equal("SalesOrder", result.EntityName);
        Assert.True(result.Extra.ContainsKey("ResponsePayload"));

    
        var updatedOrder = _dbContext.Orders
            .Include(o => o.OrderHolds)
            .First(o => o.SalesLineLink == 5001);

   
        if (updatedOrder.OrderHolds.Any())
        {
            Assert.All(updatedOrder.OrderHolds,
                h => Assert.Equal(0, h.OrderHoldReasonLink));
        }
        else
        {
            Assert.Empty(updatedOrder.OrderHolds);
        } }
    

        [Fact]
        public async Task ImportData_ShouldThrow_OnInvalidJson()
        {
            // Arrange
            var message = new eFlowMessage { Payload = "{ invalid json }" };

            // Act & Assert
            await Assert.ThrowsAsync<JsonException>(() =>
                _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message));
        }
    }
}
