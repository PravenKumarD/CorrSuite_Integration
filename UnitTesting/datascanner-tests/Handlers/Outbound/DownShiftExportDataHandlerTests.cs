using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.tests.core.handler
{
    public class DownShiftExportDataHandlerTest
    {
        private readonly Mock<IAreaShiftDao> _areaShiftDaoMock;
        private readonly Mock<ITransactDao> _transactDaoMock;
        private readonly Mock<ILogger<DownShiftExportDataHandler>> _loggerMock;
        private readonly DownShiftExportDataHandler _handler;

        public DownShiftExportDataHandlerTest()
        {
            _areaShiftDaoMock = new Mock<IAreaShiftDao>();
            _transactDaoMock = new Mock<ITransactDao>();
            _loggerMock = new Mock<ILogger<DownShiftExportDataHandler>>();

            _handler = new DownShiftExportDataHandler(
                _areaShiftDaoMock.Object,
                _transactDaoMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task GetBulkDataForExport_ShouldReturnDataFromDao()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM AreaShift" },
                BatchSize = 5
            };
            var status = new EventListenerStatusDto { Pointer = 0 };
            var exportTransaction = new ExportTransactionDto();

            var expected = new List<ExportData<AreaShiftDto>>
            {
                new ExportData<AreaShiftDto> { Data = new AreaShiftDto {  EntityId = "1", PlantId = "1", ActiveShift = 1, ArchiveFlag = 0, AreaLink = 2, ControllerShiftProcessedFlag = 0, 
                 CorrugatorShiftID = "testCorrugatorShiftID" , CorrugatorTeamID = "testCorrugatorTeamID", CrewID = "testCrewID", CrewLink = 2, CrewSize = 3, DeletedFlag = 0, Description = "testDescription",
                 DownReasonLink = 3, MachineID = "testMachineID", IsActive = true, MessageReviewed = 2 , Messages = "testMsg", PrimaryID = "testPrimaryID", ProductionDay = 2, ShiftDetailDesc = "testShiftDetailDesc",
                 ShiftID = "testShiftID", ShiftLink = 3, ShiftDesc = "testShiftDesc", ShiftNumber = 2, ShiftSummarizedFlag = 0, StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                 EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),  StartDate =  TimeSpan.Zero  , EndDate = TimeSpan.FromHours(1) } }
            };

            _areaShiftDaoMock.Setup(x => x.GetAllAreaShft(It.IsAny<string>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, status, exportTransaction);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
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
        public async Task GetDataForExport_ShouldLogAndCallProcessDataForExport()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM AreaShift" },
                BatchSize = 10
            };
            var status = new EventListenerStatusDto { Pointer = 2 };
            var exportTransaction = new ExportTransactionDto();

            // Mock dao to avoid null inside internal call
            _transactDaoMock.Setup(x => x.GetAllTransactions(It.IsAny<string>()))
                .ReturnsAsync(new List<ExportData<TransactDto>>());

            // Act
            var result = await _handler.GetDataForExport(eventListener, status, exportTransaction);

            // Assert
            Assert.NotNull(result);
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<System.Exception>(),
                    (Func<It.IsAnyType, System.Exception, string>)It.IsAny<object>()),
                Times.AtLeastOnce);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ShouldAlwaysReturnTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var status = new EventListenerStatusDto();
            var data = new List<ExportData<AreaShiftDto>>
            {
                new ExportData<AreaShiftDto> { Data = new AreaShiftDto {  EntityId = "1", PlantId = "1", ActiveShift = 1, ArchiveFlag = 0, AreaLink = 2, ControllerShiftProcessedFlag = 0, 
                 CorrugatorShiftID = "testCorrugatorShiftID" , CorrugatorTeamID = "testCorrugatorTeamID", CrewID = "testCrewID", CrewLink = 2, CrewSize = 3, DeletedFlag = 0, Description = "testDescription",
                 DownReasonLink = 3, MachineID = "testMachineID", IsActive = true, MessageReviewed = 2 , Messages = "testMsg", PrimaryID = "testPrimaryID", ProductionDay = 2, ShiftDetailDesc = "testShiftDetailDesc",
                 ShiftID = "testShiftID", ShiftLink = 3, ShiftDesc = "testShiftDesc", ShiftNumber = 2, ShiftSummarizedFlag = 0, StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                 EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),  StartDate =  TimeSpan.Zero  , EndDate = TimeSpan.FromHours(1) } }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, status, data);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ProcessPostExport_ShouldAlwaysReturnTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var status = new EventListenerStatusDto();
            var data = new List<ExportData<AreaShiftDto>>
            {
                new ExportData<AreaShiftDto> { Data = new AreaShiftDto {  EntityId = "1", PlantId = "1", ActiveShift = 1, ArchiveFlag = 0, AreaLink = 2, ControllerShiftProcessedFlag = 0, 
                 CorrugatorShiftID = "testCorrugatorShiftID" , CorrugatorTeamID = "testCorrugatorTeamID", CrewID = "testCrewID", CrewLink = 2, CrewSize = 3, DeletedFlag = 0, Description = "testDescription",
                 DownReasonLink = 3, MachineID = "testMachineID", IsActive = true, MessageReviewed = 2 , Messages = "testMsg", PrimaryID = "testPrimaryID", ProductionDay = 2, ShiftDetailDesc = "testShiftDetailDesc",
                 ShiftID = "testShiftID", ShiftLink = 3, ShiftDesc = "testShiftDesc", ShiftNumber = 2, ShiftSummarizedFlag = 0, StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                 EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),  StartDate =  TimeSpan.Zero  , EndDate = TimeSpan.FromHours(1) } }
            };

            // Act
            var result = await _handler.ProcessPostExport(eventListener, status, data);

            // Assert
            Assert.True(result);
        }
    }
}
