using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.handler;
using Moq;
using Xunit;

namespace corr.integration.exporthandler.Tests
{
    public class MachineShiftExportDataHandlerTests
    {
        private readonly Mock<IMachineShiftDao> _machineShiftDaoMock;
        private readonly Mock<IMachineShiftGroupingService> _groupingServiceMock;
        private readonly MachineShiftExportDataHandler _handler;

        public MachineShiftExportDataHandlerTests()
        {
            _machineShiftDaoMock = new Mock<IMachineShiftDao>();
            _groupingServiceMock = new Mock<IMachineShiftGroupingService>();
            _handler = new MachineShiftExportDataHandler(_machineShiftDaoMock.Object, _groupingServiceMock.Object);
        }

        private EventListenerDto CreateEventListener(string query = "SELECT * FROM MachineShifts")
        {
            return new EventListenerDto
            {
                EventListenerConfig = new EventListenerConfigDto { Data = query },
                BatchSize = 10
            };
        }

        private EventListenerStatusDto CreateStatus(int pointer = 0)
        {
            return new EventListenerStatusDto { Pointer = pointer };
        }

        private ExportTransactionDto CreateTransaction()
        {
            return new ExportTransactionDto();
        }

        [Fact]
        public async Task GetBulkDataForExport_ReturnsMappedDataAndSetsTransactionCount()
        {
            // Arrange
            var eventListener = CreateEventListener();
            var status = CreateStatus(5);
            var transaction = CreateTransaction();
            
            var rawData = new List<AreaShiftDto>
            {
                new AreaShiftDto { MachineID = "1", ShiftID = "Shift001", PlantId = "Plant001",  StartDateTime =  new DateTime(2025, 9, 2, 8, 30, 0), EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),
                CrewID = "Crew001", ShiftDesc = "ShiftDesc001", ShiftDetailDesc = "ShiftDetailDesc001"}
            };
            
            var groupedData = new List<ExportData<MachineShiftDto>>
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
                       MachineID = "1",
                       PlantId = "Plant001",
                       ShiftDesc = "ShiftDesc001",
                       }
                }
            };

            _machineShiftDaoMock
                .Setup(d => d.GetRawMachineShftData(It.IsAny<string>()))
                .ReturnsAsync(rawData);

            _groupingServiceMock
                .Setup(g => g.GroupAndMap(rawData))
                .Returns(groupedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, status, transaction);

            // Assert
            Assert.Single(result);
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
            Assert.Equal(1, transaction.TransactionCount);
            _machineShiftDaoMock.Verify(d => d.GetRawMachineShftData(It.Is<string>(q => q.Contains("OFFSET 5 ROWS FETCH NEXT 10 ROWS ONLY"))), Times.Once);
            _groupingServiceMock.Verify(g => g.GroupAndMap(rawData), Times.Once);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsMappedData()
        {
            // Arrange
            var eventListener = CreateEventListener();
            var status = CreateStatus();
            var transaction = CreateTransaction();

            var rawData = new List<AreaShiftDto>
            {
                new AreaShiftDto { MachineID = "1", ShiftID = "Shift001", PlantId = "Plant001",  StartDateTime =  new DateTime(2025, 9, 2, 8, 30, 0), EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),
                CrewID = "Crew001", ShiftDesc = "ShiftDesc001", ShiftDetailDesc = "ShiftDetailDesc001"}
            };
            
            var groupedData = new List<ExportData<MachineShiftDto>>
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
                       MachineID = "1",
                       PlantId = "Plant001",
                       ShiftDesc = "ShiftDesc001",
                       }
                }
            };

            _machineShiftDaoMock
                .Setup(d => d.GetRawMachineShftData(It.IsAny<string>()))
                .ReturnsAsync(rawData);

            _groupingServiceMock
                .Setup(g => g.GroupAndMap(rawData))
                .Returns(groupedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, status, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("1", result[0].Data.MachineID);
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
            _machineShiftDaoMock.Verify(d => d.GetRawMachineShftData(It.Is<string>(q => q.Contains("OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY"))), Times.Once);
            _groupingServiceMock.Verify(g => g.GroupAndMap(rawData), Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = CreateEventListener();
            var status = CreateStatus();
            var data = new List<ExportData<MachineShiftDto>>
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
                       MachineID = "1",
                       PlantId = "Plant001",
                       ShiftDesc = "ShiftDesc001",
                       }
                }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, status, data);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ProcessPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = CreateEventListener();
            var status = CreateStatus();
            var data = new List<ExportData<MachineShiftDto>>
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
                       MachineID = "1",
                       PlantId = "Plant001",
                       ShiftDesc = "ShiftDesc001",
                       }
                }
            };

            // Act
            var result = await _handler.ProcessPostExport(eventListener, status, data);

            // Assert
            Assert.True(result);
        }
    }
}
