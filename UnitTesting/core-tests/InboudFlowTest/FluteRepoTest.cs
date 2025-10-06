using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Moq;
using Moq.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.InMemory;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo.test;

public class FluteRepoTests
{
    private readonly IMapper _mockMapper;
    private readonly FluteRepo _fluteRepo;

    public FluteRepoTests()
    {
        var options = new DbContextOptionsBuilder<CorrDataDbContext>()
            .UseInMemoryDatabase(databaseName: "MovieListDatabase")
            .Options;
        // Arrange
        var flutes = new List<Flute>
        {
            new Flute { UniqueID = 1, ID = "1", Caliper = 1.0, TakeupFactor = 1.0, Areafactor = 1.0, Description = "Test1", SortIndex = 1, IsDeleted = 0, IsArchieved = 0, SecondaryPaperUploadCode = "Code1", StarchWeight = 1.0, AverageWidth = 1.0, CostingSpeed = 1.0 },
            new Flute { UniqueID = 2, ID = "2", Caliper = 2.0, TakeupFactor = 2.0, Areafactor = 2.0, Description = "Test2", SortIndex = 2, IsDeleted = 0, IsArchieved = 0, SecondaryPaperUploadCode = "Code2", StarchWeight = 2.0, AverageWidth = 2.0, CostingSpeed = 2.0 }
        };
        var context = new CorrDataDbContext(options);
        context.Flutes.AddRange(flutes);
        context.SaveChanges();
        // _mockMapper = new Mock<IMapper>();

        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mockMapper = configuration.CreateMapper();
        _fluteRepo = new FluteRepo(context, _mockMapper);
    }

    [Fact]
    public async Task CreateOrUpdateFluteAsync_ShouldReturnUpdatedFluteDtos()
    {
        // Arrange
        var fluteDtos = new FluteDto[]
        {
            new FluteDto { UniqueID = 1, ID = "1", Caliper = 1.0, TakeupFactor = 1.0, Areafactor = 1.0, Description = "Test1", SortIndex = 1, IsDeleted = false, IsArchived = false, SecondaryPaperUploadCode = "Code1", StarchWeight = 1.0, AverageWidth = 1.0, CostingSpeed = 1.0 },
            new FluteDto { UniqueID = 2, ID = "2", Caliper = 2.0, TakeupFactor = 2.0, Areafactor = 2.0, Description = "Test2", SortIndex = 2, IsDeleted = false, IsArchived = false, SecondaryPaperUploadCode = "Code2", StarchWeight = 2.0, AverageWidth = 2.0, CostingSpeed = 2.0 }
        };

        // Act
        var result = await _fluteRepo.CreateOrUpdateFluteAsync(fluteDtos);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(fluteDtos.Length, result.Count);

    }
}
