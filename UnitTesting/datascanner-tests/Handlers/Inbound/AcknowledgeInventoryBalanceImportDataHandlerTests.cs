using System.Threading.Tasks;
using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using corr.integration.core.handler;
using corr.integration.core.intgrepo;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using core.Extensions;
using System.Linq;

namespace corr.integration.core.tests.handler
{
    public class AcknowledgeInventoryBalanceImportDataHandlerTests
    {
        private readonly Mock<ILogger<AcknowledgeFieldImportDataHandler>> _loggerMock;
        private readonly Mock<IAcknowledgeHandlerContextAccessor> _contextAccessorMock;
        private readonly Mock<IAckMessageRepo> _ackMessageRepoMock;
        private readonly AcknowledgeInventoryBalanceImportDataHandler _handler;

        public AcknowledgeInventoryBalanceImportDataHandlerTests()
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

            _handler = new AcknowledgeInventoryBalanceImportDataHandler(
                _loggerMock.Object,
                _ackMessageRepoMock.Object,
                _contextAccessorMock.Object
            );
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenActionCodeIsAccepted()
        {
            // Arrange
            var payload = new AcknowledgeInventoryBalanceTypeEFI
            {
                DataArea = new AcknowledgeInventoryBalanceDataAreaTypeEFI
                {
                    InventoryBalance = new[]
                    {
                        new InventoryBalanceTypeEFI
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
            Assert.Equal("Inventorybalance", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Failed_WhenRejectedAction()
        {
            // Arrange
            var payload = new AcknowledgeInventoryBalanceTypeEFI
            {
                DataArea = new AcknowledgeInventoryBalanceDataAreaTypeEFI
                {
                    InventoryBalance = new[]
                    {
                        new InventoryBalanceTypeEFI
                        {
                            actionCode = ActionCodeEnumerationTypeEFI.Rejected,
                            actionCodeSpecified = true,
                            Extension = new[]
                            {
                                new InventoryBalanceExtensionTypeEFI
                                {
                                    ErrorInformation = new ErrorInformationTypeEFI
                                    {
                                        userMessage = "Stock Mismatch"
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
            Assert.Equal("Inventorybalance", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Failed,
                It.Is<string>(msg => msg.Contains("Stock Mismatch"))),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenNoRejectedInventoryBalances()
        {
            // Arrange
            var payload = new AcknowledgeInventoryBalanceTypeEFI
            {
                DataArea = new AcknowledgeInventoryBalanceDataAreaTypeEFI
                {
                    InventoryBalance = new[]
                    {
                        new InventoryBalanceTypeEFI
                        {
                            actionCode = ActionCodeEnumerationTypeEFI.Accepted,
                            actionCodeSpecified = true
                        },
                        new InventoryBalanceTypeEFI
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
            Assert.Equal("Inventorybalance", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }
    }
}
