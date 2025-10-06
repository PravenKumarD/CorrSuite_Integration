using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.importhandler;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace corr.integration.tests.importhandler
{
    public class ImporterTests
    {
        private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
        private readonly Mock<IServiceScope> _scopeMock;
        private readonly Mock<IServiceProvider> _serviceProviderMock;

        private readonly Mock<IImportEventListenerHandler> _eventListenerHandlerMock;
        private readonly Mock<IImportDataHandler<IPlantEntity>> _dataHandlerMock;

        private readonly ImportEventListenerDto _eventListener;
        private readonly ImportEventHandlerDto _handlerDto;
        private readonly eFlowMessage _message;

        public ImporterTests()
        {
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _scopeMock = new Mock<IServiceScope>();
            _serviceProviderMock = new Mock<IServiceProvider>();

            _eventListenerHandlerMock = new Mock<IImportEventListenerHandler>();
            _dataHandlerMock = new Mock<IImportDataHandler<IPlantEntity>>();

            _eventListener = new ImportEventListenerDto { Id = 1, Name = "TestListener" };
            _handlerDto = new ImportEventHandlerDto { Id = 99, TopicName = "TestTopic" };
            _message = new eFlowMessage { BODID = "123", CorrelationId = "corr-1", Payload = "{}" };

            // Setup scope
            _scopeFactoryMock.Setup(x => x.CreateScope()).Returns(_scopeMock.Object);
            _scopeMock.Setup(x => x.ServiceProvider).Returns(_serviceProviderMock.Object);

            // FIXED: Mock underlying GetService instead of extension method
            _serviceProviderMock
                .Setup(x => x.GetService(typeof(IImportEventListenerHandler)))
                .Returns(_eventListenerHandlerMock.Object);
        }

        private Importer<IPlantEntity> CreateImporter() => new Importer<IPlantEntity>(_scopeFactoryMock.Object);

        [Fact]
        public async Task HandleEvent_ReturnsFailed_WhenHandlerMissing()
        {
            // Arrange - no handler registered
            _serviceProviderMock.Setup(x => x.GetService(typeof(IImportDataHandler<IPlantEntity>)))
                .Returns(null);

            var importer = CreateImporter();

            // Act
            var result = await importer.HandleEvent(_eventListener, _handlerDto, _message,
                Mock.Of<IImportEventHandler>(), typeof(IImportDataHandler<IPlantEntity>));

            // Assert
            Assert.Equal(ImportIntegrationMessageStatus.FailedToProcess, result.status);
            Assert.Contains("ResponsePayload", result.Extra.Keys);
        }

        [Fact]
        public async Task HandleEvent_UpdatesEventListener_OnProcessed()
        {
            // Arrange - handler returns success
            var retVal = new ImportRetValue
            {
                status = ImportIntegrationMessageStatus.Processed
            };

            _dataHandlerMock.Setup(x => x.ImportData(_eventListener, _handlerDto, _message))
                .ReturnsAsync(retVal);

            _serviceProviderMock.Setup(x => x.GetService(typeof(IImportDataHandler<IPlantEntity>)))
                .Returns(_dataHandlerMock.Object);

            var importer = CreateImporter();

            // Act
            var result = await importer.HandleEvent(_eventListener, _handlerDto, _message,
                Mock.Of<IImportEventHandler>(), typeof(IImportDataHandler<IPlantEntity>));

            // Assert
            Assert.Equal(ImportIntegrationMessageStatus.Processed, result.status);
            Assert.Equal(ExportStatusCodes.SUCCESS, _eventListener.LastScanStatus);

            _eventListenerHandlerMock.Verify(x => x.UpdateEventListener(_eventListener), Times.Once);
        }

        [Fact]
        public async Task HandleEvent_SetsUnknownError_WhenNoPayload()
        {
            // Arrange - failed without payload
            var retVal = new ImportRetValue
            {
                status = ImportIntegrationMessageStatus.FailedToProcess
            };

            _dataHandlerMock.Setup(x => x.ImportData(_eventListener, _handlerDto, _message))
                .ReturnsAsync(retVal);

            _serviceProviderMock.Setup(x => x.GetService(typeof(IImportDataHandler<IPlantEntity>)))
                .Returns(_dataHandlerMock.Object);

            var importer = CreateImporter();

            // Act
            var result = await importer.HandleEvent(_eventListener, _handlerDto, _message,
                Mock.Of<IImportEventHandler>(), typeof(IImportDataHandler<IPlantEntity>));

            // Assert
            Assert.Equal("Unknown error. Check logs for details.", _eventListener.ErrorMsg);
            Assert.Equal(ExportStatusCodes.ERROR, _eventListener.LastScanStatus);
        }
    }
}
