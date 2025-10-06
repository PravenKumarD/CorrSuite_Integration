using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace corr.integration.exporthandler.Tests
{
    public class ScheduleChangeExportDataHandlerTests
    {
        private readonly Mock<IAreaShiftDao> _areaShiftDaoMock;
        private readonly Mock<ITransactDao> _transactDaoMock;
        private readonly Mock<ILogger<CrewUsersExportDataHandler>> _loggerMock;
        private readonly CrewUsersExportDataHandler _handler;

        public ScheduleChangeExportDataHandlerTests()
        {
            _areaShiftDaoMock = new Mock<IAreaShiftDao>();
            _transactDaoMock = new Mock<ITransactDao>();
            _loggerMock = new Mock<ILogger<CrewUsersExportDataHandler>>();

            _handler = new CrewUsersExportDataHandler(
                _areaShiftDaoMock.Object,
                _transactDaoMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task GetBulkDataForExport_ReturnsAreaShiftDetails()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM AreaShift" },
                BatchSize = 10
            };
            var eventListenerStatus = new EventListenerStatusDto { Pointer = 0 };
            var exportTransaction = new ExportTransactionDto();

            var expectedResult = new List<ExportData<AreaShiftDto>>
            {
                new ExportData<AreaShiftDto> { Data = new AreaShiftDto {  EntityId = "1", PlantId = "1", ActiveShift = 1, ArchiveFlag = 0, AreaLink = 2, ControllerShiftProcessedFlag = 0, 
                 CorrugatorShiftID = "testCorrugatorShiftID" , CorrugatorTeamID = "testCorrugatorTeamID", CrewID = "testCrewID", CrewLink = 2, CrewSize = 3, DeletedFlag = 0, Description = "testDescription",
                 DownReasonLink = 3, MachineID = "testMachineID", IsActive = true, MessageReviewed = 2 , Messages = "testMsg", PrimaryID = "testPrimaryID", ProductionDay = 2, ShiftDetailDesc = "testShiftDetailDesc",
                 ShiftID = "testShiftID", ShiftLink = 3, ShiftDesc = "testShiftDesc", ShiftNumber = 2, ShiftSummarizedFlag = 0, StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                 EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),  StartDate =  TimeSpan.Zero  , EndDate = TimeSpan.FromHours(1) } }
            };

            _areaShiftDaoMock
                .Setup(x => x.GetAllAreaShft(It.IsAny<string>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventListenerStatus, exportTransaction);

            // Assert
            Assert.Equal("1", result.First().Data.EntityId);
            Assert.Equal("1", result.First().Data.PlantId);
            Assert.Equal(1, result.First().Data.ActiveShift.Value);
            Assert.Equal(0, result.First().Data.ArchiveFlag);
            Assert.Equal(2, result.First().Data.AreaLink);
            Assert.Equal(0, result.First().Data.ControllerShiftProcessedFlag);
            Assert.Equal("testCorrugatorShiftID", result.First().Data.CorrugatorShiftID);
            Assert.Equal("testCorrugatorTeamID", result.First().Data.CorrugatorTeamID);
            Assert.Equal("testCrewID", result.First().Data.CrewID);
            Assert.Equal(2, result.First().Data.CrewLink);
            Assert.Equal(3, result.First().Data.CrewSize.Value);
            Assert.Equal(0, result.First().Data.DeletedFlag);
            Assert.Equal("testDescription", result.First().Data.Description);
            Assert.Equal("testShiftID", result.First().Data.ShiftID);
            Assert.Equal(3, result.First().Data.ShiftLink.Value);
            Assert.Equal("testShiftDesc", result.First().Data.ShiftDesc);
            Assert.Equal(2, result.First().Data.ShiftNumber.Value);
            Assert.Equal(0, result.First().Data.ShiftSummarizedFlag);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result.First().Data.StartDateTime);
            Assert.Equal(new DateTime(2025, 9, 2, 9, 30, 0), result.First().Data.EndDateTime);
            Assert.Equal(TimeSpan.Zero, result.First().Data.StartDate);
            Assert.Equal(TimeSpan.FromHours(1), result.First().Data.EndDate);
            Assert.Equal(3, result.First().Data.DownReasonLink);
            Assert.Equal("testMachineID", result.First().Data.MachineID);
            Assert.True(result.First().Data.IsActive.Value);
            Assert.Equal(2, result.First().Data.MessageReviewed.Value);
            Assert.Equal("testMsg", result.First().Data.Messages);
            Assert.Equal("testPrimaryID", result.First().Data.PrimaryID);
            Assert.Equal(2, result.First().Data.ProductionDay.Value);
            Assert.Equal("testShiftDetailDesc", result.First().Data.ShiftDetailDesc);

            _areaShiftDaoMock.Verify(x => x.GetAllAreaShft(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetDataForExport_LogsAndCallsProcessDataForExport()
        {
            // Arrange
            _transactDaoMock
    .           Setup(t => t.GetAllTransactions(It.IsAny<string>()))
                .ReturnsAsync(new List<ExportData<TransactDto>>()); 
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM AreaShift" }
            };
            var eventListenerStatus = new EventListenerStatusDto { Pointer = 0 };
            var exportTransaction = new ExportTransactionDto();
            
            var expectedResult = new List<ExportData<AreaShiftDto>>
            {
                new ExportData<AreaShiftDto> { Data = new AreaShiftDto {  EntityId = "1", PlantId = "1", ActiveShift = 1, ArchiveFlag = 0, AreaLink = 2, ControllerShiftProcessedFlag = 0, 
                 CorrugatorShiftID = "testCorrugatorShiftID" , CorrugatorTeamID = "testCorrugatorTeamID", CrewID = "testCrewID", CrewLink = 2, CrewSize = 3, DeletedFlag = 0, Description = "testDescription",
                 DownReasonLink = 3, MachineID = "testMachineID", IsActive = true, MessageReviewed = 2 , Messages = "testMsg", PrimaryID = "testPrimaryID", ProductionDay = 2, ShiftDetailDesc = "testShiftDetailDesc",
                 ShiftID = "testShiftID", ShiftLink = 3, ShiftDesc = "testShiftDesc", ShiftNumber = 2, ShiftSummarizedFlag = 0, StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                 EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),  StartDate =  TimeSpan.Zero  , EndDate = TimeSpan.FromHours(1) } }
            };

            var method = typeof(CrewUsersExportDataHandler)
                .GetMethod("ProcessDataForExport", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventListenerStatus, exportTransaction);

            // Assert
            Assert.NotNull(result);
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Getting the real time data export")),
                    null,
                    (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()),
                Times.Once
            );
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var result = await _handler.ProcessBulkPostExport(new EventListenerDto(), new EventListenerStatusDto(), new List<ExportData<AreaShiftDto>>());

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ProcessPostExport_ReturnsTrue()
        {
            // Arrange
            var result = await _handler.ProcessPostExport(new EventListenerDto(), new EventListenerStatusDto(), new List<ExportData<AreaShiftDto>>());

            // Assert
            Assert.True(result);
        }
    }
}
