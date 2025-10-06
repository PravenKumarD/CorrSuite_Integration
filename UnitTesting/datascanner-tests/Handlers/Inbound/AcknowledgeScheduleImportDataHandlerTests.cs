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
    public class AcknowledgeScheduleImportDataHandlerTests
    {
        private readonly Mock<ILogger<AcknowledgeFieldImportDataHandler>> _loggerMock;
        private readonly Mock<IAcknowledgeHandlerContextAccessor> _contextAccessorMock;
        private readonly Mock<IAckMessageRepo> _ackMessageRepoMock;
        private readonly AcknowledgeScheduleImportDataHandler _handler;

        public AcknowledgeScheduleImportDataHandlerTests()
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

            _handler = new AcknowledgeScheduleImportDataHandler(
                _loggerMock.Object,
                _ackMessageRepoMock.Object,
                _contextAccessorMock.Object
            );
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenAllSchedulesAccepted()
        {
            // Arrange
            var payload = new NotifyAcknowledgeScheduleTypeEFI
            {
                DataArea = new NotifyAcknowledgeScheduleDataAreaTypeEFI
                {
                    Schedule = new[]
                    {
                        new ScheduleTypeEFI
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
            Assert.Equal("Schedule", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Failed_WhenAnyScheduleRejected()
        {
            // Arrange
            var payload = new NotifyAcknowledgeScheduleTypeEFI
            {
                DataArea = new NotifyAcknowledgeScheduleDataAreaTypeEFI
                {
                    Schedule = new[]
                    {
                        new ScheduleTypeEFI
                        {
                            actionCode = ActionCodeEnumerationTypeEFI.Rejected,
                            actionCodeSpecified = true,
                            Extension = new[]
                            {
                                new ScheduleTypeExtensionTypeEFI
                                {
                                    ErrorInformation = new ErrorInformationTypeEFI
                                    {
                                        userMessage = "Schedule rejected due to invalid time slot"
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
            Assert.Equal("Schedule", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Failed,
                It.Is<string>(msg => msg.Contains("Schedule rejected due to invalid time slot"))),
                Times.Once);
        }

        [Fact]
        public async Task ImportData_ShouldReturn_Accepted_WhenNoSchedulesPresent()
        {
            // Arrange
            var payload = new NotifyAcknowledgeScheduleTypeEFI
            {
                DataArea = new NotifyAcknowledgeScheduleDataAreaTypeEFI
                {
                    Schedule = new ScheduleTypeEFI[] { }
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
            Assert.Equal("Schedule", result.EntityName);
            _ackMessageRepoMock.Verify(r => r.UpdateAcknowledgementStatus(
                789,
                IntegrationMessageAcknowledgeStatus.Accepted,
                It.IsAny<string>()),
                Times.Once);
        }
    }
}
