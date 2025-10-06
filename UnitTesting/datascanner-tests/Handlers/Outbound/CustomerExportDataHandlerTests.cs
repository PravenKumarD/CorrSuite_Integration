using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using Moq;

namespace corr.integration.core.handler.Tests
{
    public class CustomerExportDataHandlerTests
    {
        private readonly Mock<ICustomerDao> _customerDaoMock;
        private readonly Mock<ICustomerRepo> _customerRepoMock;
        private readonly CustomerExportDataHandler _handler;

        public CustomerExportDataHandlerTests()
        {
            _customerDaoMock = new Mock<ICustomerDao>();
            _customerRepoMock = new Mock<ICustomerRepo>();
            _handler = new CustomerExportDataHandler(_customerDaoMock.Object, _customerRepoMock.Object);
        }
        
        
        [Fact]
        public async Task GetDataForExport_ReturnsCustomers()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 3,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Customer" }
            };
            var status = new EventListenerStatusDto();
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<CustomerDto>>
            {
                new ExportData<CustomerDto>
                {
                    Data = new CustomerDto { PlantId = "2", CustID = "C002", Name = "CustName", IsActive = true }
                }
            };

            _customerDaoMock.Setup(x => x.GetAllCustomersData(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, status, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("C002", result.First().Data.CustID);
            Assert.Equal("2", result.First().Data.PlantId);
            Assert.Equal("CustName", result.First().Data.Name);
            Assert.Equal(true, result.First().Data.IsActive);
            _customerDaoMock.Verify(x => x.GetAllCustomersData(
                It.Is<string>(q => q.Contains("OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY"))),
                Times.Once);
        }
        
        [Fact]
        public async Task GetBulkDataForExport_UsesOffsetAndReturnsCustomers()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Customers" }
            };

            var eventStatus = new EventListenerStatusDto { Pointer = 15 };
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<CustomerDto>>
            {
                new ExportData<CustomerDto> { Data = new CustomerDto {  PlantId = "2", CustID = "C002", Name = "CustName", IsActive = true  } }
            };

            _customerDaoMock.Setup(x => x.GetAllCustomers(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("C002", result.First().Data.CustID);
            Assert.Equal("2", result.First().Data.PlantId);
            Assert.Equal("CustName", result.First().Data.Name);
            Assert.Equal(true, result.First().Data.IsActive);
            _customerDaoMock.Verify(
                x => x.GetAllCustomers(It.Is<string>(q => q.Contains("OFFSET 15 ROWS FETCH NEXT 5 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task ProcessPostExport_CallsRepoAndReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<CustomerDto>>
            {
                new ExportData<CustomerDto> { Data = new CustomerDto {PlantId = "2", CustID = "C002", Name = "CustName", IsActive = true} }
            };

            _customerRepoMock.Setup(r => r.UpdateCustomerAsync(It.IsAny<List<CustomerDto>>()))
                .ReturnsAsync(data.Select(d => d.Data).ToList());

            // Act
            var result = await _handler.ProcessPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
            _customerRepoMock.Verify(
                r => r.UpdateCustomerAsync(It.Is<List<CustomerDto>>(l => l.Count == 1 && l[0].CustID == "C002")),
                Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<CustomerDto>>();

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
