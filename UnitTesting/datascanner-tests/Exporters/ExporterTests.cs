using corr.integration.common;
using corr.integration.common.interceptor;
using corr.integration.common.model;
using corr.integration.core.handler;
using corr.integration.core.intgrepo;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using corr.integration.metrics.counters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.exporthandler.Tests
{
    public class ExporterTests
    {
        private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
        private readonly Mock<IServiceScope> _scopeMock;
        private readonly Mock<IServiceProvider> _serviceProviderMock;
        private readonly Mock<IEventListenerHandler> _eventListenerHandlerMock;
        private readonly Mock<ICommonMetricService> _metricServiceMock;
        private readonly Mock<IIntegrationMessageHandler> _intgMsgHandlerMock;
        private readonly Mock<IAutomator<UsersDto>> _automatorMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly Mock<IConfigurationSection> _sectionMock;
        private readonly Mock<ITopicMapHandler> _topicMapHandlerMock;
        private readonly Mock<IImportMessageRepo> _importMessageRepoMock;
        private readonly Mock<IImportAcknowledgeHandlerContextAccessor> _contextAccessorMock;
        private readonly Mock<IExportDataHandler<UsersDto>> _exportHandlerMock;
        private readonly Mock<IEventHandler> _eventHandlerMock;
        private readonly Mock<ILogger<ScheduleExporter>> _loggerMock;

        private readonly Exporter<UsersDto> _sut;

        

        public ExporterTests()
        {
             _scopeFactoryMock = new Mock<IServiceScopeFactory>();
    _scopeMock = new Mock<IServiceScope>();
    _serviceProviderMock = new Mock<IServiceProvider>();
            _configurationMock = new Mock<IConfiguration>();
            _sectionMock = new Mock<IConfigurationSection>();
            
            _eventListenerHandlerMock = new Mock<IEventListenerHandler>();
    _metricServiceMock = new Mock<ICommonMetricService>();
    _intgMsgHandlerMock = new Mock<IIntegrationMessageHandler>();
    _automatorMock = new Mock<IAutomator<UsersDto>>();
    _topicMapHandlerMock = new Mock<ITopicMapHandler>();
    _importMessageRepoMock = new Mock<IImportMessageRepo>();
    _contextAccessorMock = new Mock<IImportAcknowledgeHandlerContextAccessor>();
    _exportHandlerMock = new Mock<IExportDataHandler<UsersDto>>();
    _eventHandlerMock = new Mock<IEventHandler>();
    _loggerMock = new Mock<ILogger<ScheduleExporter>>();

    
            _sectionMock.Setup(s => s.Value).Returns("false");
    
            
            _configurationMock.Setup(c => c.GetSection("MultiPlantEnabled")).Returns(_sectionMock.Object);


    // Setup service provider
    _serviceProviderMock.Setup(x => x.GetService(typeof(IEventListenerHandler)))
        .Returns(_eventListenerHandlerMock.Object);
    _serviceProviderMock.Setup(x => x.GetService(typeof(ICommonMetricService)))
        .Returns(_metricServiceMock.Object);
    _serviceProviderMock.Setup(x => x.GetService(typeof(IIntegrationMessageHandler)))
        .Returns(_intgMsgHandlerMock.Object);
    _serviceProviderMock.Setup(x => x.GetService(typeof(IAutomator<UsersDto>)))
        .Returns(_automatorMock.Object);
    _serviceProviderMock.Setup(x => x.GetService(typeof(IConfiguration)))
        .Returns(_configurationMock.Object); 
    _serviceProviderMock.Setup(x => x.GetService(typeof(ITopicMapHandler)))
        .Returns(_topicMapHandlerMock.Object);
    _serviceProviderMock.Setup(x => x.GetService(typeof(IImportMessageRepo)))
        .Returns(_importMessageRepoMock.Object);
    _serviceProviderMock.Setup(x => x.GetService(typeof(IImportAcknowledgeHandlerContextAccessor)))
        .Returns(_contextAccessorMock.Object);
    _serviceProviderMock.Setup(x => x.GetService(typeof(IExportDataHandler<UsersDto>)))
        .Returns(_exportHandlerMock.Object);

    _scopeMock.Setup(x => x.ServiceProvider).Returns(_serviceProviderMock.Object);
    _scopeFactoryMock.Setup(x => x.CreateScope()).Returns(_scopeMock.Object);

    _sut = new Exporter<UsersDto>(_scopeFactoryMock.Object, _loggerMock.Object);
        }
        

        [Fact]
        public async Task HandleEvent_ReturnsStopped_WhenListenerIsNull()
        {
            // Arrange
            _eventListenerHandlerMock.Setup(x => x.GetEventListenerByIdAsync(1))
                .ReturnsAsync((EventListenerDto)null);

            var eventListener = new EventListenerDto { Id = 1 };

            // Act
            var result = await _sut.HandleEvent(eventListener, _eventHandlerMock.Object, typeof(IExportDataHandler<UsersDto>));

            // Assert
            Assert.Equal(ExportStatusCodes.STOPPED, result);
        }

        [Fact]
        public async Task HandleEvent_ReturnsStopped_WhenListenerIsInactive()
        {
            // Arrange
            var eventListener = new EventListenerDto { Id = 1, IsActive = false };

            _eventListenerHandlerMock.Setup(x => x.GetEventListenerByIdAsync(1))
                .ReturnsAsync(eventListener);

            // Act
            var result = await _sut.HandleEvent(eventListener, _eventHandlerMock.Object, typeof(IExportDataHandler<UsersDto>));

            // Assert
            Assert.Equal(ExportStatusCodes.STOPPED, result);
        }

    }
}
