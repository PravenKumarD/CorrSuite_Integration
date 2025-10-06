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
    public class AcknowledgeCustomerImportDataHandlerTests
    {
        private readonly Mock<ILogger<AcknowledgeFieldImportDataHandler>> _loggerMock;
        private readonly Mock<IAcknowledgeHandlerContextAccessor> _contextAccessorMock;
        private readonly Mock<IAckMessageRepo> _ackMessageRepoMock;

        private readonly AcknowledgeCustomerImportDataHandler _handler;

        public AcknowledgeCustomerImportDataHandlerTests()
        {
            _loggerMock = new Mock<ILogger<AcknowledgeFieldImportDataHandler>>();
            _contextAccessorMock = new Mock<IAcknowledgeHandlerContextAccessor>();
            _ackMessageRepoMock = new Mock<IAckMessageRepo>();

            _handler = new AcknowledgeCustomerImportDataHandler(
                _loggerMock.Object,
                _ackMessageRepoMock.Object,
                _contextAccessorMock.Object
            );
        }

        [Fact]
        public async Task ImportData_ShouldReturnCustomerEntityName()
        {
            // Arrange
            var message = new eFlowMessage
            {
                Payload = BODExtension.Serialize(new AcknowledgeCustomerPartyMasterTypeEFI
                {
                    DataArea = new AcknowledgeCustomerPartyMasterDataAreaTypeEFI
                    {
                        CustomerPartyMaster = new[]
                        {
                            new CustomerPartyMasterTypeEFI
                            {
                                actionCode = ActionCodeEnumerationTypeEFI.Accepted
                            }
                        }
                    }
                })
            };

            // Create real context and inject mocked repo
            var context = new AcknowledgeHandlerContext
            {
                AckMessageRepo = _ackMessageRepoMock.Object,
                AckMsgId = 123 // fake ID for test
            };

            _contextAccessorMock.Setup(c => c.Current).Returns(context);

            // Act
            var result = await _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message);

            // Assert
            Assert.Equal("Customer", result.EntityName);
            _ackMessageRepoMock.Verify(r =>
                r.UpdateAcknowledgementStatus(123,
                    IntegrationMessageAcknowledgeStatus.Accepted, string.Empty), Times.Once);
        }
        
        [Fact]
        public async Task ImportData_ShouldNotUpdateStatus_WhenContextIsNull()
        {
            // Arrange
            _contextAccessorMock.Setup(c => c.Current).Returns((AcknowledgeHandlerContext)null);

            var message = new eFlowMessage
            {
                Payload = BODExtension.Serialize(new AcknowledgeCustomerPartyMasterTypeEFI
                {
                    DataArea = new AcknowledgeCustomerPartyMasterDataAreaTypeEFI
                    {
                        CustomerPartyMaster = new[]
                        {
                            new CustomerPartyMasterTypeEFI
                            {
                                actionCode = ActionCodeEnumerationTypeEFI.Accepted
                            }
                        }
                    }
                })
            };

            // Act
            var result = await _handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message);

            // Assert
            Assert.Equal("Customer", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(It.IsAny<int>(),
                It.IsAny<IntegrationMessageAcknowledgeStatus>(), It.IsAny<string>()), Times.Never);
        }

    }
}
