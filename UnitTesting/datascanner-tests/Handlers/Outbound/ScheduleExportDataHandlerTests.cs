using System.Collections.Generic;
using System.Threading.Tasks;
using corr.integration.common;
using corr.integration.domain;
using corr.integration.infrastructure.corrdbrepo;
using corr.integration.intg.entity;
using corr.integration.core.handler;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace corr.integration.tests.handler
{
    public class ScheduleExportDataHandlerTests
    {
        private readonly Mock<IScheduleDao> _scheduleDaoMock;
        private readonly Mock<ILogger<ScheduleExportDataHandler>> _loggerMock;
        private readonly ScheduleExportDataHandler _handler;

        private readonly EventListenerDto _eventListener;
        private readonly EventListenerStatusDto _eventListenerStatus;
        private readonly ExportTransactionDto _exportTransaction;

        public ScheduleExportDataHandlerTests()
        {
            _scheduleDaoMock = new Mock<IScheduleDao>();
            _loggerMock = new Mock<ILogger<ScheduleExportDataHandler>>();

            _handler = new ScheduleExportDataHandler(_scheduleDaoMock.Object, _loggerMock.Object);

            _eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Schedule" }
            };

            _eventListenerStatus = new EventListenerStatusDto { Pointer = 20 };
            _exportTransaction = new ExportTransactionDto { TransactionCount = 1 };
        }

        [Fact]
        public async Task GetBulkDataForExport_ShouldReturnSchedules()
        {
            // Arrange
            var expected = new List<ExportData<ScheduleDto>>
            {
                new ExportData<ScheduleDto>
                {
                    Data = new ScheduleDto
                    {
                        OrderID = "ORD12345",
                        OrderLink = 1001,
                        CustID = "CUST01",
                        CustomerLink = 500,
                        CustomerName = "Acme Corporation",
                        CustomerShortName = "Acme",
                        Quantity = 2000,
                        SpecialInstructions = "Handle with care",
                        SpecID = "SPEC001",
                        SpecLink = 300,
                        CustItemID = "ITEM789",
                        Flute = "B",
                        GradeID = "GRADEA",
                        StyleCode = "STY001",
                        BlankWidth = 120.5,
                        BlankLength = 240.8,
                        ItemWidth = 118.0,
                        ItemLength = 238.0,
                        ItemDepth = 50.0,
                        SheetWidth = 125.0,
                        SheetLength = 250.0,
                        Station1 = "Cutting",
                        Station2 = "Folding",
                        Station3 = "Packing",
                        OrderType = 1,
                        DueDateTime = DateTime.UtcNow.AddDays(7),
                        LateProductionDateTime = DateTime.UtcNow.AddDays(10),
                        CurrentDateTime = DateTime.UtcNow,
                        CorrStopDateTime = null,
                        CorrEndOfSchedule = DateTime.UtcNow.AddDays(14),
                        SetupID = "SETUP001",
                        StartSetupDateTime = DateTime.UtcNow.AddHours(1),
                        StartRunDateTime = DateTime.UtcNow.AddHours(2),
                        EndRunDateTime = DateTime.UtcNow.AddHours(5),
                        SchPrimaryID = "SCHPRI001",
                        SchSystemConfig = "SYS_CONFIG_01",
                        SchWorkCenter = "WC100",
                        SchJobID = "JOB456",
                        SchFormID = "FORMX",
                        SchTaskID = "TASK789",
                        TransactionLink = 9999,
                        Dataint1 = "DINT_VALUE"
                    } 
                }
            };

            string expectedQuery = "SELECT * FROM Schedule OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY";

            _scheduleDaoMock
                .Setup(x => x.GetSchedulesAsync(expectedQuery))
                .ReturnsAsync(expected);

            // Act
            var result = await _handler.GetBulkDataForExport(_eventListener, _eventListenerStatus, _exportTransaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("ORD12345", result[0].Data.OrderID);
            Assert.Equal(1001, result[0].Data.OrderLink);
            Assert.Equal("CUST01", result[0].Data.CustID);
            Assert.Equal(500, result[0].Data.CustomerLink);
            Assert.Equal("Acme Corporation", result[0].Data.CustomerName);
            Assert.Equal("Acme", result[0].Data.CustomerShortName);
            Assert.Equal(2000, result[0].Data.Quantity);
            Assert.Equal("Handle with care", result[0].Data.SpecialInstructions);
            Assert.Equal("SPEC001", result[0].Data.SpecID);
            Assert.Equal(300, result[0].Data.SpecLink);
            Assert.Equal("ITEM789", result[0].Data.CustItemID);
            Assert.Equal("B", result[0].Data.Flute);
            Assert.Equal("GRADEA", result[0].Data.GradeID);
            Assert.Equal("STY001", result[0].Data.StyleCode);
            Assert.Equal(120.5, result[0].Data.BlankWidth);
            Assert.Equal(240.8, result[0].Data.BlankLength);
            Assert.Equal(118.0, result[0].Data.ItemWidth);
            Assert.Equal(238.0, result[0].Data.ItemLength);
            Assert.Equal(50.0, result[0].Data.ItemDepth);
            Assert.Equal(125.0, result[0].Data.SheetWidth);
            Assert.Equal(250.0, result[0].Data.SheetLength);
            Assert.Equal("Cutting", result[0].Data.Station1);
            Assert.Equal("Folding", result[0].Data.Station2);
            Assert.Equal("Packing", result[0].Data.Station3);
            Assert.Equal(1, result[0].Data.OrderType);
            Assert.Equal("SETUP001", result[0].Data.SetupID);
            Assert.Equal("SCHPRI001", result[0].Data.SchPrimaryID);
            Assert.Equal("SYS_CONFIG_01", result[0].Data.SchSystemConfig);
            Assert.Equal("WC100", result[0].Data.SchWorkCenter);
            Assert.Equal("JOB456", result[0].Data.SchJobID);
            Assert.Equal("FORMX", result[0].Data.SchFormID);
            Assert.Equal("TASK789", result[0].Data.SchTaskID);
            Assert.Equal(9999, result[0].Data.TransactionLink);
            Assert.Equal("DINT_VALUE", result[0].Data.Dataint1);
            _scheduleDaoMock.Verify(x => x.GetSchedulesAsync(expectedQuery), Times.Once);
        }

        [Fact]
        public async Task GetDataForExport_ShouldReturnSchedules()
        {
            // Arrange
            var expected = new List<ExportData<ScheduleDto>>
            {
                new ExportData<ScheduleDto>
                {
                    Data = new ScheduleDto
                    {
                        OrderID = "ORD12345",
                        OrderLink = 1001,
                        CustID = "CUST01",
                        CustomerLink = 500,
                        CustomerName = "Acme Corporation",
                        CustomerShortName = "Acme",
                        Quantity = 2000,
                        SpecialInstructions = "Handle with care",
                        SpecID = "SPEC001",
                        SpecLink = 300,
                        CustItemID = "ITEM789",
                        Flute = "B",
                        GradeID = "GRADEA",
                        StyleCode = "STY001",
                        BlankWidth = 120.5,
                        BlankLength = 240.8,
                        ItemWidth = 118.0,
                        ItemLength = 238.0,
                        ItemDepth = 50.0,
                        SheetWidth = 125.0,
                        SheetLength = 250.0,
                        Station1 = "Cutting",
                        Station2 = "Folding",
                        Station3 = "Packing",
                        OrderType = 1,
                        DueDateTime = DateTime.UtcNow.AddDays(7),
                        LateProductionDateTime = DateTime.UtcNow.AddDays(10),
                        CurrentDateTime = DateTime.UtcNow,
                        CorrStopDateTime = null,
                        CorrEndOfSchedule = DateTime.UtcNow.AddDays(14),
                        SetupID = "SETUP001",
                        StartSetupDateTime = DateTime.UtcNow.AddHours(1),
                        StartRunDateTime = DateTime.UtcNow.AddHours(2),
                        EndRunDateTime = DateTime.UtcNow.AddHours(5),
                        SchPrimaryID = "SCHPRI001",
                        SchSystemConfig = "SYS_CONFIG_01",
                        SchWorkCenter = "WC100",
                        SchJobID = "JOB456",
                        SchFormID = "FORMX",
                        SchTaskID = "TASK789",
                        TransactionLink = 9999,
                        Dataint1 = "DINT_VALUE"
                    } 
                }
            };

            string expectedQuery = "SELECT * FROM Schedule OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY";

            _scheduleDaoMock
                .Setup(x => x.GetSchedulesAsync(expectedQuery))
                .ReturnsAsync(expected);

            // Act
            var result = await _handler.GetDataForExport(_eventListener, _eventListenerStatus, _exportTransaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("ORD12345", result[0].Data.OrderID);
            Assert.Equal(1001, result[0].Data.OrderLink);
            Assert.Equal("CUST01", result[0].Data.CustID);
            Assert.Equal(500, result[0].Data.CustomerLink);
            Assert.Equal("Acme Corporation", result[0].Data.CustomerName);
            Assert.Equal("Acme", result[0].Data.CustomerShortName);
            Assert.Equal(2000, result[0].Data.Quantity);
            Assert.Equal("Handle with care", result[0].Data.SpecialInstructions);
            Assert.Equal("SPEC001", result[0].Data.SpecID);
            Assert.Equal(300, result[0].Data.SpecLink);
            Assert.Equal("ITEM789", result[0].Data.CustItemID);
            Assert.Equal("B", result[0].Data.Flute);
            Assert.Equal("GRADEA", result[0].Data.GradeID);
            Assert.Equal("STY001", result[0].Data.StyleCode);
            Assert.Equal(120.5, result[0].Data.BlankWidth);
            Assert.Equal(240.8, result[0].Data.BlankLength);
            Assert.Equal(118.0, result[0].Data.ItemWidth);
            Assert.Equal(238.0, result[0].Data.ItemLength);
            Assert.Equal(50.0, result[0].Data.ItemDepth);
            Assert.Equal(125.0, result[0].Data.SheetWidth);
            Assert.Equal(250.0, result[0].Data.SheetLength);
            Assert.Equal("Cutting", result[0].Data.Station1);
            Assert.Equal("Folding", result[0].Data.Station2);
            Assert.Equal("Packing", result[0].Data.Station3);
            Assert.Equal(1, result[0].Data.OrderType);
            Assert.Equal("SETUP001", result[0].Data.SetupID);
            Assert.Equal("SCHPRI001", result[0].Data.SchPrimaryID);
            Assert.Equal("SYS_CONFIG_01", result[0].Data.SchSystemConfig);
            Assert.Equal("WC100", result[0].Data.SchWorkCenter);
            Assert.Equal("JOB456", result[0].Data.SchJobID);
            Assert.Equal("FORMX", result[0].Data.SchFormID);
            Assert.Equal("TASK789", result[0].Data.SchTaskID);
            Assert.Equal(9999, result[0].Data.TransactionLink);
            Assert.Equal("DINT_VALUE", result[0].Data.Dataint1);
            _scheduleDaoMock.Verify(x => x.GetSchedulesAsync(expectedQuery), Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ShouldReturnTrue()
        {
            // Act
            var result = await _handler.ProcessBulkPostExport(_eventListener, _eventListenerStatus, new List<ExportData<ScheduleDto>>());

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ProcessPostExport_ShouldReturnTrue()
        {
            // Act
            var result = await _handler.ProcessPostExport(_eventListener, _eventListenerStatus, new List<ExportData<ScheduleDto>>());

            // Assert
            Assert.True(result);
        }
    }
}
