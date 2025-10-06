using corr.integration.exporthandler;
using corr.integration.handler.factory;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using System.Reflection;


namespace corr.integration.background.service.Tests
{
    public class CorrDataScannerTests
    {
        private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
        private readonly Mock<IServiceScope> _scopeMock;
        private readonly Mock<IServiceProvider> _providerMock;
        private readonly Mock<IEventListenerHandler> _eventListenerHandlerMock;
        private readonly CorrDataScanner _scanner;

        public CorrDataScannerTests()
        {
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _scopeMock = new Mock<IServiceScope>();
            _providerMock = new Mock<IServiceProvider>();
            _eventListenerHandlerMock = new Mock<IEventListenerHandler>();

            // Setup DI
            _scopeFactoryMock.Setup(f => f.CreateScope()).Returns(_scopeMock.Object);
            _scopeMock.Setup(s => s.ServiceProvider).Returns(_providerMock.Object);

            // Register mocks in DI
            _providerMock
                .Setup(p => p.GetService(typeof(IEventListenerHandler)))
                .Returns(_eventListenerHandlerMock.Object);

            _providerMock
                .Setup(p => p.GetService(typeof(FakeEventHandler)))
                .Returns(new FakeEventHandler());

            // Patch ExportHandlerFactory to only return FakeEventHandler
            var field = typeof(ExportHandlerFactory)
                .GetField("exporthandlers", BindingFlags.NonPublic | BindingFlags.Instance);

            var exporters = (List<Type>)field.GetValue(ExportHandlerFactory.Instance);
            exporters.Clear();
            exporters.Add(typeof(FakeEventHandler));

            // Create scanner with mocked logger
            var logger = new Mock<ILogger<CorrDataScanner>>();
            _scanner = new CorrDataScanner(_scopeFactoryMock.Object, logger.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldInitializeScheduler_WhenFirstRun()
        {
            // Arrange
            _eventListenerHandlerMock
                .Setup(x => x.GetEventListenerAsync())
                .ReturnsAsync(new List<EventListenerDto>
                {
                    new EventListenerDto
                    {
                        GroupName = "Group1",
                        EventName = "Event1",
                        EntityName = "Entity1",
                        Frequency = "0/5 * * * * ?" // valid cron
                    }
                });

            using var cts = new CancellationTokenSource();
            cts.CancelAfter(20000);

            // Act
            await _scanner.StartAsync(cts.Token);

            // Assert
            _eventListenerHandlerMock.Verify(x => x.GetEventListenerAsync(), Times.AtLeastOnce);
        }
        
        [Fact]
        public async Task ExecuteAsync_ShouldStop_WhenCancellationRequestedImmediately()
        {
            using var cts = new CancellationTokenSource();
            cts.Cancel(); // cancel immediately

            // Act
            await _scanner.StartAsync(cts.Token);

            // Assert
            _eventListenerHandlerMock.Verify(x => x.GetEventListenerAsync(), Times.Never);
        }

        // Fake IEventHandler so ExportHandlerFactory can resolve something
        private class FakeEventHandler : IEventHandler
        {
            public Task<int> HandleEvent(EventListenerDto eventListener) => Task.FromResult(0);
            public bool IsExporterType(EventListenerDto eventListener) => true;
            public bool IsRunning() => false;
            public string GetName() => "FakeExporter";
        }
    }
}
