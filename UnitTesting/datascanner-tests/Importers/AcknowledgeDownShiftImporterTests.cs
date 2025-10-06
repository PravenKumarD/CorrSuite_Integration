using corr.integration.intg.entity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.importhandler.Tests
{
    public class AcknowledgeDownShiftImporterTests
    {
        private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
        private readonly Mock<ILogger<AcknowledgeDownShiftImporter>> _loggerMock;
        private readonly AcknowledgeDownShiftImporter _importer;

        public AcknowledgeDownShiftImporterTests()
        {
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _loggerMock = new Mock<ILogger<AcknowledgeDownShiftImporter>>();
            _importer = new AcknowledgeDownShiftImporter(_scopeFactoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public void GetName_ShouldReturnInvoiceImporter()
        {
            // Act
            var name = _importer.GetName();

            // Assert
            Assert.Equal("AcknowledgeDownShiftImporter", name);
        }

        [Fact]
        public void IsImporterType_ShouldReturnTrue_WhenEntityAndEventMatch()
        {
            // Arrange
            var dto = new ImportEventHandlerDto
            {
                EntityName = "Downshift",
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
                EntityName = "order",
                EventName = "acknowledge"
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
