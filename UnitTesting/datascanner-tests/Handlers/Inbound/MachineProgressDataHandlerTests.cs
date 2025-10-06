using com.efi.eflow.netclient.data;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.Logging;
using core.Extensions;
using Moq;

namespace corr.integration.core.tests.handler
{
    public class MachineProgressDataHandlerTests
    {
        private readonly Mock<ILogger<MachineProgressDataHandler>> _loggerMock;
        private readonly Mock<IConvertingMachinePerformanceRepo> _repoMock;
        private readonly MachineProgressDataHandler _handler;

        public MachineProgressDataHandlerTests()
        {
            _loggerMock = new Mock<ILogger<MachineProgressDataHandler>>();
            _repoMock = new Mock<IConvertingMachinePerformanceRepo>();
            _handler = new MachineProgressDataHandler(_loggerMock.Object, _repoMock.Object);
        }

        private eFlowMessage GetValidMessage(string taskId = "ORD1-PART1_1-10-0")
        {
            var product = new MachineProgressProductTypeEFI
            {
                jobId = "JOB123",
                taskId = taskId,
                netCounter = 10
            };

            var mp = new MachineProgressTypeEFI
            {
                autoCountId = "MCH01",
                grossCounter = 12,
                plantId = "Plant1",
                runStartDateTime = DateTimeOffset.UtcNow.ToString("o"),
                progressDateTime = DateTimeOffset.UtcNow.ToString("o"),
                Product = new[] { product }
            };

            var mpc = new MachineProgressCommandTypeEFI
            {
                MachineProgress = new[] { mp }
            };

            var dataArea = new ProcessMachineProgressCommandDataAreaTypeEFI
            {
                MachineProgressCommand = new[] { mpc }
            };

            var processMsg = new ProcessMachineProgressCommandTypeEFI
            {
                DataArea = dataArea
            };

            return new eFlowMessage
            {
                BODID = "BOD123",
                Payload = BODExtension.Serialize(processMsg)
            };
        }

        [Fact]
        public async Task ImportData_ShouldProcessSuccessfully()
        {
            // Arrange
            var message = GetValidMessage();
            var listenerDto = new ImportEventListenerDto();
            var handlerDto = new ImportEventHandlerDto();

            _repoMock
                .Setup(r => r.CreateOrUpdateMachineProgressTxn(It.IsAny<List<ConvertingMachinePerformanceDto>>()))
                .ReturnsAsync((List<ConvertingMachinePerformanceDto> list) => list);

            // Act
            var result = await _handler.ImportData(listenerDto, handlerDto, message);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("MachineProgress", result.EntityName);
            Assert.Equal("Accepted", result.Extra["status"]);
            _repoMock.Verify(r => r.CreateOrUpdateMachineProgressTxn(It.IsAny<List<ConvertingMachinePerformanceDto>>()), Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldThrow_WhenQueryIsEmpty()
        {
            // Arrange
            var message = GetValidMessage(taskId: ""); // invalid taskId -> query result will fail
            var listenerDto = new ImportEventListenerDto();
            var handlerDto = new ImportEventHandlerDto();

            // Act & Assert
            await Assert.ThrowsAsync<CorrIntgBizException>(() =>
                _handler.ImportData(listenerDto, handlerDto, message));
        }

        [Fact]
        public async Task ImportData_ShouldThrow_WhenTaskIdFormatInvalid()
        {
            // Arrange
            var message = GetValidMessage(taskId: "INVALID_TASK_ID");
            var listenerDto = new ImportEventListenerDto();
            var handlerDto = new ImportEventHandlerDto();

            // Act & Assert
            await Assert.ThrowsAsync<CorrIntgBizException>(() =>
                _handler.ImportData(listenerDto, handlerDto, message));
        }
    }
}
