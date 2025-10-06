using corr.integration.intg.entity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.importhandler.Tests
{
    public class SalesOrderImporterTests
    {
        private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
        private readonly Mock<ILogger<SalesOrderImporter>> _loggerMock;
        private readonly SalesOrderImporter _importer;

        public SalesOrderImporterTests()
        {
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _loggerMock = new Mock<ILogger<SalesOrderImporter>>();
            _importer = new SalesOrderImporter(_scopeFactoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public void GetName_ShouldReturnInvoiceImporter()
        {
            // Act
            var name = _importer.GetName();

            // Assert
            Assert.Equal("SalesOrderImporter", name);
        }

        [Fact]
        public void IsImporterType_ShouldReturnTrue_WhenEntityAndEventMatch()
        {
            // Arrange
            var dto = new ImportEventHandlerDto
            {
                EntityName = "salesorder",
                EventName = "update"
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
                EventName = "update"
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
