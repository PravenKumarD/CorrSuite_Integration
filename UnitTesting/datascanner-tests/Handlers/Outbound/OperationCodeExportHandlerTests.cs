using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using Moq;

namespace corr.integration.core.handler.Tests
{
    public class OperationCodeExportHandlerTests
    {
        private readonly Mock<IOperationCodeDao> _operationCodeDaoMock;
        private readonly Mock<IOperationCodeRepo> _operationCodeRepoMock;
        private readonly OperationCodeExportDataHandler _handler;

        public OperationCodeExportHandlerTests()
        {
            _operationCodeDaoMock = new Mock<IOperationCodeDao>();
            _operationCodeRepoMock = new Mock<IOperationCodeRepo>();
            _handler = new OperationCodeExportDataHandler(_operationCodeDaoMock.Object, _operationCodeRepoMock.Object);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsOperationCodes()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM OpCode" }
            };

            var eventStatus = new EventListenerStatusDto();
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<OpCodeDto>>
            {
                new ExportData<OpCodeDto> { Data = new OpCodeDto { OpcodeLink = 1, Opcode = "Test Code" , DmiCategoryId = 2, Description = "TestDesc", PlantId = "3", ReportCategoryId = 2, DataInt2301 = 0} }
            };

            _operationCodeDaoMock.Setup(x => x.GetAllOperationCodes(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("Test Code", result.First().Data.Opcode);
            Assert.Equal(1, result.First().Data.OpcodeLink);
            Assert.Equal(2, result.First().Data.DmiCategoryId);
            Assert.Equal("TestDesc", result.First().Data.Description);
            Assert.Equal("3", result.First().Data.PlantId);
            Assert.Equal(2, result.First().Data.ReportCategoryId);
            Assert.Equal(0, result.First().Data.DataInt2301);
            _operationCodeDaoMock.Verify(
                x => x.GetAllOperationCodes(It.Is<string>(q => q.Contains("OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task GetBulkDataForExport_UsesOffsetAndReturnsOpCodes()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM OpCode" }
            };

            var eventStatus = new EventListenerStatusDto { Pointer = 15 };
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<OpCodeDto>>
            {
                new ExportData<OpCodeDto> { Data = new OpCodeDto { OpcodeLink = 1, Opcode = "Bulk Code" , DmiCategoryId = 2, Description = "TestDesc", PlantId = "3", ReportCategoryId = 2, DataInt2301 = 0} }
            };

            _operationCodeDaoMock.Setup(x => x.GetAllOperationCodes(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal("Bulk Code", result.First().Data.Opcode);
            Assert.Equal(1, result.First().Data.OpcodeLink);
            Assert.Equal(2, result.First().Data.DmiCategoryId);
            Assert.Equal("TestDesc", result.First().Data.Description);
            Assert.Equal("3", result.First().Data.PlantId);
            Assert.Equal(2, result.First().Data.ReportCategoryId);
            Assert.Equal(0, result.First().Data.DataInt2301);
            _operationCodeDaoMock.Verify(
                x => x.GetAllOperationCodes(It.Is<string>(q => q.Contains("OFFSET 15 ROWS FETCH NEXT 5 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task ProcessPostExport_CallsRepoAndReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<OpCodeDto>>
            {
                new ExportData<OpCodeDto> { Data = new OpCodeDto { OpcodeLink = 1, Opcode = "Updated Code" , DmiCategoryId = 2, Description = "TestDesc", PlantId = "3", ReportCategoryId = 2, DataInt2301 = 0} }
            };

            _operationCodeRepoMock.Setup(r => r.UpdateOperationCodeAsync(It.IsAny<List<OpCodeDto>>()))
                .ReturnsAsync(data.Select(d => d.Data).ToList());

            // Act
            var result = await _handler.ProcessPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);

            _operationCodeRepoMock.Verify(
                r => r.UpdateOperationCodeAsync(It.Is<List<OpCodeDto>>(l => l.Count == 1 && l[0].OpcodeLink == 1)),
                Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<OpCodeDto>>
            {
                new ExportData<OpCodeDto> { Data = new OpCodeDto { OpcodeLink = 1, Opcode = "Updated Code" , DmiCategoryId = 2, Description = "TestDesc", PlantId = "3", ReportCategoryId = 2, DataInt2301 = 0} }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
