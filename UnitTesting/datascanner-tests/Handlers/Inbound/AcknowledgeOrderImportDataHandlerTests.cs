using com.efi.eflow.netclient.data;
using corr.integration.intg.entity;
using corr.integration.core.handler;
using corr.integration.core.intgrepo;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.Logging;
using Moq;
using core.Extensions;

namespace corr.integration.core.tests.handler
{
    public class AcknowledgeOrderImportDataHandlerTests
    {
        private readonly Mock<ILogger<AcknowledgeFieldImportDataHandler>> _loggerMock;
        private readonly Mock<IAcknowledgeHandlerContextAccessor> _contextAccessorMock;
        private readonly Mock<IAckMessageRepo> _ackMessageRepoMock;
        private readonly AcknowledgeOrderImportDataHandler _handler;

        public AcknowledgeOrderImportDataHandlerTests()
        {
            _loggerMock = new Mock<ILogger<AcknowledgeFieldImportDataHandler>>();
            _ackMessageRepoMock = new Mock<IAckMessageRepo>();
            _contextAccessorMock = new Mock<IAcknowledgeHandlerContextAccessor>();

            var context = new AcknowledgeHandlerContext
            {
                AckMsgId = 789,
                AckMessageRepo = _ackMessageRepoMock.Object
            };

            _contextAccessorMock.Setup(ca => ca.Current).Returns(context);

            _handler = new AcknowledgeOrderImportDataHandler(
                _loggerMock.Object,
                _ackMessageRepoMock.Object,
                _contextAccessorMock.Object
            );
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenNoRejectedOrders()
        {
            // Arrange
            var payload = new AcknowledgeProductionOrderTypeEFI
            {
                DataArea = new AcknowledgeProductionOrderDataAreaTypeEFI
                {
                    ProductionOrder = new[]
                    {
                        new ProductionOrderTypeEFI
                        {
                            actionCode = ActionCodeEnumerationTypeEFI.Accepted,
                            actionCodeSpecified = true
                        }
                    }
                }
            };

            var message = new eFlowMessage
            {
                Payload = BODExtension.Serialize(payload)
            };

            // Act
            var result = await _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Order", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Failed_WhenRejectedOrdersPresent()
        {
            // Arrange
            var payload = new AcknowledgeProductionOrderTypeEFI
            {
                DataArea = new AcknowledgeProductionOrderDataAreaTypeEFI
                {
                    ProductionOrder = new[]
                    {
                        new ProductionOrderTypeEFI
                        {
                            actionCode = ActionCodeEnumerationTypeEFI.Rejected,
                            actionCodeSpecified = true,
                            Extension = new[]
                            {
                                new ProductionOrderExtensionTypeEFI
                                {
                                    ErrorInformation = new ErrorInformationTypeEFI
                                    {
                                        userMessage = "Order rejected due to invalid BOM"
                                    }
                                }
                            }
                        }
                    }
                }
            };

            var message = new eFlowMessage
            {
                Payload = BODExtension.Serialize(payload)
            };

            // Act
            var result = await _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Order", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Failed,
                It.Is<string>(msg => msg.Contains("Order rejected due to invalid BOM"))),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenEmptyProductionOrders()
        {
            // Arrange
            var payload = new AcknowledgeProductionOrderTypeEFI
            {
                DataArea = new AcknowledgeProductionOrderDataAreaTypeEFI
                {
                    ProductionOrder = new ProductionOrderTypeEFI[0]
                }
            };

            var message = new eFlowMessage
            {
                Payload = BODExtension.Serialize(payload)
            };

            // Act
            var result = await _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Order", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }
    }
}
