using com.efi.eflow.netclient.data;
using core.Extensions;
using corr.integration.common.exception;
using corr.integration.core.handler;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

public class ReceiveItemDataHandlerTests
{
    private readonly Mock<ILogger<ReceiveItemDataHandler>> _loggerMock = new();
    private readonly Mock<ILoadTagRepo> _repoMock = new();
    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;

    public ReceiveItemDataHandlerTests()
    {
        // Mock IConfiguration
        var inMemorySettings = new Dictionary<string, string>
        {
            { "PrintQueueAPIURL", "http://fake-print-service" }
        };
        _config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings!)
            .Build();

        // Fake HttpMessageHandler
        var handler = new FakeHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("Printed OK")
        });
        _httpClient = new HttpClient(handler);
    }

    [Fact]
    public async Task ImportData_ShouldReturn_ValidImportRetValue()
    {
        // Arrange
        var loadTagDto = new LoadTagDto
        {
            TaskId = "123-ABC_1-45_2", // Correct format
            AutoCountMachineId = "MC01",
            TagNumber = 99999999
        };

        _repoMock.Setup(r => r.CreateOrUpdateLoadTag(It.IsAny<List<LoadTagDto>>()))
                 .ReturnsAsync(new List<LoadTagDto> { loadTagDto });

        var handler = new ReceiveItemDataHandler(
            _loggerMock.Object,
            _repoMock.Object,
            _httpClient,
            _config
        );

        var message = new eFlowMessage
        {
            BODID = "BOD123",
            Payload = TestPayloadBuilder.BuildValidReceiveItemPayload()
        };

        // Act
        var result = await handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message);

        // Assert
        Assert.Equal("ItemReceipts", result.EntityName);
        Assert.Equal("912345", result.Pkey1);
        Assert.Equal("Accepted", result.Extra["status"]);
        _repoMock.Verify(r => r.CreateOrUpdateLoadTag(It.IsAny<List<LoadTagDto>>()), Times.Once);
    }

    [Fact]
    public async Task ImportData_ShouldThrow_WhenTaskIdInvalidFormat()
    {
        // Arrange
        var badPayload = TestPayloadBuilder.BuildReceiveItemPayloadWithTaskId("BAD_FORMAT");
        var handler = new ReceiveItemDataHandler(
            _loggerMock.Object,
            _repoMock.Object,
            _httpClient,
            _config
        );

        var message = new eFlowMessage
        {
            BODID = "BOD999",
            Payload = badPayload
        };

        // Act & Assert
        await Assert.ThrowsAsync<CorrIntgBizException>(() =>
            handler.ImportData(new ImportEventListenerDto(), new ImportEventHandlerDto(), message)
        );
    }
}

internal class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpResponseMessage _response;

    public FakeHttpMessageHandler(HttpResponseMessage response)
    {
        _response = response;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(_response);
    }
}

internal static class TestPayloadBuilder
{
    public static string BuildValidReceiveItemPayload(
        string taskId = "123-ABC_1-45_2", // exact format expected by handler
        string trackingId = "TRK12345",
        string machineId = "MC01",
        decimal quantity = 100,
        string itemId = "ITEM1",
        string jobId = "JOB1",
        string formId = "FORM1"
    )
    {
        var receiveItemLine = new ReceiveItemLineTypeEFI
        {
            ItemInstance = new[]
            {
                new ItemInstanceTypeEFI
                {
                    Packaging = new[]
                    {
                        new PackagingTypeEFI
                        {
                            Quantity = new[]
                            {
                                new QuantityTypeEFI { Value = quantity }
                            },
                            Extension = new PackagingExtensionTypeEFI[]
                            {
                                new PackagingExtensionTypeEFI
                                {
                                    IDSet = new IDSetTypeEFI[]
                                    {
                                        new IDSetTypeEFI
                                        {
                                            idSetType = IDSetEnumerationTypeEFI.Tracking,
                                            ID = new IDTypeEFI[] { new IDTypeEFI { Value = trackingId } }
                                        },
                                        new IDSetTypeEFI
                                        {
                                            idSetType = IDSetEnumerationTypeEFI.CostCenter,
                                            ID = new IDTypeEFI[] { new IDTypeEFI { Value = machineId } }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            },
            Extension = new ReceiveItemLineExtensionTypeEFI[]
            {
                new ReceiveItemLineExtensionTypeEFI
                {
                    IDSet = new IDSetTypeEFI[]
                    {
                        new IDSetTypeEFI
                        {
                            idSetType = IDSetEnumerationTypeEFI.Operation,
                            ID = new IDTypeEFI[] { new IDTypeEFI { schemeAgencyID = SchemeAgencyEnumerationTypeEFI.PLM, schemeAgencyIDSpecified = true, Value = taskId } }
                        },
                        new IDSetTypeEFI
                        {
                            idSetType = IDSetEnumerationTypeEFI.Item,
                            ID = new IDTypeEFI[] { new IDTypeEFI { schemeAgencyID = SchemeAgencyEnumerationTypeEFI.PLM,schemeAgencyIDSpecified = true, Value = itemId } }
                        },
                        new IDSetTypeEFI
                        {
                            idSetType = IDSetEnumerationTypeEFI.Job,
                            ID = new IDTypeEFI[] { new IDTypeEFI { schemeAgencyID = SchemeAgencyEnumerationTypeEFI.PLM, schemeAgencyIDSpecified = true,Value = jobId } }
                        },
                        new IDSetTypeEFI
                        {
                            idSetType = IDSetEnumerationTypeEFI.Form,
                            ID = new IDTypeEFI[] { new IDTypeEFI { schemeAgencyID = SchemeAgencyEnumerationTypeEFI.PLM, schemeAgencyIDSpecified = true,Value = formId } }
                        }
                    }
                }
            }
        };

        var process = new ProcessReceiveItemTypeEFI
        {
            DataArea = new ProcessReceiveItemDataAreaTypeEFI
            {
                ReceiveItem = new[] { new ReceiveItemTypeEFI { ReceiveItemLine = new[] { receiveItemLine } } }
            }
        };

        return BODExtension.Serialize(process);
    }

    public static string BuildReceiveItemPayloadWithTaskId(string taskId)
    {
        return BuildValidReceiveItemPayload(taskId: taskId);
    }
}
