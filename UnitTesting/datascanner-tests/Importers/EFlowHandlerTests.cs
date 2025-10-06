using corr.integration.background.service;
using corr.integration.importhandler;
using corr.integration.intg.entity;
using corr.integration.metrics.counters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.tests.importhandler
{
    public class EFlowHandlerTests
    {
        private readonly Mock<ILogger<CorrImportDataScanner>> _loggerMock;
        private readonly Mock<ICommonMetricService> _metricServiceMock;
        private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
        private readonly Uri _testUri;

        public EFlowHandlerTests()
        {
            _loggerMock = new Mock<ILogger<CorrImportDataScanner>>();
            _metricServiceMock = new Mock<ICommonMetricService>();
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _testUri = new Uri("http://localhost:8080");
        }

        private EFlowHandler CreateHandler(
            List<(ImportEventListenerDto, List<(IImportEventHandler, ImportEventHandlerDto)>)>? handlers = null,
            int retryCount = 4)
        {
            return new EFlowHandler(
                _testUri,
                "TestApp",
                handlers ?? new List<(ImportEventListenerDto, List<(IImportEventHandler, ImportEventHandlerDto)>)>(),
                _metricServiceMock.Object,
                _scopeFactoryMock.Object,
                _loggerMock.Object,
                retryCount);
        }

        [Fact]
        public void Constructor_SetsDefaultRetry_WhenZeroPassed()
        {
            var handler = CreateHandler(retryCount: 0);

            // Reflection to check private RetryCount field
            var retryField = typeof(EFlowHandler).GetField("RetryCount",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var value = (int)retryField!.GetValue(handler)!;
            Assert.Equal(4, value);
        }

        [Fact]
        public void IsEflowAvailable_ReturnsFalse_OnException()
        {
            // Pass an invalid URI to force failure
            var result = EFlowHandler.IsEflowAvailable(new Uri("http://invalid:1234"));
            Assert.False(result);
        }

        [Fact]
        public void SetUri_ChangesEflowUri()
        {
            var handler = CreateHandler();
            var newUri = new Uri("http://127.0.0.1:9090");

            handler.SetUri(newUri);

            var uriField = typeof(EFlowHandler).GetField("eFlowUri",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var value = (Uri)uriField!.GetValue(handler)!;
            Assert.Equal(newUri, value);
        }

        [Fact]
        public void AnyErrors_ReturnsFalse_WhenConsumersAreRunning()
        {
            var handler = CreateHandler();

            var consumersField = typeof(EFlowHandler).GetField("messageConsumers",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var fakeConsumer = new Mock<IImportEventHandler>();
            fakeConsumer.Setup(x => x.IsStopped()).Returns(false);

            consumersField!.SetValue(handler, new List<IImportEventHandler> { fakeConsumer.Object });

            Assert.False(handler.AnyErrors());
        }

        [Fact]
        public void AnyErrors_ReturnsTrue_WhenConsumersStopped()
        {
            var handler = CreateHandler();

            var consumersField = typeof(EFlowHandler).GetField("messageConsumers",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var fakeConsumer = new Mock<IImportEventHandler>();
            fakeConsumer.Setup(x => x.IsStopped()).Returns(true);

            consumersField!.SetValue(handler, new List<IImportEventHandler> { fakeConsumer.Object });

            Assert.True(handler.AnyErrors());
        }

        [Fact]
        public void DisconnectAll_ResetsConsumers()
        {
            var handler = CreateHandler();

            var consumersField = typeof(EFlowHandler).GetField("messageConsumers",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var fakeConsumer = new Mock<IImportEventHandler>();
            fakeConsumer.Setup(x => x.IsStopped()).Returns(true);

            consumersField!.SetValue(handler, new List<IImportEventHandler> { fakeConsumer.Object });

            var result = handler.DisconnectAll();

            fakeConsumer.Verify(x => x.ResetStatus(false), Times.Once);
            Assert.True(result);
        }
    }
}
