using corr.integration.intg.entity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.importhandler.Tests
{
    public class AcknowledgeScheduleImporterTests
    {
        private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
        private readonly Mock<ILogger<AcknowledgeScheduleImporter>> _loggerMock;
        private readonly AcknowledgeScheduleImporter _importer;

        public AcknowledgeScheduleImporterTests()
        {
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _loggerMock = new Mock<ILogger<AcknowledgeScheduleImporter>>();
            _importer = new AcknowledgeScheduleImporter(_scopeFactoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public void GetName_ShouldReturnInvoiceImporter()
        {
            // Act
            var name = _importer.GetName();

            // Assert
            Assert.Equal("AcknowledgeScheduleImporter", name);
        }

        [Fact]
        public void IsImporterType_ShouldReturnTrue_WhenEntityAndEventMatch()
        {
            // Arrange
            var dto = new ImportEventHandlerDto
            {
                EntityName = "Schedule",
                EventName = "Acknowledge"
            };

            // Act
            var result = _importer.IsImporterType(dto);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsImporterType_ShouldReturnFalse_WhenEntityOrEventMismatch()
        {
            // Arrange
            var dto = new ImportEventHandlerDto
            {
                EntityName = "field",
                EventName = "Acknowledge"
            };

            // Act
            var result = _importer.IsImporterType(dto);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsStopped_ShouldReturnTrue_WhenStatusIsFalse()
        {
            // Arrange
            _importer.ResetStatus(false);

            // Act
            var result = _importer.IsStopped();

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsStopped_ShouldReturnFalse_WhenStatusIsTrue()
        {
            // Arrange
            _importer.ResetStatus(true);

            // Act
            var result = _importer.IsStopped();

            // Assert
            Assert.False(result);
        }

    }
}
