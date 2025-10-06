using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using Moq;

namespace corr.integration.core.handler.Tests
{
    public class DownTimeExportDataHandlerTests
    {
        private readonly Mock<IMachDownDao> _machDownDaoMock;
        
        private readonly DownTimeExportDataHandler _handler;

        public DownTimeExportDataHandlerTests()
        {
            _machDownDaoMock = new Mock<IMachDownDao>();
            _handler = new DownTimeExportDataHandler(_machDownDaoMock.Object);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsMachines()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM machdown" }
            };

            var eventStatus = new EventListenerStatusDto();
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<MachDownDto>>
            {
                new ExportData<MachDownDto> { Data = new MachDownDto()
                {
                    StopPeriodLink = 101,
                    ParentOpLink = 202,
                    AreaLink = 303,
                    StopReasonLink = 404,
                    ScheduledDown = 1,
                    PeriodStartDateTime = new DateTime(2025, 9, 2, 7, 0, 0),
                    StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                    LastEditDateTime = new DateTime(2025, 9, 2, 10, 0, 0),
                    ShiftID = "ShiftA",
                    PeriodEndDateTime = new DateTime(2025, 9, 2, 10, 30, 0),
                    EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),
                    ShiftLink = 505,
                    Description = "Desc001",
                    WorkOrderID = "WO12345",
                    ExternalFlag = "Y",
                    Remarks = "Sample remarks",
                    Uploaded = 1,
                    DeletedFlag = 0,
                    ArchiveFlag = 0,
                    ExportAddOrChangeIndicator = 1,
                    SlowRunningFlag = 0,
                    ReasonLink = 606,
                    ClassificationLink = 707,
                    SubClassLink = 808,
                    SectionLink = 909,
                    SectionPartLink = 1001,
                    ReasonNotAssignedFlag = 0,
                    MicroStopFlag = 1,
                    PrimaryID = "Primary001",
                    MachineID = "Machine001",
                    PlantId = "Plant01",
                    EntityId = "Entity01"
                } }
            };

            _machDownDaoMock.Setup(x => x.GetAllMachDownData(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("Desc001", result.First().Data.Description);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result.First().Data.StartDateTime);
            Assert.Equal(new DateTime(2025, 9, 2, 9, 30, 0), result.First().Data.EndDateTime);
            Assert.Equal("Primary001", result.First().Data.PrimaryID);
            Assert.Equal(101, result.First().Data.StopPeriodLink);
            Assert.Equal(202, result.First().Data.ParentOpLink);
            Assert.Equal(303, result.First().Data.AreaLink);
            Assert.Equal(404, result.First().Data.StopReasonLink);
            Assert.Equal((short)1, result.First().Data.ScheduledDown);
            Assert.Equal(new DateTime(2025, 9, 2, 7, 0, 0), result.First().Data.PeriodStartDateTime);
            Assert.Equal(new DateTime(2025, 9, 2, 10, 0, 0), result.First().Data.LastEditDateTime);
            Assert.Equal("ShiftA", result.First().Data.ShiftID);
            Assert.Equal(new DateTime(2025, 9, 2, 10, 30, 0), result.First().Data.PeriodEndDateTime);
            Assert.Equal(505, result.First().Data.ShiftLink);
            Assert.Equal("WO12345", result.First().Data.WorkOrderID);
            Assert.Equal("Y", result.First().Data.ExternalFlag);
            Assert.Equal("Sample remarks", result.First().Data.Remarks);
            Assert.Equal((short)1, result.First().Data.Uploaded);
            Assert.Equal(0, result.First().Data.DeletedFlag);
            Assert.Equal(0, result.First().Data.ArchiveFlag);
            Assert.Equal(1, result.First().Data.ExportAddOrChangeIndicator);
            Assert.Equal(0, result.First().Data.SlowRunningFlag);
            Assert.Equal(606, result.First().Data.ReasonLink);
            Assert.Equal(707, result.First().Data.ClassificationLink);
            Assert.Equal(808, result.First().Data.SubClassLink);
            Assert.Equal(909, result.First().Data.SectionLink);
            Assert.Equal(1001, result.First().Data.SectionPartLink);
            Assert.Equal(0, result.First().Data.ReasonNotAssignedFlag);
            Assert.Equal(1, result.First().Data.MicroStopFlag);
            Assert.Equal("Plant01", result.First().Data.PlantId);
            Assert.Equal("Entity01", result.First().Data.EntityId);
            Assert.Equal("Machine001", result.First().Data.MachineID);
            _machDownDaoMock.Verify(
                x => x.GetAllMachDownData(It.Is<string>(q => q.Contains("OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task GetBulkDataForExport_UsesOffsetAndReturnsMachines()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM machdown" }
            };

            var eventStatus = new EventListenerStatusDto { Pointer = 15 };
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<MachDownDto>>
            {
                new ExportData<MachDownDto> { Data = new MachDownDto(){ 
                    
                    StopPeriodLink = 101,
                    ParentOpLink = 202,
                    AreaLink = 303,
                    StopReasonLink = 404,
                    ScheduledDown = 1,
                    PeriodStartDateTime = new DateTime(2025, 9, 2, 7, 0, 0),
                    StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                    LastEditDateTime = new DateTime(2025, 9, 2, 10, 0, 0),
                    ShiftID = "ShiftA",
                    PeriodEndDateTime = new DateTime(2025, 9, 2, 10, 30, 0),
                    EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),
                    ShiftLink = 505,
                    Description = "Desc001",
                    WorkOrderID = "WO12345",
                    ExternalFlag = "Y",
                    Remarks = "Sample remarks",
                    Uploaded = 1,
                    DeletedFlag = 0,
                    ArchiveFlag = 0,
                    ExportAddOrChangeIndicator = 1,
                    SlowRunningFlag = 0,
                    ReasonLink = 606,
                    ClassificationLink = 707,
                    SubClassLink = 808,
                    SectionLink = 909,
                    SectionPartLink = 1001,
                    ReasonNotAssignedFlag = 0,
                    MicroStopFlag = 1,
                    PrimaryID = "Primary001",
                    MachineID = "BulkMachine001",
                    PlantId = "Plant01",
                    EntityId = "Entity01"
                    } }
            };

            _machDownDaoMock.Setup(x => x.GetAllMachDownData(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("Desc001", result.First().Data.Description);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result.First().Data.StartDateTime);
            Assert.Equal(new DateTime(2025, 9, 2, 9, 30, 0), result.First().Data.EndDateTime);
            Assert.Equal("Primary001", result.First().Data.PrimaryID);
            Assert.Equal(101, result.First().Data.StopPeriodLink);
            Assert.Equal(202, result.First().Data.ParentOpLink);
            Assert.Equal(303, result.First().Data.AreaLink);
            Assert.Equal(404, result.First().Data.StopReasonLink);
            Assert.Equal((short)1, result.First().Data.ScheduledDown);
            Assert.Equal(new DateTime(2025, 9, 2, 7, 0, 0), result.First().Data.PeriodStartDateTime);
            Assert.Equal(new DateTime(2025, 9, 2, 10, 0, 0), result.First().Data.LastEditDateTime);
            Assert.Equal("ShiftA", result.First().Data.ShiftID);
            Assert.Equal(new DateTime(2025, 9, 2, 10, 30, 0), result.First().Data.PeriodEndDateTime);
            Assert.Equal(505, result.First().Data.ShiftLink);
            Assert.Equal("WO12345", result.First().Data.WorkOrderID);
            Assert.Equal("Y", result.First().Data.ExternalFlag);
            Assert.Equal("Sample remarks", result.First().Data.Remarks);
            Assert.Equal((short)1, result.First().Data.Uploaded);
            Assert.Equal(0, result.First().Data.DeletedFlag);
            Assert.Equal(0, result.First().Data.ArchiveFlag);
            Assert.Equal(1, result.First().Data.ExportAddOrChangeIndicator);
            Assert.Equal(0, result.First().Data.SlowRunningFlag);
            Assert.Equal(606, result.First().Data.ReasonLink);
            Assert.Equal(707, result.First().Data.ClassificationLink);
            Assert.Equal(808, result.First().Data.SubClassLink);
            Assert.Equal(909, result.First().Data.SectionLink);
            Assert.Equal(1001, result.First().Data.SectionPartLink);
            Assert.Equal(0, result.First().Data.ReasonNotAssignedFlag);
            Assert.Equal(1, result.First().Data.MicroStopFlag);
            Assert.Equal("Plant01", result.First().Data.PlantId);
            Assert.Equal("Entity01", result.First().Data.EntityId);
            Assert.Equal("BulkMachine001", result.First().Data.MachineID);
            _machDownDaoMock.Verify(
                x => x.GetAllMachDownData(It.Is<string>(q => q.Contains("OFFSET 15 ROWS FETCH NEXT 5 ROWS ONLY"))),
                Times.Once);
        }
        
        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<MachDownDto>>
            {
                new ExportData<MachDownDto> { Data = new MachDownDto(){ 
                    
                    StopPeriodLink = 101,
                    ParentOpLink = 202,
                    AreaLink = 303,
                    StopReasonLink = 404,
                    ScheduledDown = 1,
                    PeriodStartDateTime = new DateTime(2025, 9, 2, 7, 0, 0),
                    StartDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                    LastEditDateTime = new DateTime(2025, 9, 2, 10, 0, 0),
                    ShiftID = "ShiftA",
                    PeriodEndDateTime = new DateTime(2025, 9, 2, 10, 30, 0),
                    EndDateTime = new DateTime(2025, 9, 2, 9, 30, 0),
                    ShiftLink = 505,
                    Description = "Desc001",
                    WorkOrderID = "WO12345",
                    ExternalFlag = "Y",
                    Remarks = "Sample remarks",
                    Uploaded = 1,
                    DeletedFlag = 0,
                    ArchiveFlag = 0,
                    ExportAddOrChangeIndicator = 1,
                    SlowRunningFlag = 0,
                    ReasonLink = 606,
                    ClassificationLink = 707,
                    SubClassLink = 808,
                    SectionLink = 909,
                    SectionPartLink = 1001,
                    ReasonNotAssignedFlag = 0,
                    MicroStopFlag = 1,
                    PrimaryID = "Primary001",
                    MachineID = "BulkMachine001",
                    PlantId = "Plant01",
                    EntityId = "Entity01"
                    } }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
