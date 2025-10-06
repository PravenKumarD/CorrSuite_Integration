using corr.integration.common.interceptor;
using corr.integration.domain;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using System.Net;
using System.Reflection;
using System.Text;

namespace corr.integration.common.Tests.Interceptor
{
    public class AutomatorTests
    {
        private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
        private readonly Mock<ILogger<Automator<MachineDto>>> _loggerMock;

        public AutomatorTests()
        {
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();
            _loggerMock = new Mock<ILogger<Automator<MachineDto>>>();
        }

        private HttpClient CreateHttpClient(HttpResponseMessage response)
        {
            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(response);

            return new HttpClient(handler.Object);
        }

        [Fact]
        public async Task AskAutomator_ReturnsValidResponse_WhenSuccess()
        {
            // Arrange
            var automatorResponse = new AutomatorResponse<MachineDto>
            {
                EventResults = new[]
                {
                    new EventResults<MachineDto>
                    {
                        Event = new Event<MachineDto> { BOD = Convert.ToBase64String(Encoding.UTF8.GetBytes("<xml>test</xml>")) }
                    }
                }
            };

            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonConvert.SerializeObject(automatorResponse), Encoding.UTF8, "application/json")
            };

            var client = CreateHttpClient(httpResponse);
            client.BaseAddress = new Uri("http://localhost/");

            _httpClientFactoryMock.Setup(f => f.CreateClient("automator")).Returns(client);

            var automator = new Automator<MachineDto>(_httpClientFactoryMock.Object, _loggerMock.Object);

            var request = new AutomatorRequest<MachineDto>
            {
                Data = new List<ExportData<MachineDto>>
                {
                    new ExportData<MachineDto>
                    {
                        Data = new MachineDto
                        {
                            PlantId = "Plant001",
                            EntityId = "Machine001"
                        }
                    }
                }
            };


            // Act
            var result = await automator.AskAutomator(request);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.EventResults);
            Assert.Contains("<xml>test</xml>", result.EventResults[0].Event.BOD);
        }

        [Fact]
        public async Task AskAutomator_ThrowsIntegrationError_WhenResponseIsNull()
        {
            // Arrange
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("null", Encoding.UTF8, "application/json")
            };

            var client = CreateHttpClient(httpResponse);
            client.BaseAddress = new Uri("http://localhost/");
            _httpClientFactoryMock.Setup(f => f.CreateClient("automator")).Returns(client);

            var automator = new Automator<MachineDto>(_httpClientFactoryMock.Object, _loggerMock.Object);

            var request = new AutomatorRequest<MachineDto>
            {
                Data = new List<ExportData<MachineDto>>
                {
                    new ExportData<MachineDto>
                    {
                        Data = new MachineDto
                        {
                            PlantId = "Plant001",
                            EntityId = "Machine001"
                        }
                    }
                }
            };

            // Act & Assert
            await Assert.ThrowsAsync<IntegrationError>(() => automator.AskAutomator(request));
        }

        [Fact]
        public async Task AskAutomator_ThrowsIntegrationError_WhenHttpFails()
        {
            // Arrange
            var httpResponse = new HttpResponseMessage(HttpStatusCode.InternalServerError);
            var client = CreateHttpClient(httpResponse);
            client.BaseAddress = new Uri("http://localhost/");
            _httpClientFactoryMock.Setup(f => f.CreateClient("automator")).Returns(client);

            var automator = new Automator<MachineDto>(_httpClientFactoryMock.Object, _loggerMock.Object);

            var request = new AutomatorRequest<MachineDto>
            {
                Data = new List<ExportData<MachineDto>>
                {
                    new ExportData<MachineDto>
                    {
                        Data = new MachineDto
                        {
                            PlantId = "Plant001",
                            EntityId = "Machine001"
                        }
                    }
                }
            };

            // Act & Assert
            await Assert.ThrowsAsync<IntegrationError>(() => automator.AskAutomator(request));
        }

        
        [Fact]
        public void SanitizeObject_ReplacesSpecialCharacters()
        {
         // Arrange
         var client = CreateHttpClient(new HttpResponseMessage(HttpStatusCode.OK));
        _httpClientFactoryMock.Setup(f => f.CreateClient("automator")).Returns(client);

        var automator = new Automator<MachineDto>(_httpClientFactoryMock.Object, _loggerMock.Object);

        // MachineID with special XML chars
        var entity = new MachineDto { MachineID = "A&B<C>'\"" };

        // Act - call private SanitizeObject using reflection
        var method = typeof(Automator<MachineDto>)
            .GetMethod("SanitizeObject", BindingFlags.NonPublic | BindingFlags.Instance);
        method.Invoke(automator, new object[] { entity });

        // Assert - verify replacements
        Assert.Equal("A&amp;B&lt;C&gt;&apos;&quot;", entity.MachineID);
        }
    }
}
