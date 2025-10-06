using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.handler;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.exporthandler.Tests
{
    public class MachineShiftAdjustmentExportDataHandlerTests
    {
        private readonly Mock<IMachineShiftDao> _machineShiftDaoMock;
        private readonly Mock<IMachineShiftGroupingService> _machineShiftGroupingServiceMock;
        private readonly Mock<ITransactDao> _transactDaoMock;
        private readonly Mock<ILogger<MachineShiftAdjustmentExportDataHandler>> _loggerMock;
        private readonly MachineShiftAdjustmentExportDataHandler _handler;

        public MachineShiftAdjustmentExportDataHandlerTests()
        {
            _machineShiftDaoMock = new Mock<IMachineShiftDao>();
            _machineShiftGroupingServiceMock = new Mock<IMachineShiftGroupingService>();
            _transactDaoMock = new Mock<ITransactDao>();
            _loggerMock = new Mock<ILogger<MachineShiftAdjustmentExportDataHandler>>();

            _handler = new MachineShiftAdjustmentExportDataHandler(
                _machineShiftDaoMock.Object,
                _machineShiftGroupingServiceMock.Object,
                _transactDaoMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task GetDataForExport_CallsProcessDataForExport()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Transactions" },
                EventListenerQueries = new List<EventListenerQueryDto>
                {
                    new EventListenerQueryDto { Name = "machineshiftadjustment", Query = "SELECT * FROM MachineShift WHERE ModifiedAreaLink IN (parameterPlaceholders)" }
                }
            };

            var eventListenerStatus = new EventListenerStatusDto { Pointer = 0, lastreadindex = 1 };
            var exportTransaction = new ExportTransactionDto();

            var mockTransactions = new List<ExportData<TransactDto>>
            {
                new ExportData<TransactDto> { Data = new TransactDto { ModifiedAreaLink = 12,  TransactionLink = 2 } }
            };

            _transactDaoMock.Setup(x => x.GetAllTransactions(It.IsAny<string>()))
                .ReturnsAsync(mockTransactions);

            _machineShiftDaoMock.Setup(x => x.GetRawMachineShftData(It.IsAny<string>()))
                .ReturnsAsync(new List<AreaShiftDto>());
            

            _machineShiftGroupingServiceMock.Setup(x => x.GroupAndMap(It.IsAny<List<AreaShiftDto>>()))
                .Returns(new List<ExportData<MachineShiftDto>>
                {
                    new ExportData<MachineShiftDto> { Data = new MachineShiftDto(){ 
                        
                       ShiftDetail = new List<MachineShiftDataDto>{ new MachineShiftDataDto {
                            
                            ShiftID = "Shift001",
                            StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                            EndDateTime   = new DateTime(2025, 9, 2, 9, 30, 0), 
                            CrewID = "Crew001",
                            ShiftDetailDesc = "ShiftDetailDesc001",
                            IsActive = true,
                            DeletedFlag = 0,
                            Description = "Description001",
                            DownReasonLink = 1,
                            CorrugatorShiftID = "CorrugatorShiftID001",
                            CorrugatorTeamID = "CorrugatorTeamID001",
                            StartDate =  TimeSpan.Zero  ,
                            EndDate = TimeSpan.FromHours(1),
                            PrimaryID = "PrimaryID001",
                            ProductionDay = 1,
                            ActiveShift = 1,
                            ArchiveFlag = 0,
                            AreaLink = 1,
                            ControllerShiftProcessedFlag = 0,
                            CrewLink = 1,
                            CrewSize = 5,
                            MessageReviewed = 0,
                            Messages = "Messages001",
                            ShiftLink = 1,
                            ShiftNumber = 1,
                            ShiftSummarizedFlag = 0


                        } },
                       MachineID = "Machine001",
                       PlantId = "Plant001",
                       ShiftDesc = "ShiftDesc001",
                       }
                } });

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventListenerStatus, exportTransaction);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Machine001", result[0].Data.MachineID);
            Assert.Equal("Plant001", result[0].Data.PlantId);
            Assert.Equal("ShiftDesc001", result[0].Data.ShiftDesc);
            Assert.Equal("Shift001", result[0].Data.ShiftDetail[0].ShiftID);
            Assert.Equal("Shift001", result[0].Data.ShiftDetail[0].ShiftID);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result[0].Data.ShiftDetail[0].StartDateTime);
            Assert.Equal(new DateTime(2025, 9, 2, 9, 30, 0), result[0].Data.ShiftDetail[0].EndDateTime);
            Assert.Equal("Crew001", result[0].Data.ShiftDetail[0].CrewID);
            Assert.Equal("ShiftDetailDesc001", result[0].Data.ShiftDetail[0].ShiftDetailDesc);
            Assert.Equal(true, result[0].Data.ShiftDetail[0].IsActive);
            Assert.Equal(0, result[0].Data.ShiftDetail[0].DeletedFlag);
            Assert.Equal("Description001", result[0].Data.ShiftDetail[0].Description);
            Assert.Equal(1, result[0].Data.ShiftDetail[0].DownReasonLink);
            Assert.Equal("CorrugatorShiftID001", result[0].Data.ShiftDetail[0].CorrugatorShiftID);
            Assert.Equal("CorrugatorTeamID001", result[0].Data.ShiftDetail[0].CorrugatorTeamID);
            Assert.Equal(TimeSpan.Zero, result[0].Data.ShiftDetail[0].StartDate);
            Assert.Equal(TimeSpan.FromHours(1), result[0].Data.ShiftDetail[0].EndDate);
            Assert.Equal("PrimaryID001", result[0].Data.ShiftDetail[0].PrimaryID);
            Assert.Equal(1, result[0].Data.ShiftDetail[0].ProductionDay.Value);
            Assert.Equal(1, result[0].Data.ShiftDetail[0].ActiveShift.Value);
            Assert.Equal(0, result[0].Data.ShiftDetail[0].ArchiveFlag);
            Assert.Equal(1, result[0].Data.ShiftDetail[0].AreaLink);
            Assert.Equal(0, result[0].Data.ShiftDetail[0].ControllerShiftProcessedFlag);
            Assert.Equal(1, result[0].Data.ShiftDetail[0].CrewLink);
            Assert.Equal(5, result[0].Data.ShiftDetail[0].CrewSize.Value);
            Assert.Equal(0, result[0].Data.ShiftDetail[0].MessageReviewed.Value);
            Assert.Equal("Messages001", result[0].Data.ShiftDetail[0].Messages);
            Assert.Equal(1, result[0].Data.ShiftDetail[0].ShiftLink);
            Assert.Equal(1, result[0].Data.ShiftDetail[0].ShiftNumber.Value);
            Assert.Equal(0, result[0].Data.ShiftDetail[0].ShiftSummarizedFlag);
            Assert.Equal(new DateTime(2025, 9, 2, 9, 30, 0), result[0].Data.ShiftDetail[0].EndDateTime);
            Assert.Equal("Crew001", result[0].Data.ShiftDetail[0].CrewID);
            Assert.Equal("ShiftDetailDesc001", result[0].Data.ShiftDetail[0].ShiftDetailDesc);
            Assert.Equal(true, result[0].Data.ShiftDetail[0].IsActive);
            
            Assert.Equal(2, eventListenerStatus.lastreadindex);
            Assert.Equal(1, exportTransaction.TransactionCount);

            _transactDaoMock.Verify(x => x.GetAllTransactions(It.IsAny<string>()), Times.Once);
            _machineShiftDaoMock.Verify(x => x.GetRawMachineShftData(It.IsAny<string>()), Times.Once);
            _machineShiftGroupingServiceMock.Verify(x => x.GroupAndMap(It.IsAny<List<AreaShiftDto>>()), Times.Once);
        }

        [Fact]
        public async Task ProcessDataForExport_ReturnsEmpty_WhenNoTransactions()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Transactions" },
                EventListenerQueries = new List<EventListenerQueryDto>
                {
                    new EventListenerQueryDto { Name = "machineshiftadjustment", Query = "SELECT * FROM MachineShift WHERE ModifiedAreaLink IN (parameterPlaceholders)" }
                }
            };

            var eventListenerStatus = new EventListenerStatusDto { Pointer = 0, lastreadindex = 1 };
            var exportTransaction = new ExportTransactionDto();

            _transactDaoMock.Setup(x => x.GetAllTransactions(It.IsAny<string>()))
                .ReturnsAsync(new List<ExportData<TransactDto>>());

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventListenerStatus, exportTransaction);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((o, t) => o.ToString().Contains("No transactions found")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Act
            var result = await _handler.ProcessBulkPostExport(new EventListenerDto(), new EventListenerStatusDto(), new List<ExportData<MachineShiftDto>>());

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ProcessPostExport_ReturnsTrue()
        {
            // Act
            var result = await _handler.ProcessPostExport(new EventListenerDto(), new EventListenerStatusDto(), new List<ExportData<MachineShiftDto>>());

            // Assert
            Assert.True(result);
        }
    }
}
