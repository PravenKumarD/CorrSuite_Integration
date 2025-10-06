using com.efi.eflow.netclient.data;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.Logging;
using Moq;
using static core.Extensions.BODExtension;

namespace corr.integration.core.tests.handler
{
    public class MaterialTransactionDataHandlerTests
    {
        private readonly Mock<ILoadTagRepo> _mockRepo;
        private readonly Mock<ILogger<MaterialTransactionDataHandler>> _mockLogger;
        private readonly MaterialTransactionDataHandler _handler;

        public MaterialTransactionDataHandlerTests()
        {
            _mockRepo = new Mock<ILoadTagRepo>();
            _mockLogger = new Mock<ILogger<MaterialTransactionDataHandler>>();
            _handler = new MaterialTransactionDataHandler(_mockLogger.Object, _mockRepo.Object);
        }

        private eFlowMessage GetValidMessage(string taskId = "ORD1-PART1_1-20_2", string rollId = "12345")
        {
            var materialTransaction = new MaterialTransactionTypeEFI
            {
                materialTransactionId = "MT123",
                whiteWaste = 10,
                damageCodeId = "D01",
                plantId = "1",
                autoCountId = "AC01",
                startDateTime = DateTimeOffset.Now.AddMinutes(-10).ToString("o"),
                endDateTime = DateTimeOffset.Now.ToString("o"),
                employeeId = "E01",
                jobId = "JOB123",
                taskId = taskId,
                grossQuantity = 100,
                remainingQuantity = 50,
                rollId = rollId,
                materialId = "MAT001"
            };

            var command = new MaterialTransactionCommandTypeEFI
            {
                MaterialTransaction = new[] { materialTransaction }
            };

            var dataArea = new ProcessMaterialTransactionCommandDataAreaTypeEFI
            {
                MaterialTransactionCommand = new[] { command }
            };

            var processTransaction = new ProcessMaterialTransactionCommandTypeEFI
            {
                DataArea = dataArea
            };

            var payload = Serialize(processTransaction);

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

            _mockRepo.Setup(r => r.CreateOrUpdateMaterialTxn(It.IsAny<List<LoadTagDto>>()))
                .ReturnsAsync((List<LoadTagDto> tags) => tags);

            // Act
            var result = await _handler.ImportData(listenerDto, handlerDto, message);

            // Assert
            Assert.Equal("MaterialTransaction", result.EntityName);
            Assert.Equal("ORD1-PART1_1-20_2", result.Pkey1);
            Assert.Equal("Accepted", result.Extra["status"]);
        }
        
        [Fact]
        public async Task ImportData_ShouldThrow_WhenRollIdIsInvalid()
        {
            // Arrange
            var message = GetValidMessage(rollId: "ROLL-ABC");

            // Act & Assert
            await Assert.ThrowsAsync<CorrIntgBizException>(() =>
                _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message));
        }

        [Fact]
        public async Task ImportData_ShouldThrow_WhenTaskIdFormatInvalid()
        {
            // Arrange
            var message = GetValidMessage(taskId: "INVALID_TASK");

            // Act & Assert
            await Assert.ThrowsAsync<CorrIntgBizException>(() =>
                _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message));
        }

        [Fact]
        public async Task ImportData_ShouldThrow_WhenDeserializeFails()
        {
            
            var badMessage = new eFlowMessage
            {
                BODID = "BOD_ERR",
                Payload = "<invalid-xml>"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), badMessage));
        }
    }
}
