using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using Moq;

namespace corr.integration.core.handler.Tests
{
    public class OpCodeExportDataHandlerTests
    {
        private readonly Mock<IOpCodeDao> _opCodeDaoMock;
        private readonly Mock<IOpCodeRepo> _opCodeRepoMock;
        private readonly DownIdleReasonCodeExportHandler _handler;

        public OpCodeExportDataHandlerTests()
        {
            _opCodeDaoMock = new Mock<IOpCodeDao>();
            _opCodeRepoMock = new Mock<IOpCodeRepo>();
            _handler = new DownIdleReasonCodeExportHandler(_opCodeDaoMock.Object, _opCodeRepoMock.Object);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsOpCodes()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM StopReas" }
            };

            var eventStatus = new EventListenerStatusDto();
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<StopReasDto>>
            {
                new ExportData<StopReasDto>
                {
                    Data = new StopReasDto
                    {
                        StopReasonLink = 1,
                        PlantLink = 100,
                        StopReasonCode = "Test Code",
                        CodeDesc = "Sample Description",
                        HelpText = "Sample Help Text",
                        StopCategory = 2,
                        DeletedFlag = 0,
                        IsActive = true,
                        ArchiveFlag = 0,
                        GroupingCategory = "Sample Group",
                        Code = "SCODE",
                        DataInt2301 = 12345,
                        PlantId = "Plant001"
                    }
                }
            };

            _opCodeDaoMock.Setup(x => x.GetAllOpCodes(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal(1, result.First().Data.StopReasonLink);
            Assert.Equal("Test Code", result.First().Data.StopReasonCode);
            Assert.Equal(true, result.First().Data.IsActive);
            Assert.Equal(1, result.First().Data.StopReasonLink);
            Assert.Equal(100, result.First().Data.PlantLink);
            Assert.Equal("Test Code", result.First().Data.StopReasonCode);
            Assert.Equal("Sample Description", result.First().Data.CodeDesc);
            Assert.Equal("Sample Help Text", result.First().Data.HelpText);
            Assert.Equal((short)2, result.First().Data.StopCategory);
            Assert.Equal(0, result.First().Data.DeletedFlag);
            Assert.Equal(0, result.First().Data.ArchiveFlag);
            Assert.Equal("Sample Group", result.First().Data.GroupingCategory);
            Assert.Equal("SCODE", result.First().Data.Code);
            Assert.Equal(12345, result.First().Data.DataInt2301);
    
            _opCodeDaoMock.Verify(
                x => x.GetAllOpCodes(It.Is<string>(q => q.Contains("OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task GetBulkDataForExport_UsesOffsetAndReturnsOpCodes()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM OpCodes" }
            };

            var eventStatus = new EventListenerStatusDto { Pointer = 15 };
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<StopReasDto>>
            {
                new ExportData<StopReasDto> {  Data = new StopReasDto
                    {
                        StopReasonLink = 1,
                        PlantLink = 100,
                        StopReasonCode = "Bulk Code",
                        CodeDesc = "Sample Description",
                        HelpText = "Sample Help Text",
                        StopCategory = 2,
                        DeletedFlag = 0,
                        IsActive = true,
                        ArchiveFlag = 0,
                        GroupingCategory = "Sample Group",
                        Code = "SCODE",
                        DataInt2301 = 12345,
                        PlantId = "Plant001"
                    } }
            };

            _opCodeDaoMock.Setup(x => x.GetAllOpCodes(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.Equal(1, result.First().Data.StopReasonLink);
            Assert.Equal("Bulk Code", result.First().Data.StopReasonCode);
            Assert.Equal(true, result.First().Data.IsActive);
            Assert.Equal(1, result.First().Data.StopReasonLink);
            Assert.Equal(100, result.First().Data.PlantLink);
            Assert.Equal("Sample Description", result.First().Data.CodeDesc);
            Assert.Equal("Sample Help Text", result.First().Data.HelpText);
            Assert.Equal((short)2, result.First().Data.StopCategory);
            Assert.Equal(0, result.First().Data.DeletedFlag);
            Assert.Equal(0, result.First().Data.ArchiveFlag);
            Assert.Equal("Sample Group", result.First().Data.GroupingCategory);
            Assert.Equal("SCODE", result.First().Data.Code);
            Assert.Equal(12345, result.First().Data.DataInt2301);
            _opCodeDaoMock.Verify(
                x => x.GetAllOpCodes(It.Is<string>(q => q.Contains("OFFSET 15 ROWS FETCH NEXT 5 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task ProcessPostExport_CallsRepoAndReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<StopReasDto>>
            {
                new ExportData<StopReasDto> {  Data = new StopReasDto { StopReasonLink = 1, StopReasonCode = "Updated Code", IsActive = true, PlantId = "Plant001" } }
            };

            _opCodeRepoMock.Setup(r => r.UpdateOpCodesAsync(It.IsAny<List<StopReasDto>>()))
                .ReturnsAsync(data.Select(d => d.Data).ToList());

            // Act
            var result = await _handler.ProcessPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
            _opCodeRepoMock.Verify(
                r => r.UpdateOpCodesAsync(It.Is<List<StopReasDto>>(l => l.Count == 1 && l[0].StopReasonLink == 1)),
                Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<StopReasDto>>
            {
                new ExportData<StopReasDto> {  Data = new StopReasDto { StopReasonLink = 1, StopReasonCode = "Updated Code", IsActive = true, PlantId = "Plant001" } }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
