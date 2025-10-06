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

namespace corr.integration.importhandler.Tests;

public class InvoiceImportDataHandlerTests
{
    private readonly Mock<ILogger<InvoiceImportDataHandler>> _loggerMock;
    private readonly IConfiguration _configuration;

    public InvoiceImportDataHandlerTests()
    {
        _loggerMock = new Mock<ILogger<InvoiceImportDataHandler>>();

        var inMemorySettings = new Dictionary<string, string>
        {
            { "TestKey", "TestValue" }
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings!)
            .Build();
    }

    private CorrDataDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<CorrDataDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new CorrDataDbContext(options);
    }

    [Fact]
    public async Task ImportData_ShouldUpdateInvoice_WhenInvoiceExistsAndRejected()
    {
        // Arrange
        var dbName = Guid.NewGuid().ToString();
        using var dbContext = CreateDbContext(dbName);

        var existingInvoice = new Invoice
        {
            InvoiceId = "SampleInv",
            InvoiceLink = 1,
            HostTransferFlag = 0,
            SalesTaxDesc1 = "InitialDesc",
            SalesTaxDesc2 = "InitialDesc2",
            InvoiceType = 2,
            BillOfLadingLink = 100,
            CreditTermLink = 200,
            InvoiceDate = DateTime.UtcNow,
            BilledFlag = 1,
            CustomerLink = 300
        };

        dbContext.Invoices.Add(existingInvoice);
        dbContext.SaveChanges();

        var handler = new InvoiceImportDataHandler(_loggerMock.Object, _configuration, dbContext);

        var message = new eFlowMessage
        {
            Payload = JsonSerializer.Serialize(new InvoiceImportDto
            {
                Invoices = new List<InvoiceDto>
                {
                    new InvoiceDto
                    {
                        InvoiceID = "SampleInv",
                        InvoiceLink = 1,
                        ActionCode = "Rejected"
                    }
                }
            })
        };

        // Act
        var result = await handler.ImportData(
            new ImportEventListenerDto(),
            new ImportEventHandlerDto(),
            message
        );

        // Assert
        var updatedInvoice = await dbContext.Invoices.FirstOrDefaultAsync(i => i.InvoiceLink == 1);
        Assert.NotNull(updatedInvoice);
        Assert.Equal((short)128, updatedInvoice!.HostTransferFlag); // rejected = 128

        Assert.Equal("Invoice", result.EntityName);
        Assert.Contains("ResponsePayload", result.Extra);
    }

    [Fact]
    public async Task ImportData_ShouldUpdateInvoice_WhenInvoiceExistsAndNotRejected()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<CorrDataDbContext>()
            .UseInMemoryDatabase(databaseName: "InvoiceTestDB_NotRejected")
            .Options;

        var loggerMock = new Mock<ILogger<InvoiceImportDataHandler>>();
        var configMock = new Mock<IConfiguration>();

        using (var context = new CorrDataDbContext(options))
        {
        
            context.Invoices.Add(new Invoice
            {
                InvoiceId = "SampleInv",
                InvoiceLink = 2,
                HostTransferFlag = 0,
                SalesTaxDesc1 = "InitialDesc",
                SalesTaxDesc2 = "InitialDesc2",
                InvoiceType = 2,
                BillOfLadingLink = 100,
                CreditTermLink = 200,
                InvoiceDate = DateTime.UtcNow,
                BilledFlag = 1,
                CustomerLink = 300
            });
            context.SaveChanges();

            var handler = new InvoiceImportDataHandler(loggerMock.Object, configMock.Object, context);

            var importEvent = new ImportEventListenerDto();
            var handlerDto = new ImportEventHandlerDto();

            var payload = JsonSerializer.Serialize(new InvoiceImportDto
            {
                Invoices = new List<InvoiceDto>
                {
                    new InvoiceDto
                    {
                        InvoiceLink = 2,
                        ActionCode = "Approved" // Not Rejected
                    }
                }
            });

            var message = new eFlowMessage { Payload = payload };

            // Act
            var result = await handler.ImportData(importEvent, handlerDto, message);

            // Assert
            var updatedInvoice = context.Invoices.First(i => i.InvoiceLink == 2);
            Assert.Equal((short)64, updatedInvoice.HostTransferFlag); // expected for Approved
            Assert.Equal("Invoice", result.EntityName);
        }
    }


    [Fact]
    public async Task ImportData_ShouldReturnWithEmptyPayload_WhenPayloadIsNull()
    {
        // Arrange
        using var dbContext = CreateDbContext(Guid.NewGuid().ToString());
        var handler = new InvoiceImportDataHandler(_loggerMock.Object, _configuration, dbContext);

        var message = new eFlowMessage { Payload = null };

        // Act
        var result = await handler.ImportData(
            new ImportEventListenerDto(),
            new ImportEventHandlerDto(),
            message
        );

        // Assert
        Assert.Equal("Invoice", result.EntityName);
        Assert.Equal(string.Empty, result.Extra["ResponsePayload"]);
    }

    [Fact]
    public async Task ImportData_ShouldLogError_WhenInvalidJson()
    {
        // Arrange
        using var dbContext = CreateDbContext(Guid.NewGuid().ToString());
        var handler = new InvoiceImportDataHandler(_loggerMock.Object, _configuration, dbContext);

        var message = new eFlowMessage { Payload = "INVALID_JSON" };

        // Act
        var result = await handler.ImportData(
            new ImportEventListenerDto(),
            new ImportEventHandlerDto(),
            message
        );

        // Assert
        Assert.Equal("Invoice", result.EntityName);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Error deserializing Customer data")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()
            ),
            Times.Once
        );
    }
}
