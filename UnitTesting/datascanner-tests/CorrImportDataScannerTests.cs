using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using corr.integration.metrics.counters;
using Moq;

namespace corr.integration.background.service.Tests;

public class CorrImportDataScannerTests
{
    private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
    private readonly Mock<IServiceScope> _scopeMock;
    private readonly Mock<IServiceProvider> _providerMock;
    private readonly Mock<ILogger<CorrImportDataScanner>> _loggerMock;
    private readonly CorrImportDataScanner _scanner;

    public CorrImportDataScannerTests()
    {
        _scopeFactoryMock = new Mock<IServiceScopeFactory>();
        _scopeMock = new Mock<IServiceScope>();
        _providerMock = new Mock<IServiceProvider>();
        _loggerMock = new Mock<ILogger<CorrImportDataScanner>>();

        _scopeFactoryMock.Setup(f => f.CreateScope())
            .Returns(_scopeMock.Object);

        _scopeMock.Setup(s => s.ServiceProvider)
            .Returns(_providerMock.Object);

        _scanner = new CorrImportDataScanner(_scopeFactoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldLogInformation_WhenStarted()
    {
        // Arrange
        var importConfigHandlerMock = new Mock<IImportEventListenerHandler>();
        importConfigHandlerMock
            .Setup(m => m.IsReloadEventListenerNeededAsync(It.IsAny<DateTime?>()))
            .ReturnsAsync(false);

        importConfigHandlerMock
            .Setup(m => m.GetEventListenerAsync())
            .ReturnsAsync(new List<ImportEventListenerDto>());

        _providerMock
            .Setup(p => p.GetService(typeof(IImportEventListenerHandler)))
            .Returns(importConfigHandlerMock.Object);

    
        var inMemorySettings = new Dictionary<string, string?>
        {
            {"eFlow:Server", "http://fake-server"},
            {"eFlow:ClientName", "TestApp"},
            {"eFlow:ImportRetryCount", "3"}
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        _providerMock
            .Setup(p => p.GetService(typeof(IConfiguration)))
            .Returns(configuration);

        _providerMock
            .Setup(p => p.GetService(typeof(ICommonMetricService)))
            .Returns(Mock.Of<ICommonMetricService>());

        var cts = new CancellationTokenSource();
        cts.CancelAfter(200);

        // Act
        await _scanner.StartAsync(cts.Token);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                null,
                (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()),
            Times.AtLeastOnce
        );
    }

    
    [Fact]
    public async Task ExecuteAsync_ShouldLogWarning_WhenEflowUrlMissing()
    {
        // Arrange
        var importConfigHandlerMock = new Mock<IImportEventListenerHandler>();
        importConfigHandlerMock
            .Setup(m => m.IsReloadEventListenerNeededAsync(It.IsAny<DateTime?>()))
            .ReturnsAsync(false);

        importConfigHandlerMock
            .Setup(m => m.GetEventListenerAsync())
            .ReturnsAsync(new List<ImportEventListenerDto>());

        _providerMock
            .Setup(p => p.GetService(typeof(IImportEventListenerHandler)))
            .Returns(importConfigHandlerMock.Object);

       
        var inMemorySettings = new Dictionary<string, string?>
        {
            // "eFlow:Server" is intentionally missing to trigger warning
            {"eFlow:ClientName", "TestApp"},
            {"eFlow:ImportRetryCount", "0"}
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        _providerMock
            .Setup(p => p.GetService(typeof(IConfiguration)))
            .Returns(configuration);

        _providerMock
            .Setup(p => p.GetService(typeof(ICommonMetricService)))
            .Returns(Mock.Of<ICommonMetricService>());

        var cts = new CancellationTokenSource();
        cts.CancelAfter(200);

        // Act
        await _scanner.StartAsync(cts.Token);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("eFlow URL is not configured")),
                null,
                (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()),
            Times.AtLeastOnce
        );
    }

}
