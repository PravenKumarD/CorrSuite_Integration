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
    public class AcknowledgeFieldImportDataHandlerTests
    {
        private readonly Mock<ILogger<AcknowledgeFieldImportDataHandler>> _loggerMock;
        private readonly Mock<IAcknowledgeHandlerContextAccessor> _contextAccessorMock;
        private readonly Mock<IAckMessageRepo> _ackMessageRepoMock;
        private readonly AcknowledgeFieldImportDataHandler _handler;

        public AcknowledgeFieldImportDataHandlerTests()
        {
            _loggerMock = new Mock<ILogger<AcknowledgeFieldImportDataHandler>>();
            _ackMessageRepoMock = new Mock<IAckMessageRepo>();
            _contextAccessorMock = new Mock<IAcknowledgeHandlerContextAccessor>();

            var context = new AcknowledgeHandlerContext
            {
                AckMsgId = 456,
                AckMessageRepo = _ackMessageRepoMock.Object
            };

            _contextAccessorMock.Setup(ca => ca.Current).Returns(context);

            _handler = new AcknowledgeFieldImportDataHandler(
                _loggerMock.Object,
                _ackMessageRepoMock.Object,
                _contextAccessorMock.Object
            );
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenActionCodeIsAccepted()
        {
            // Arrange
            var payload = new AcknowledgeFieldTypeEFI
            {
                DataArea = new AcknowledgeFieldDataAreaTypeEFI
                {
                    Field = new[]
                    {
                        new FieldTypeEFI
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
            Assert.Equal("Fields", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                456,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Failed_WhenAnyFieldValueRejected()
        {
            // Arrange
            var payload = new AcknowledgeFieldTypeEFI
            {
                DataArea = new AcknowledgeFieldDataAreaTypeEFI
                {
                    Field = new[]
                    {
                        new FieldTypeEFI
                        {
                            FieldValue = new[]
                            {
                                new FieldValueTypeEFI
                                {
                                    actionCode = ActionCodeEnumerationTypeEFI.Rejected,
                                    actionCodeSpecified = true,
                                    Extension = new[]
                                    {
                                        new FieldValueExtensionTypeEFI
                                        {
                                            ErrorInformation = new ErrorInformationTypeEFI
                                            {
                                                userMessage = "Field rejected due to invalid value"
                                            }
                                        }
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
            Assert.Equal("Fields", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                456,
                IntegrationMessageAcknowledgeStatus.Failed,
                It.Is<string>(msg => msg.Contains("Field rejected due to invalid value"))),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenNoRejectedFieldValues()
        {
            // Arrange
            var payload = new AcknowledgeFieldTypeEFI
            {
                DataArea = new AcknowledgeFieldDataAreaTypeEFI
                {
                    Field = new[]
                    {
                        new FieldTypeEFI
                        {
                            FieldValue = new[]
                            {
                                new FieldValueTypeEFI
                                {
                                    actionCode = ActionCodeEnumerationTypeEFI.Accepted,
                                    actionCodeSpecified = true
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
            Assert.Equal("Fields", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                456,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }
    }
}
