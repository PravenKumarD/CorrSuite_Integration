using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using Moq;

namespace corr.integration.core.handler.Tests
{
    public class PlantExportDataHandlerTests
    {
        private readonly Mock<IPlantDao> _plantDaoMock;
        private readonly Mock<IPlantRepo> _plantRepoMock;
        private readonly PlantExportDataHandler _handler;

        public PlantExportDataHandlerTests()
        {
            _plantDaoMock = new Mock<IPlantDao>();
            _plantRepoMock = new Mock<IPlantRepo>();
            _handler = new PlantExportDataHandler(_plantDaoMock.Object, _plantRepoMock.Object);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsPlants()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Plants" }
            };

            var eventStatus = new EventListenerStatusDto();
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<PlantDto>>
            {
                new ExportData<PlantDto> { Data = new PlantDto { PlantLink = 1, PlantName = "Test Plant", MetricIndicator = "testMetric", PlantId = "1", BPDefShipCostPerEquivalentArea = 20, BPOverheadCostPerArea = 30, DataInt2302 = 0, EntityId = "3" } }
            };

            _plantDaoMock.Setup(x => x.GetAllPlants(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal(1, result.First().Data.PlantLink);
            Assert.Equal("Test Plant", result.First().Data.PlantName);
            Assert.Equal("testMetric", result.First().Data.MetricIndicator);
            Assert.Equal("1", result.First().Data.PlantId);
            Assert.Equal(30, result.First().Data.BPOverheadCostPerArea);
            Assert.Equal(20, result.First().Data.BPDefShipCostPerEquivalentArea);
            Assert.Equal(0, result.First().Data.DataInt2302);
            Assert.Equal("3", result.First().Data.EntityId);
            
            _plantDaoMock.Verify(x => x.GetAllPlants(It.Is<string>(q => q.Contains("FETCH NEXT 10 ROWS ONLY"))), Times.Once);
        }

        [Fact]
        public async Task ProcessPostExport_CallsRepoAndReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<PlantDto>>
            {
                new ExportData<PlantDto> { Data = new PlantDto { PlantLink = 1, PlantName = "Updated Plant", MetricIndicator = "testMetric", PlantId = "1", BPDefShipCostPerEquivalentArea = 20, BPOverheadCostPerArea = 30, DataInt2302 = 0, EntityId = "3" } }
            };

            _plantRepoMock.Setup(r => r.UpdatePlantAsync(It.IsAny<List<PlantDto>>()))
                .ReturnsAsync(data.Select(d => d.Data).ToList());

            // Act
            var result = await _handler.ProcessPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
            _plantRepoMock.Verify(r => r.UpdatePlantAsync(It.Is<List<PlantDto>>(l => l.Count == 1 && l[0].PlantLink == 1)), Times.Once);
        }

        [Fact]
        public async Task GetBulkDataForExport_UsesOffsetAndReturnsPlants()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Plants" }
            };

            var eventStatus = new EventListenerStatusDto { Pointer = 20 };
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<PlantDto>>
            {
                new ExportData<PlantDto> { Data = new PlantDto { PlantLink = 1, PlantName = "Bulk Plant", MetricIndicator = "testMetric", PlantId = "1", BPDefShipCostPerEquivalentArea = 20, BPOverheadCostPerArea = 30, DataInt2302 = 0, EntityId = "3" } }
            };

            _plantDaoMock.Setup(x => x.GetAllPlants(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("Bulk Plant", result.First().Data.PlantName);
            Assert.Equal(1, result.First().Data.PlantLink);
            Assert.Equal("testMetric", result.First().Data.MetricIndicator);
            Assert.Equal("1", result.First().Data.PlantId);
            Assert.Equal(30, result.First().Data.BPOverheadCostPerArea);
            Assert.Equal(20, result.First().Data.BPDefShipCostPerEquivalentArea);
            Assert.Equal(0, result.First().Data.DataInt2302);
            Assert.Equal("3", result.First().Data.EntityId);
            _plantDaoMock.Verify(x => x.GetAllPlants(It.Is<string>(q => q.Contains("OFFSET 20 ROWS FETCH NEXT 5 ROWS ONLY"))), Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<PlantDto>> { 
                new ExportData<PlantDto> { Data = new PlantDto { PlantLink = 1, PlantName = "Bulk Plant", MetricIndicator = "testMetric", PlantId = "1", BPDefShipCostPerEquivalentArea = 20, BPOverheadCostPerArea = 30, DataInt2302 = 0, EntityId = "3" } }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
