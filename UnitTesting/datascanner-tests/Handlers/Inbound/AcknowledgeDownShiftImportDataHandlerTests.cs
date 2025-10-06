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

namespace corr.integration.core.tests.handler
{
    public class AcknowledgeDownShiftImportDataHandlerTests
    {
        private readonly Mock<ILogger<AcknowledgeDownShiftImportDataHandler>> _loggerMock;
        private readonly Mock<IAcknowledgeHandlerContextAccessor> _contextAccessorMock;
        private readonly Mock<IAckMessageRepo> _ackMessageRepoMock;
        private readonly AcknowledgeDownShiftImportDataHandler _handler;

        public AcknowledgeDownShiftImportDataHandlerTests()
        {
            _loggerMock = new Mock<ILogger<AcknowledgeDownShiftImportDataHandler>>();
            _ackMessageRepoMock = new Mock<IAckMessageRepo>();
            _contextAccessorMock = new Mock<IAcknowledgeHandlerContextAccessor>();
            
            var context = new AcknowledgeHandlerContext
            {
                AckMsgId = 123,
                AckMessageRepo = _ackMessageRepoMock.Object
            };

            _contextAccessorMock.Setup(ca => ca.Current).Returns(context);

            

            _handler = new AcknowledgeDownShiftImportDataHandler(
                _loggerMock.Object,
                _ackMessageRepoMock.Object,
                _contextAccessorMock.Object
            );
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenNoRejectedAction()
        {
            // Arrange
            var payload = new AcknowledgeMaintenanceOrderTypeEFI
            {
                DataArea = new AcknowledgeMaintenanceOrderDataAreaTypeEFI
                {
                    MaintenanceOrder = new[]
                    {
                        new MaintenanceOrderTypeEFI
                        {
                            MaintenanceOrderHeader = new MaintenanceOrderHeaderTypeEFI
                            {
                                actionCode = ActionCodeEnumerationTypeEFI.Accepted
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
            Assert.Equal("Downshift", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                123,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Failed_WhenRejectedAction()
        {
            // Arrange
            var payload = new AcknowledgeMaintenanceOrderTypeEFI
            {
                DataArea = new AcknowledgeMaintenanceOrderDataAreaTypeEFI
                {
                    MaintenanceOrder = new[]
                    {
                        new MaintenanceOrderTypeEFI
                        {
                            MaintenanceOrderHeader = new MaintenanceOrderHeaderTypeEFI
                            {
                                actionCode = ActionCodeEnumerationTypeEFI.Rejected,
                                actionCodeSpecified = true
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
            Assert.Equal("Downshift", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                123,
                IntegrationMessageAcknowledgeStatus.Failed,
                It.IsAny<string>()),
                Times.Once);
        }
    }
}
