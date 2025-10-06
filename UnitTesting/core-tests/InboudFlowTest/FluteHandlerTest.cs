using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Xunit;

namespace corr.integration.core.handler.tests;

public class FluteHandlerTests
{
    private readonly Mock<IFluteRepo> _mockFluteRepo;
    private readonly Mock<ILogger<FluteHandler>> _mockLogger;
    private readonly FluteHandler _fluteHandler;

    public FluteHandlerTests()
    {
        _mockFluteRepo = new Mock<IFluteRepo>();
        _mockLogger = new Mock<ILogger<FluteHandler>>();
        _fluteHandler = new FluteHandler(_mockFluteRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task CreateOrupdateFluteAsync_ReturnsApiResponseWithFluteDtoList()
    {
        // Arrange
        var fluteDtos = new FluteDto[]
        {
            new FluteDto { /* Initialize properties */ },
            new FluteDto { /* Initialize properties */ }
        };

        var expectedFluteDtos = new List<FluteDto>
        {
            new FluteDto { /* Initialize properties */ },
            new FluteDto { /* Initialize properties */ }
        };

        _mockFluteRepo.Setup(repo => repo.CreateOrUpdateFluteAsync(fluteDtos))
                        .ReturnsAsync(expectedFluteDtos);

        // Act
        var result = await _fluteHandler.CreateOrupdateFluteAsync(fluteDtos);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedFluteDtos, result.Data);
        _mockFluteRepo.Verify(repo => repo.CreateOrUpdateFluteAsync(fluteDtos), Times.Once);
    }
}

