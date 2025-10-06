using AutoMapper;
using corr.integration.core.handler;
using corr.integration.domain;
using Microsoft.VisualStudio.CodeCoverage;
using Moq;

namespace corr.integration.core.tests.handler
{
    public class MachineShiftGroupingServiceTests
    {
        private readonly Mock<IMapper> _mapperMock;
        private readonly MachineShiftGroupingService _service;

        public MachineShiftGroupingServiceTests()
        {
            _mapperMock = new Mock<IMapper>();
            _service = new MachineShiftGroupingService(_mapperMock.Object);
        }

        [Fact]
        public void GroupAndMap_ShouldGroupByMachineAndPlant_AndReturnExportData()
        {
            // Arrange
            var rawData = new List<AreaShiftDto>
            {
                new AreaShiftDto
                {
                    ShiftLink = 101,
                    AreaLink = 201,
                    ShiftNumber = 1,
                    ShiftID = "SHIFT-001",
                    MachineID = "M1",
                    IsActive = true,
                    StartDateTime = new DateTime(2025, 09, 10, 06, 00, 00),
                    EndDateTime = new DateTime(2025, 09, 10, 14, 00, 00),
                    StartDate = new TimeSpan(6, 0, 0),
                    EndDate = new TimeSpan(14, 0, 0),
                    ActiveShift = 1,
                    CrewID = "C1",
                    CrewSize = 5,
                    MessageReviewed = 1,
                    Messages = "All machines running fine",
                    ShiftDetailDesc = "Morning Shift",
                    ShiftDesc = "Shift A",
                    ProductionDay = 1,
                    DownReasonLink = null,
                    DeletedFlag = 0,
                    ArchiveFlag = 0,
                    CrewLink = 1001,
                    ControllerShiftProcessedFlag = 1,
                    ShiftSummarizedFlag = 0,
                    CorrugatorShiftID = "CORR-S1",
                    CorrugatorTeamID = "TEAM-A",
                    PrimaryID = "PRIM-001",
                    Description = "Regular morning shift operations",
                    PlantId = "P1"
                },
                new AreaShiftDto
                {
                    ShiftLink = 102,
                    AreaLink = 202,
                    ShiftNumber = 2,
                    ShiftID = "SHIFT-002",
                    MachineID = "M1",
                    IsActive = false,
                    StartDateTime = new DateTime(2025, 09, 10, 14, 00, 00),
                    EndDateTime = new DateTime(2025, 09, 10, 22, 00, 00),
                    StartDate = new TimeSpan(14, 0, 0),
                    EndDate = new TimeSpan(22, 0, 0),
                    ActiveShift = 0,
                    CrewID = "C2",
                    CrewSize = 4,
                    MessageReviewed = 0,
                    Messages = "Minor downtime reported",
                    ShiftDetailDesc = "Afternoon Shift",
                    ShiftDesc = "Shift A",
                    ProductionDay = 1,
                    DownReasonLink = 3001,
                    DeletedFlag = 0,
                    ArchiveFlag = 0,
                    CrewLink = 1002,
                    ControllerShiftProcessedFlag = 0,
                    ShiftSummarizedFlag = 1,
                    CorrugatorShiftID = "CORR-S2",
                    CorrugatorTeamID = "TEAM-B",
                    PrimaryID = "PRIM-002",
                    Description = "Afternoon shift with partial downtime",
                    PlantId = "P1"
                },
                new AreaShiftDto
                {
                    ShiftLink = 103,
                    AreaLink = 203,
                    ShiftNumber = 3,
                    ShiftID = "SHIFT-003",
                    MachineID = "M2",
                    IsActive = true,
                    StartDateTime = new DateTime(2025, 09, 10, 22, 00, 00),
                    EndDateTime = new DateTime(2025, 09, 11, 06, 00, 00),
                    StartDate = new TimeSpan(22, 0, 0),
                    EndDate = new TimeSpan(6, 0, 0),
                    ActiveShift = 1,
                    CrewID = "C3",
                    CrewSize = 6,
                    MessageReviewed = 1,
                    Messages = "Night shift running smoothly",
                    ShiftDetailDesc = "Night Shift",
                    ShiftDesc = "Shift B",
                    ProductionDay = 2,
                    DownReasonLink = null,
                    DeletedFlag = 0,
                    ArchiveFlag = 1,
                    CrewLink = 1003,
                    ControllerShiftProcessedFlag = 1,
                    ShiftSummarizedFlag = 1,
                    CorrugatorShiftID = "CORR-S3",
                    CorrugatorTeamID = "TEAM-C",
                    PrimaryID = "PRIM-003",
                    Description = "Night shift with continuous operation",
                    PlantId = "P1"
                }
            };
            
            
            _mapperMock
                .Setup(m => m.Map<List<MachineShiftDataDto>>(It.IsAny<List<AreaShiftDto>>()))
                .Returns<List<AreaShiftDto>>(src => src.Select(s => new MachineShiftDataDto
                {
                    CrewID = s.CrewID,
                    ShiftDetailDesc = s.ShiftDetailDesc,
                    DeletedFlag = s.DeletedFlag,
                    Description = s.Description,
                    ControllerShiftProcessedFlag = s.ControllerShiftProcessedFlag,
                    DownReasonLink = s.DownReasonLink,
                    ShiftID = s.ShiftID,
                    ShiftLink = s.ShiftLink,
                    CorrugatorShiftID = s.CorrugatorShiftID,
                    ShiftNumber = s.ShiftNumber,
                    ShiftSummarizedFlag = s.ShiftSummarizedFlag,
                    StartDate = s.StartDate,
                    StartDateTime = s.StartDateTime,
                    EndDate = s.EndDate,
                    EndDateTime = s.EndDateTime,
                    CorrugatorTeamID = s.CorrugatorTeamID,
                    CrewLink = s.CrewLink,
                    PrimaryID = s.PrimaryID,
                    ProductionDay = s.ProductionDay,
                    ActiveShift = s.ActiveShift,
                    ArchiveFlag = s.ArchiveFlag,
                    AreaLink = s.AreaLink,
                    CrewSize = s.CrewSize,
                    IsActive = s.IsActive,
                    MessageReviewed = s.MessageReviewed,
                    Messages = s.Messages
                }).ToList());

            // Act
            var result = _service.GroupAndMap(rawData);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count); // Two groups: (M1,P1) and (M2,P1)

            var firstGroup = result.First().Data;
            Assert.Equal("M1", firstGroup.MachineID);
            Assert.Equal("P1", firstGroup.PlantId);
            Assert.Equal("Shift A", firstGroup.ShiftDesc);
            Assert.NotEmpty(firstGroup.ShiftDetail);
            Assert.Equal("SHIFT-001", firstGroup.ShiftDetail[0].ShiftID);
            Assert.Equal(new TimeSpan(6, 0, 0), firstGroup.ShiftDetail[0].StartDate);
            Assert.Equal(new DateTime(2025, 09, 10, 06, 00, 00), firstGroup.ShiftDetail[0].StartDateTime);
            Assert.Equal(new TimeSpan(14, 0, 0), firstGroup.ShiftDetail[0].EndDate);
            Assert.Equal(new DateTime(2025, 09, 10, 14, 00, 00), firstGroup.ShiftDetail[0].EndDateTime);
            Assert.Equal("Morning Shift", firstGroup.ShiftDetail[0].ShiftDetailDesc);
            Assert.Equal(true, firstGroup.ShiftDetail[0].IsActive);
            Assert.Equal("SHIFT-002", firstGroup.ShiftDetail[1].ShiftID);
            Assert.Equal(new TimeSpan(14, 0, 0), firstGroup.ShiftDetail[1].StartDate);
            Assert.Equal(new DateTime(2025, 09, 10, 14, 00, 00), firstGroup.ShiftDetail[1].StartDateTime);
            Assert.Equal(new TimeSpan(22, 0, 0), firstGroup.ShiftDetail[1].EndDate);
            Assert.Equal(new DateTime(2025, 09, 10, 22, 00, 00), firstGroup.ShiftDetail[1].EndDateTime);
            Assert.Equal("Afternoon Shift", firstGroup.ShiftDetail[1].ShiftDetailDesc);
            Assert.Equal(false, firstGroup.ShiftDetail[1].IsActive);
            

            var secondGroup = result.Last().Data;
            Assert.Equal("M2", secondGroup.MachineID);
            Assert.Equal("P1", secondGroup.PlantId);
            Assert.Equal("Shift B", secondGroup.ShiftDesc);
            Assert.NotEmpty(secondGroup.ShiftDetail);
            Assert.Equal("SHIFT-003", secondGroup.ShiftDetail[0].ShiftID);
            Assert.Equal(new TimeSpan(22, 0, 0), secondGroup.ShiftDetail[0].StartDate);
            Assert.Equal(new DateTime(2025, 09, 10, 22, 00, 00), secondGroup.ShiftDetail[0].StartDateTime);
            Assert.Equal(new TimeSpan(6, 0, 0), secondGroup.ShiftDetail[0].EndDate);
            Assert.Equal(new DateTime(2025, 09, 11, 06, 00, 00), secondGroup.ShiftDetail[0].EndDateTime);
            Assert.Equal("Night Shift", secondGroup.ShiftDetail[0].ShiftDetailDesc);
            Assert.Equal(true, secondGroup.ShiftDetail[0].IsActive);

            // Verify Extra dictionary is populated
            Assert.All(result, r => Assert.True(r.Extra.ContainsKey("Key")));
        }

        [Fact]
        public void GroupAndMap_ShouldReturnEmptyList_WhenNoRawData()
        {
            // Arrange
            var rawData = new List<AreaShiftDto>();

            _mapperMock
                .Setup(m => m.Map<List<MachineShiftDataDto>>(It.IsAny<List<AreaShiftDto>>()))
                .Returns(new List<MachineShiftDataDto>());

            // Act
            var result = _service.GroupAndMap(rawData);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
