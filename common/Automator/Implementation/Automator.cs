using corr.integration.common.exception;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Reflection;
using System.Text;

namespace corr.integration.common.interceptor;

public class Automator<T>: IAutomator<T> where T : IPlantEntity
{
    private IHttpClientFactory _clientFactory;
    private HttpClient _client;
    private ILogger<Automator<T>> _logger;

    public Automator(IHttpClientFactory clientFactory, ILogger<Automator<T>> logger)
    {
        _clientFactory = clientFactory;
        _logger = logger;
        _client = _clientFactory.CreateClient("automator");
    }
    
    private void SanitizeObject(object obj)
    {
        if (obj == null) return;

        var type = obj.GetType();
        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.CanRead || !prop.CanWrite)
                continue;

            if (prop.PropertyType == typeof(string))
            {
                var value = prop.GetValue(obj) as string;
                if (!string.IsNullOrEmpty(value))
                {
                    prop.SetValue(obj, SanitizeValue(value));
                }
            }
            else if (!prop.PropertyType.IsPrimitive
                     && prop.PropertyType != typeof(decimal)
                     && prop.PropertyType != typeof(DateTime)
                     && !prop.PropertyType.IsEnum
                     && prop.PropertyType != typeof(Guid))
            {
                var nestedObj = prop.GetValue(obj);
                if (nestedObj != null)
                {
                    // Handle collections (arrays, lists, etc.)
                    if (nestedObj is System.Collections.IEnumerable enumerable && !(nestedObj is string))
                    {
                        foreach (var item in enumerable)
                        {
                            if (item != null)
                            {
                                SanitizeObject(item);
                            }
                        }
                    }
                    else
                    {
                        SanitizeObject(nestedObj);
                    }
                }
            }
        }
    }

    private string SanitizeValue(string input)
    {
     return input
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
    }

    public async Task<AutomatorResponse<T>> AskAutomator(AutomatorRequest<T> request)
    {
        string status = string.Empty;
        try {
            foreach (var item in request.Data)
            {
                SanitizeObject(item.Data);
            }
            var requestJson = JsonConvert.SerializeObject(request);
            var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("automator/processEvent", content);
            status = response.StatusCode.ToString();
            response.EnsureSuccessStatusCode();
            var responseStream = await response.Content.ReadAsStringAsync();
            var automatorResponse = JsonConvert.DeserializeObject<AutomatorResponse<T>>(responseStream);
            if (automatorResponse == null)
            {
                throw new IntegrationError("Automator response is null. Please check the Automator service.", ErrorCode.AUTOMATOR_RESPONDED_NULL);
            }
            if (!string.IsNullOrEmpty(automatorResponse?.ProcessEventError))
            {
                throw new IntegrationError(automatorResponse.ProcessEventError, ErrorCode.AUTOMATOR_RESPONDED_ERROR);
            }
            if (automatorResponse?.EventResults != null && automatorResponse?.EventResults.Length > 0 && automatorResponse.EventResults[0].Error != null)
            {
                throw new IntegrationError(automatorResponse.EventResults[0].Error, ErrorCode.AUTOMATOR_RESPONDED_ERROR);
            }
            if (automatorResponse?.EventResults != null && automatorResponse?.EventResults.Length > 0) {
                string? bodBase64 = automatorResponse.EventResults[0].Event?.BOD;
                if (!string.IsNullOrEmpty(bodBase64)) {
                    byte[] bodBytes = Convert.FromBase64String(bodBase64);
                    string bodXml = Encoding.UTF8.GetString(bodBytes);
                    automatorResponse.EventResults[0].Event.BOD = bodXml;
                }
            } else {
                // throw new IntegrationError("Automator response is null. Please check the Automator service.", ErrorCode.AUTOMATOR_RESPONDED_BLANK);
                _logger.LogInformation("Automator response is null. Done with all Data mostly.");
            }
            return automatorResponse;
        } catch (HttpRequestException reqEx) {
            _logger.LogError(reqEx, "Automator request failed: {status}", status);
            throw new IntegrationError($"Failures status code from Automator {status}", reqEx, ErrorCode.AUTOMATOR_RESPONDED_WITH_ERROR);
        } catch (IntegrationError iex) {
            throw;
        } catch (Exception ex) {
            _logger.LogError(ex, "Automator request failed: {status}", status);
            throw new IntegrationError($"Failures status code from Automator", ex, ErrorCode.AUTOMATOR_RESPONDED_WITH_ERROR);
        }
    }

    public async Task<AutomatorResponse<T>> SendToAutomator(AutomatorRequest<T> request) {
        return await this.AskAutomator(request);
    }
}