using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.Logging;

namespace corr.integration.tests.core.handler
{
    public class InventoryBalanceExportDataHandlerTests
    {
        private readonly Mock<IInventoryBalanceDao> _invBalDaoMock;
        private readonly InventoryBalanceExportDataHandler _handler;
        private readonly Mock<ILogger<InventoryBalanceExportDataHandler>> _loggerMock;

        public InventoryBalanceExportDataHandlerTests()
        {
            _invBalDaoMock = new Mock<IInventoryBalanceDao>();
            _loggerMock = new Mock<ILogger<InventoryBalanceExportDataHandler>>();
            _handler = new InventoryBalanceExportDataHandler(_invBalDaoMock.Object, _loggerMock.Object);
        }

        private EventListenerDto GetEventListener(int batchSize = 10, string baseQuery = "SELECT * FROM InventoryBalance")
        {
            return new EventListenerDto
            {
                BatchSize = batchSize,
                EventListenerConfig = new EventListenerConfigDto
                {
                    Data = baseQuery
                }
            };
        }

        private EventListenerStatusDto GetEventListenerStatus(int pointer = 0)
        {
            return new EventListenerStatusDto
            {
                Pointer = pointer
            };
        }

        private ExportTransactionDto GetExportTransaction()
        {
            return new ExportTransactionDto
            {
                TransactionCount = 1
            };
        }

        [Fact]
        public async Task GetBulkDataForExport_ReturnsExpectedData()
        {
            // Arrange
            var eventListener = GetEventListener();
            var eventListenerStatus = GetEventListenerStatus();
            var exportTransaction = GetExportTransaction();

            var expectedData = new List<ExportData<InventoryBalanceDto>>
            {
                new ExportData<InventoryBalanceDto> { Data = new InventoryBalanceDto
                {
                    LoadtagIdx = 1001,
                    Transactionlink = 2002,
                    TagNumber = 3003,
                    OrderID = "ORD12345",
                    PartID = "PART67890",
                    ControllerOrderID = "CTRL54321",
                    SpecID = "SPEC98765",
                    PlantId = "PLANT01",
                    OperationNo = 10,
                    Description = "Sample Inventory Balance",
                    MachineId = "MACH001",
                    SheetsPerLoad = 25.5m,
                    ItemPrimaryID = "ITEMPRIM001",
                    CommittedOperationLink = 1,
                    CommittedOperationNo = 2,
                    orderlink = 3,
                    opmachinelink = 4,
                    OPState = 5,
                    PreviousOperationNo = 6,
                    PreviousOperationLink = 7,
                    ProducedByOperationNo = 8,
                    stationidx = 9,
                    EntityId = "1",
                } }
            };

            _invBalDaoMock
                .Setup(x => x.GetAllInventoryBalances(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventListenerStatus, exportTransaction);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal(1001, result.First().Data.LoadtagIdx);
            Assert.Equal(2002, result.First().Data.Transactionlink);
            Assert.Equal(3003, result.First().Data.TagNumber);
            Assert.Equal("ORD12345", result.First().Data.OrderID);
            Assert.Equal("PART67890", result.First().Data.PartID);
            Assert.Equal("CTRL54321", result.First().Data.ControllerOrderID);
            Assert.Equal("SPEC98765", result.First().Data.SpecID);
            Assert.Equal("PLANT01", result.First().Data.PlantId);
            Assert.Equal(10, result.First().Data.OperationNo);
            Assert.Equal("Sample Inventory Balance", result.First().Data.Description);
            Assert.Equal("MACH001", result.First().Data.MachineId);
            Assert.Equal(25.5m, result.First().Data.SheetsPerLoad);
            Assert.Equal("ITEMPRIM001", result.First().Data.ItemPrimaryID);
            Assert.Equal(1, result.First().Data.CommittedOperationLink);
            Assert.Equal(2, result.First().Data.CommittedOperationNo);
            Assert.Equal(3, result.First().Data.orderlink);
            Assert.Equal(4, result.First().Data.opmachinelink);
            Assert.Equal(5, result.First().Data.OPState);
            Assert.Equal(6, result.First().Data.PreviousOperationNo);
            Assert.Equal(7, result.First().Data.PreviousOperationLink);
            Assert.Equal(8, result.First().Data.ProducedByOperationNo);
            Assert.Equal(9, result.First().Data.stationidx);
            Assert.Equal("1", result.First().Data.EntityId);
            Assert.IsType<InventoryBalanceDto>(result[0].Data);
            _invBalDaoMock.Verify(x => x.GetAllInventoryBalances(It.Is<string>(q => q.Contains("OFFSET"))), Times.Once);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsExpectedData()
        {
            // Arrange
            var eventListener = GetEventListener(5, "SELECT Id FROM InventoryBalance");
            var eventListenerStatus = GetEventListenerStatus(20);
            var exportTransaction = GetExportTransaction();

            var expectedData = new List<ExportData<InventoryBalanceDto>>
            {
               new ExportData<InventoryBalanceDto> { Data = new InventoryBalanceDto
                {
                    LoadtagIdx = 1001,
                    Transactionlink = 2002,
                    TagNumber = 3003,
                    OrderID = "ORD12345",
                    PartID = "PART67890",
                    ControllerOrderID = "CTRL54321",
                    SpecID = "SPEC98765",
                    PlantId = "PLANT01",
                    OperationNo = 10,
                    Description = "Sample Inventory Balance",
                    MachineId = "MACH001",
                    SheetsPerLoad = 25.5m,
                    ItemPrimaryID = "ITEMPRIM001",
                    CommittedOperationLink = 1,
                    CommittedOperationNo = 2,
                    orderlink = 3,
                    opmachinelink = 4,
                    OPState = 5,
                    PreviousOperationNo = 6,
                    PreviousOperationLink = 7,
                    ProducedByOperationNo = 8,
                    stationidx = 9,
                    EntityId = "1",
                } }
            };

            _invBalDaoMock
                .Setup(x => x.GetAllInventoryBalances(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventListenerStatus, exportTransaction);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal(1001, result.First().Data.LoadtagIdx);
            Assert.Equal(2002, result.First().Data.Transactionlink);
            Assert.Equal(3003, result.First().Data.TagNumber);
            Assert.Equal("ORD12345", result.First().Data.OrderID);
            Assert.Equal("PART67890", result.First().Data.PartID);
            Assert.Equal("CTRL54321", result.First().Data.ControllerOrderID);
            Assert.Equal("SPEC98765", result.First().Data.SpecID);
            Assert.Equal("PLANT01", result.First().Data.PlantId);
            Assert.Equal(10, result.First().Data.OperationNo);
            Assert.Equal("Sample Inventory Balance", result.First().Data.Description);
            Assert.Equal("MACH001", result.First().Data.MachineId);
            Assert.Equal(25.5m, result.First().Data.SheetsPerLoad);
            Assert.Equal("ITEMPRIM001", result.First().Data.ItemPrimaryID);
            Assert.Equal(1, result.First().Data.CommittedOperationLink);
            Assert.Equal(2, result.First().Data.CommittedOperationNo);
            Assert.Equal(3, result.First().Data.orderlink);
            Assert.Equal(4, result.First().Data.opmachinelink);
            Assert.Equal(5, result.First().Data.OPState);
            Assert.Equal(6, result.First().Data.PreviousOperationNo);
            Assert.Equal(7, result.First().Data.PreviousOperationLink);
            Assert.Equal(8, result.First().Data.ProducedByOperationNo);
            Assert.Equal(9, result.First().Data.stationidx);
            Assert.Equal("1", result.First().Data.EntityId);
            _invBalDaoMock.Verify(x => x.GetAllInventoryBalances(It.Is<string>(q => q.Contains("OFFSET"))), Times.Once);    
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = GetEventListener();
            var eventListenerStatus = GetEventListenerStatus();
            var data = new List<ExportData<InventoryBalanceDto>>
            {
               new ExportData<InventoryBalanceDto> { Data = new InventoryBalanceDto
                {
                    LoadtagIdx = 1001,
                    Transactionlink = 2002,
                    TagNumber = 3003,
                    OrderID = "ORD12345",
                    PartID = "PART67890",
                    ControllerOrderID = "CTRL54321",
                    SpecID = "SPEC98765",
                    PlantId = "PLANT01",
                    OperationNo = 10,
                    Description = "Sample Inventory Balance",
                    MachineId = "MACH001",
                    SheetsPerLoad = 25.5m,
                    ItemPrimaryID = "ITEMPRIM001",
                    CommittedOperationLink = 1,
                    CommittedOperationNo = 2,
                    orderlink = 3,
                    opmachinelink = 4,
                    OPState = 5,
                    PreviousOperationNo = 6,
                    PreviousOperationLink = 7,
                    ProducedByOperationNo = 8,
                    stationidx = 9,
                    EntityId = "1",
                } }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventListenerStatus, data);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ProcessPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = GetEventListener();
            var eventListenerStatus = GetEventListenerStatus();
            var data = new List<ExportData<InventoryBalanceDto>>
            {
               new ExportData<InventoryBalanceDto> { Data = new InventoryBalanceDto
                {
                    LoadtagIdx = 1001,
                    Transactionlink = 2002,
                    TagNumber = 3003,
                    OrderID = "ORD12345",
                    PartID = "PART67890",
                    ControllerOrderID = "CTRL54321",
                    SpecID = "SPEC98765",
                    PlantId = "PLANT01",
                    OperationNo = 10,
                    Description = "Sample Inventory Balance",
                    MachineId = "MACH001",
                    SheetsPerLoad = 25.5m,
                    ItemPrimaryID = "ITEMPRIM001",
                    CommittedOperationLink = 1,
                    CommittedOperationNo = 2,
                    orderlink = 3,
                    opmachinelink = 4,
                    OPState = 5,
                    PreviousOperationNo = 6,
                    PreviousOperationLink = 7,
                    ProducedByOperationNo = 8,
                    stationidx = 9,
                    EntityId = "1",
                } }
            };

            // Act
            var result = await _handler.ProcessPostExport(eventListener, eventListenerStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
