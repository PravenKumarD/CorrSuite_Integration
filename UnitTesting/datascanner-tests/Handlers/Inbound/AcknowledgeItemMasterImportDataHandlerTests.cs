using com.efi.eflow.netclient.data;
using core.Extensions;
using corr.integration.core.handler;
using corr.integration.core.intgrepo;
using corr.integration.intg.entity;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.core.tests.handler
{
    public class AcknowledgeItemMasterImportDataHandlerTests
    {
        private readonly Mock<ILogger<AcknowledgeFieldImportDataHandler>> _mockLogger;
        private readonly Mock<IAcknowledgeHandlerContextAccessor> _mockContextAccessor;
        private readonly AcknowledgeItemMasterImportDataHandler _handler;
        private readonly Mock<IAckMessageRepo> _ackMessageRepoMock;

        public AcknowledgeItemMasterImportDataHandlerTests()
        {
            _mockLogger = new Mock<ILogger<AcknowledgeFieldImportDataHandler>>();
            _ackMessageRepoMock = new Mock<IAckMessageRepo>();
            _mockContextAccessor = new Mock<IAcknowledgeHandlerContextAccessor>();
            
            // Setup context accessor with AckMessageRepo
            var context = new AcknowledgeHandlerContext
            {
                AckMsgId = 456,
                AckMessageRepo = _ackMessageRepoMock.Object
            };

            _mockContextAccessor.Setup(ca => ca.Current).Returns(context);

            _handler = new AcknowledgeItemMasterImportDataHandler(
                _mockLogger.Object,
                _ackMessageRepoMock.Object,
                _mockContextAccessor.Object
            );
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenNoRejectedAction()
        {
            // Arrange
            var message = new eFlowMessage
            {
                Payload = BODExtension.Serialize(new AcknowledgeItemMasterTypeEFI
                {
                    DataArea = new AcknowledgeItemMasterDataAreaTypeEFI
                    {
                        ItemMaster = new[]
                        {
                            new ItemMasterTypeEFI
                            {
                                actionCode = ActionCodeEnumerationTypeEFI.Accepted,
                                actionCodeSpecified = true
                            }
                        }
                    }
                })
            };

            // Act
            var result = await _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message);

            // Assert
            Assert.Equal("ItemMaster", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(456, IntegrationMessageAcknowledgeStatus.Accepted, ""), Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Failed_WhenRejectedAction()
        {
            // Arrange
            var message = new eFlowMessage
            {
                Payload = BODExtension.Serialize(new AcknowledgeItemMasterTypeEFI
                {
                    DataArea = new AcknowledgeItemMasterDataAreaTypeEFI
                    {
                        ItemMaster = new[]
                        {
                            new ItemMasterTypeEFI
                            {
                                actionCode = ActionCodeEnumerationTypeEFI.Rejected,
                                actionCodeSpecified = true,

                                Extension = new[]
                                {
                                    new  ItemMasterExtensionTypeEFI
                                    {
                                        ErrorInformation = new ErrorInformationTypeEFI
                                        {
                                            userMessage = "Invalid Item"
                                        }
                                    }
                                }
                            }
                        }
                    }
                })
            };

            // Act
            var result = await _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message);

            // Assert
            Assert.Equal("ItemMaster", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(456, IntegrationMessageAcknowledgeStatus.Failed, "Invalid Item"), Times.Once);
        }

        
    }
}
