using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using Moq;

namespace corr.integration.core.handler.Tests
{
    public class WasteCodeExportDataHandlerTests
    {
        private readonly Mock<IWasteCodeDao> _wasteCodeDaoMock;
        private readonly Mock<IWasteCodeRepo> _wasteCodeRepoMock;
        private readonly WasteCodeExportDataHandler _handler;

        public WasteCodeExportDataHandlerTests()
        {
            _wasteCodeDaoMock = new Mock<IWasteCodeDao>();
            _wasteCodeRepoMock = new Mock<IWasteCodeRepo>();
            _handler = new WasteCodeExportDataHandler(_wasteCodeDaoMock.Object, _wasteCodeRepoMock.Object);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsWasteCodes()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM WastReas" }
            };

            var eventStatus = new EventListenerStatusDto();
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<WastReasDto>>
            {
                new ExportData<WastReasDto> { Data = new WastReasDto { WasteReasonLink = 1, WasteReasonCode = "Test Code" , PlantLink = 1, PlantId = "testPlantId", IsActive = true, ArchiveFlag = 0,
                DeletedFlag = 0, Code = "testCode", CodeDesc = "testCodeDesc", DataInt2301 = 0, EntityId = "testEntityId", HelpText = "testHelpText", WasteAreaLocationFlag = 0, WasteCategory = 2} }
            };

            _wasteCodeDaoMock.Setup(x => x.GetAllWasteCodes(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("Test Code", result.First().Data.WasteReasonCode);
            Assert.Equal(1, result.First().Data.WasteReasonLink);
            Assert.Equal("Test Code", result.First().Data.WasteReasonCode);
            Assert.Equal(1, result.First().Data.PlantLink);
            Assert.Equal("testPlantId", result.First().Data.PlantId);
            Assert.True(result.First().Data.IsActive);
            Assert.Equal(0, result.First().Data.ArchiveFlag);
            Assert.Equal(0, result.First().Data.DeletedFlag);
            Assert.Equal("testCode", result.First().Data.Code);
            Assert.Equal("testCodeDesc", result.First().Data.CodeDesc);
            Assert.Equal(0, result.First().Data.DataInt2301);
            Assert.Equal("testEntityId", result.First().Data.EntityId);
            Assert.Equal("testHelpText", result.First().Data.HelpText);
            Assert.Equal(0, result.First().Data.WasteAreaLocationFlag);
            Assert.Equal(2, result.First().Data.WasteCategory);
            _wasteCodeDaoMock.Verify(
                x => x.GetAllWasteCodes(It.Is<string>(q => q.Contains("OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task GetBulkDataForExport_UsesOffsetAndReturnsWasteCodes()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM WastReas" }
            };

            var eventStatus = new EventListenerStatusDto { Pointer = 15 };
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<WastReasDto>>
            {
                new ExportData<WastReasDto> { Data = new WastReasDto { WasteReasonLink = 1, WasteReasonCode = "Bulk Code" , PlantLink = 1, PlantId = "testPlantId", IsActive = true, ArchiveFlag = 0,
                DeletedFlag = 0, Code = "testCode", CodeDesc = "testCodeDesc", DataInt2301 = 0, EntityId = "testEntityId", HelpText = "testHelpText", WasteAreaLocationFlag = 0, WasteCategory = 2} }
            };

            _wasteCodeDaoMock.Setup(x => x.GetAllWasteCodes(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("Bulk Code", result.First().Data.WasteReasonCode);
            Assert.Equal(1, result.First().Data.WasteReasonLink);
            Assert.Equal(1, result.First().Data.PlantLink);
            Assert.Equal("testPlantId", result.First().Data.PlantId);
            Assert.True(result.First().Data.IsActive);
            Assert.Equal(0, result.First().Data.ArchiveFlag);
            Assert.Equal(0, result.First().Data.DeletedFlag);
            Assert.Equal("testCode", result.First().Data.Code);
            Assert.Equal("testCodeDesc", result.First().Data.CodeDesc);
            Assert.Equal(0, result.First().Data.DataInt2301);
            Assert.Equal("testEntityId", result.First().Data.EntityId);
            Assert.Equal("testHelpText", result.First().Data.HelpText);
            Assert.Equal(0, result.First().Data.WasteAreaLocationFlag);
            Assert.Equal(2, result.First().Data.WasteCategory);
            _wasteCodeDaoMock.Verify(
                x => x.GetAllWasteCodes(It.Is<string>(q => q.Contains("OFFSET 15 ROWS FETCH NEXT 5 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task ProcessPostExport_CallsRepoAndReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<WastReasDto>>
            {
                new ExportData<WastReasDto> { Data = new WastReasDto { WasteReasonLink = 1, WasteReasonCode = "Bulk Code" , PlantLink = 1, PlantId = "testPlantId", IsActive = true, ArchiveFlag = 0,
                DeletedFlag = 0, Code = "testCode", CodeDesc = "testCodeDesc", DataInt2301 = 0, EntityId = "testEntityId", HelpText = "testHelpText", WasteAreaLocationFlag = 0, WasteCategory = 2} }
            };

            _wasteCodeRepoMock.Setup(r => r.UpdateWasteCodeAsync(It.IsAny<List<WastReasDto>>()))
                .ReturnsAsync(data.Select(d => d.Data).ToList());

            // Act
            var result = await _handler.ProcessPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
            _wasteCodeRepoMock.Verify(
                r => r.UpdateWasteCodeAsync(It.Is<List<WastReasDto>>(l => l.Count == 1 && l[0].WasteReasonLink == 1)),
                Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<WastReasDto>>
            {
                new ExportData<WastReasDto> { Data = new WastReasDto { WasteReasonLink = 1, WasteReasonCode = "Bulk Code" , PlantLink = 1, PlantId = "testPlantId", IsActive = true, ArchiveFlag = 0,
                DeletedFlag = 0, Code = "testCode", CodeDesc = "testCodeDesc", DataInt2301 = 0, EntityId = "testEntityId", HelpText = "testHelpText", WasteAreaLocationFlag = 0, WasteCategory = 2} }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
