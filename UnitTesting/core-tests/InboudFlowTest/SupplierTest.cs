using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using Microsoft.Extensions.Logging;
using Moq;

public class SupplierTest
{
    // public SupplierDto SupplierMock { get; set; }
    // public SupplierDto[] SupplierListMock { get; set; }

    // public SupplierTest()
    // {
    //     SupplierMock = new SupplierDto
    //     {
    //         ID = "BRA",
    //         Name = "BRA99",
    //         Country = "BRAZIL",
    //         State = "SAO PAULO",
    //         EnableEDI = "0"
    //     };

    //     SupplierListMock = [SupplierMock];
    // }

    // [Fact]
    // public void SupplierWithValidParameters_ShouldNotThrow()
    // {
    //     // Act & Assert 
    //     SupplierMock.ValidateEntity();
    // }

    // [Theory]
    // [InlineData("ID should have no more than 15 characters")]
    // [InlineData(null)]
    // public void SupplierWithInvalidIDParameters_ShouldThrow(string invalidID)
    // {
    //     // Arrange
    //     var supplierMock = SupplierMock;
    //     supplierMock.ID = invalidID;

    //     // Act & Assert
    //     Assert.Throws<Exception>(() => supplierMock.ValidateEntity());
    // }

    // [Theory]
    // [InlineData("Name should have no more than 60 characters and it is a mandatory field")]
    // [InlineData(null)]
    // public void SupplierWithInvalidNameParameters_ShouldThrow(string invalidName)
    // {
    //     // Arrange
    //     var supplierMock = SupplierMock;
    //     supplierMock.Name = invalidName;

    //     // Act & Assert
    //     Assert.Throws<Exception>(() => supplierMock.ValidateEntity());
    // }

    // [Theory]
    // [InlineData("EnableEDI should have no more than 1 character and it is a mandatory field")]
    // [InlineData(null)]
    // public void SupplierWithInvalidEnableEDIParameters_ShouldThrow(string invalidName)
    // {
    //     // Arrange
    //     var supplierMock = SupplierMock;
    //     supplierMock.EnableEDI = invalidName;

    //     // Act & Assert
    //     Assert.Throws<Exception>(() => supplierMock.ValidateEntity());
    // }


    // [Fact]
    // public async Task SupplierHandler_ShouldPass()
    // {
    //     var supplierRepoMock = new Mock<ISupplierRepo>();
    //     var returnMock = new List<SupplierDto>() { SupplierMock };
    //     var logMock = new Mock<ILogger<SupplierHandler>>();

    //     supplierRepoMock
    //         .Setup(e => e.CreateOrUpdateSupplierAsync(SupplierListMock))
    //         .ReturnsAsync(returnMock);

    //     var supplierHandler = new SupplierHandler(supplierRepoMock.Object, logMock.Object);

    //     // Act
    //     var result = await supplierHandler.CreateOrupdateSupplierAsync(SupplierListMock);

    //     // Assert
    //     Assert.Equal(returnMock, result.Data);
    // }
}
