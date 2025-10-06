using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.exporthandler.Tests
{
    public class PlantExporterTests
    {
        private readonly Mock<IServiceScopeFactory> _serviceScopeFactoryMock;
        private readonly Mock<ILogger<ScheduleExporter>> _loggerMock;
        private readonly PlantExporter _plantExporter;

        public PlantExporterTests()
        {
            _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
            _loggerMock = new Mock<ILogger<ScheduleExporter>>();
            _plantExporter = new PlantExporter(_serviceScopeFactoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public void GetName_ReturnsCorrectValue()
        {
            // Act
            var result = _plantExporter.GetName();

            // Assert
            Assert.Equal("CreateOrUpdate_Plants", result);
        }

        [Fact]
        public void IsExporterType_ReturnsTrue_ForMatchingEventAndEntity()
        {
            // Arrange
            var dto = new EventListenerDto
            {
                EventName = "CreateOrUpdate",
                EntityName = "Plants"
            };

            // Act
            var result = _plantExporter.IsExporterType(dto);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsExporterType_ReturnsFalse_ForNonMatchingEventOrEntity()
        {
            // Arrange
            var dto = new EventListenerDto
            {
                EventName = "SomethingElse",
                EntityName = "Machines"
            };

            // Act
            var result = _plantExporter.IsExporterType(dto);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsRunning_Default_ReturnsFalse()
        {
            // Act
            var result = _plantExporter.IsRunning();

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task HandleEvent_WhenAlreadyRunning_ReturnsAlreadyRunningStatus()
        {
            // Arrange
            var dto = new EventListenerDto
            {
                EventName = "CreateOrUpdate",
                EntityName = "Plants"
            };

            // simulate already running
            var exporterField = typeof(PlantExporter).GetField("_IsRunning",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            exporterField.SetValue(_plantExporter, true);

            // Act
            var result = await _plantExporter.HandleEvent(dto);

            // Assert
            Assert.Equal(ExportStatusCodes.ALREADY_RUNNING, result);
        }

        [Fact]
        public async Task HandleEvent_WhenExceptionThrown_ReturnsCriticalError()
        {
            // Arrange
            var dto = new EventListenerDto
            {
                EventName = "CreateOrUpdate",
                EntityName = "Plants"
            };

            // mock IServiceScopeFactory to throw exception inside Exporter
            _serviceScopeFactoryMock.Setup(x => x.CreateScope())
                .Throws(new InvalidOperationException("Test exception"));

            // Act
            var result = await _plantExporter.HandleEvent(dto);

            // Assert
            Assert.Equal(ExportStatusCodes.CRITICAL_ERROR, result);
            _loggerMock.Verify(
                l => l.Log(
                    LogLevel.Critical,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.IsAny<Exception>(),
                    (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
                Times.Once);
        }
    }
}
