using com.efi.eflow.netclient.data;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.Logging;
using Moq;
using core.Extensions;

namespace corr.integration.core.tests.handler
{
    public class MachineTransactionDataHandlerTests
    {
        private readonly Mock<ILogger<MachineTransactionDataHandler>> _loggerMock;
        private readonly Mock<IMachineTransactionRepo> _repoMock;
        private readonly MachineTransactionDataHandler _handler;

        public MachineTransactionDataHandlerTests()
        {
            _loggerMock = new Mock<ILogger<MachineTransactionDataHandler>>();
            _repoMock = new Mock<IMachineTransactionRepo>();
            _handler = new MachineTransactionDataHandler(_loggerMock.Object, _repoMock.Object);
        }

        private eFlowMessage GetValidMessage(string taskId = "228858-A_0-20-0", string dmiCategory = "")
        {
            var machineDetail = new MachineDetailTypeEFI
            {
                actionCode =  ActionCodeEnumerationTypeEFI.UpSert,
                machineDetailId = 10000000561,
                product_ID = "228858-A_10_Sheets",
                jobId = "228858-A",
                isActive = true,
                taskId = taskId
            };

            var machineSummary = new MachineSummaryTypeEFI
            {
                actionCode =  ActionCodeEnumerationTypeEFI.UpSert,
                plantId = "1",
                machineSummaryId = 10000000560,
                autoCountId = "0142",
                autoCountConfigurationId = "01",
                startDateTime = DateTimeOffset.Now.AddMinutes(-1).ToString("o"),
                endDateTime = DateTimeOffset.Now.ToString("o"),
                isActive = true,
                MachineDetail = new[] { machineDetail }
                
            };

            var command = new MachineTransactionCommandTypeEFI
            {
                actionCode = ActionCodeEnumerationTypeEFI.Accepted,
                messageId = Guid.NewGuid().ToString(),
                MachineSummary = new[] { machineSummary }
            };

            var dataArea = new ProcessMachineTransactionCommandDataAreaTypeEFI
            {
                MachineTransactionCommand = new[] { command }
            };

            var processTransaction = new ProcessMachineTransactionCommandTypeEFI
            {
                DataArea = dataArea
            };

            var payload = BODExtension.Serialize(processTransaction);

            return new eFlowMessage
            {
                BODID = "BOD123",
                Payload = payload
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
                .Setup(r => r.CreateOrUpdateMachineTransaction(It.IsAny<List<MachineTransactionDto>>()))
                .ReturnsAsync((List<MachineTransactionDto> list) => list);

            // Act
            var result = await _handler.ImportData(listenerDto, handlerDto, message);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("MachineTransaction", result.EntityName);
            Assert.Equal("Accepted", result.Extra["status"]);
            _repoMock.Verify(r => r.CreateOrUpdateMachineTransaction(It.IsAny<List<MachineTransactionDto>>()), Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldThrow_WhenTaskIdIsEmpty_AndNotIdleCommand()
        {
            // Arrange
            var message = GetValidMessage(taskId: "");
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
            var message = GetValidMessage(taskId: "INVALID");
            var listenerDto = new ImportEventListenerDto();
            var handlerDto = new ImportEventHandlerDto();

            // Act & Assert
            await Assert.ThrowsAsync<CorrIntgBizException>(() =>
                _handler.ImportData(listenerDto, handlerDto, message));
        }

        [Fact]
        public async Task ImportData_ShouldThrow_WhenDeserializeFails()
        {
            // Arrange
            var badMessage = new eFlowMessage
            {
                BODID = "BOD999",
                Payload = "<invalid-xml>" // broken XML
            };

            var listenerDto = new ImportEventListenerDto();
            var handlerDto = new ImportEventHandlerDto();

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _handler.ImportData(listenerDto, handlerDto, badMessage));
        }
    }
}
