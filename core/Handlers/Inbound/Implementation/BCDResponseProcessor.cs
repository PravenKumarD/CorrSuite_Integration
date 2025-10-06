using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace corr.integration.core.handler;

public class BCDResponseProcessor
{
    private readonly ILogger _logger;

    public BCDResponseProcessor(ILogger logger)
    {
        _logger = logger;
    }

    public BCDResponseBase? ParseBCDResponse<T>(string payload, string entityType) where T : BCDResponseBase, new()
    {
        try
        {
            // Parse the BCD response payload
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true,
                ReadCommentHandling = JsonCommentHandling.Skip
            };

            BCDResponseBase? bcdResponse = null;

            // Log the payload for debugging
            _logger.LogDebug($"BCD Response Payload: {payload}");

            // Check if it's the string format by looking for known patterns
            if (payload.Contains("scriptResult:") || payload.Contains("eFlowEventResponse:"))
            {
                // Parse the string format directly
                _logger.LogInformation("Detected BCD string format, parsing directly");
                bcdResponse = ParseBCDResponseFromString<T>(payload);
            }
            else
            {
                try
                {
                    // Try to deserialize as JSON
                    bcdResponse = JsonSerializer.Deserialize<T>(payload, jsonOptions);
                }
                catch (JsonException ex)
                {
                    // If JSON deserialization fails, log and try string parsing as fallback
                    _logger.LogWarning(ex, "Failed to parse as JSON, attempting string parsing as fallback");
                    bcdResponse = ParseBCDResponseFromString<T>(payload);
                }
            }

            if (bcdResponse != null)
            {
                // Process the BCD response to extract detailed information
                ProcessBCDResponse(bcdResponse);
                _logger.LogInformation($"Successfully processed {entityType} BCD response - Success: {bcdResponse.IsSuccess}, EntityId: {bcdResponse.EntityId}");
            }
            else
            {
                _logger.LogError($"BCD response deserialization returned null for {entityType}");
            }

            return bcdResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to parse BCD response for {entityType}");
            return null;
        }
    }

    private BCDResponseBase? ParseBCDResponseFromString<T>(string payload) where T : BCDResponseBase, new()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(payload))
            {
                _logger.LogWarning("Empty payload received for BCD response parsing");
                return null;
            }

            var response = new T();

            _logger.LogDebug($"Parsing BCD response string of length: {payload.Length}");
            _logger.LogDebug($"First 100 characters: {payload.Substring(0, Math.Min(100, payload.Length))}");

            // Extract scriptResult
            var scriptResultMatch = System.Text.RegularExpressions.Regex.Match(payload, @"scriptResult\s*:\s*(true|false)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (scriptResultMatch.Success)
            {
                response.ScriptResult = bool.Parse(scriptResultMatch.Groups[1].Value);
                _logger.LogDebug($"Extracted scriptResult: {response.ScriptResult}");
            }
            else
            {
                _logger.LogWarning("Could not extract scriptResult from payload");
            }

            // Extract Exception - capture everything between "Exception:" and the next field starting with a word followed by ":"
            var exceptionMatch = System.Text.RegularExpressions.Regex.Match(payload, @"Exception\s*:\s*(.*?)(?=\s+\w+FlowEventResponse:|$)", System.Text.RegularExpressions.RegexOptions.Singleline);
            if (exceptionMatch.Success)
            {
                response.Exception = exceptionMatch.Groups[1].Value.Trim();
                _logger.LogDebug($"Extracted exception: {response.Exception}");
            }

            // Extract eFlowEventResponse using the improved method
            var eflowStart = payload.IndexOf("eFlowEventResponse:");
            if (eflowStart >= 0)
            {
                var jsonStart = payload.IndexOf("::{", eflowStart);
                if (jsonStart >= 0)
                {
                    jsonStart += 2; // Skip the "::"
                    var braceCount = 0;
                    var jsonEnd = jsonStart;

                    for (int i = jsonStart; i < payload.Length; i++)
                    {
                        if (payload[i] == '{') braceCount++;
                        else if (payload[i] == '}') braceCount--;

                        if (braceCount == 0)
                        {
                            jsonEnd = i + 1;
                            break;
                        }
                    }

                    if (jsonEnd > jsonStart)
                    {
                        response.EFlowEventResponse = payload.Substring(jsonStart, jsonEnd - jsonStart);
                        _logger.LogDebug($"Extracted eFlowEventResponse JSON of length: {response.EFlowEventResponse.Length}");
                    }
                }
                else
                {
                    _logger.LogWarning("Found eFlowEventResponse but no :: delimiter");
                }
            }
            else
            {
                _logger.LogWarning("Could not find eFlowEventResponse in payload");
            }

            // Extract httpResponse
            var httpResponseMatch = System.Text.RegularExpressions.Regex.Match(payload, @"httpResponse\s*:\s*(HttpResponseProxy\{.*?\})", System.Text.RegularExpressions.RegexOptions.Singleline);
            if (httpResponseMatch.Success)
            {
                response.HttpResponse = httpResponseMatch.Groups[1].Value;
                _logger.LogDebug($"Extracted httpResponse: {response.HttpResponse?.Substring(0, Math.Min(100, response.HttpResponse.Length))}..");
            }

            // Extract httpRequest if present
            var httpRequestMatch = System.Text.RegularExpressions.Regex.Match(payload, @"httpRequest\s*:\s*(PATCH.*?)(?=\s*$)", System.Text.RegularExpressions.RegexOptions.Singleline);
            if (httpRequestMatch.Success)
            {
                response.HttpRequest = httpRequestMatch.Groups[1].Value.Trim();
                _logger.LogDebug($"Extracted httpRequest: {response.HttpRequest}");
            }

            _logger.LogInformation($"Successfully parsed BCD response - ScriptResult: {response.ScriptResult}, HasException: {!string.IsNullOrEmpty(response.Exception)}, HasEFlowEventResponse: {!string.IsNullOrEmpty(response.EFlowEventResponse)}");

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse BCD response from string format");
            return null;
        }
    }

    private void ProcessBCDResponse(BCDResponseBase bcdResponse)
    {
        try
        {
            // Step 1: Determine success from HTTP status code
            bcdResponse.IsSuccess = IsHttpResponseSuccessful(bcdResponse.HttpResponse);

            // Step 2: Extract JSON from eFlowEventResponse
            if (!string.IsNullOrEmpty(bcdResponse.EFlowEventResponse))
            {
                var jsonData = ExtractJsonFromEventResponse(bcdResponse.EFlowEventResponse);
                if (!string.IsNullOrEmpty(bcdResponse.EFlowEventResponse))
                {
                    try
                    {
                        var eventData = JsonSerializer.Deserialize<BCDEventResponseData>(bcdResponse.EFlowEventResponse, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true,
                            AllowTrailingCommas = true,
                            ReadCommentHandling = JsonCommentHandling.Skip
                        });

                        if (eventData != null)
                        {
                            if (bcdResponse.IsSuccess)
                            {
                                // Success: Extract entity ID
                                bcdResponse.EntityId = eventData.Id ?? string.Empty;
                                bcdResponse.Number = int.Parse(eventData.Number ?? "0");
                                _logger.LogInformation($"BCD Success - EntityId: {bcdResponse.EntityId}, Number: {eventData.Number}");
                            }
                            else
                            {
                                // Failure: Use error object as message
                                bcdResponse.ErrorMessage = eventData.Error?.ToString() ?? "Unknown error";
                                _logger.LogError($"BCD Failure - Error: {bcdResponse.ErrorMessage}");
                            }
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        _logger.LogWarning(jsonEx, $"Failed to parse extracted JSON: {jsonData.Substring(0, Math.Min(200, jsonData.Length))}...");
                        // Continue with fallback error handling
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to extract JSON from eFlowEventResponse");
                }
            }

            // Fallback error message if none extracted
            if (!bcdResponse.IsSuccess && string.IsNullOrEmpty(bcdResponse.ErrorMessage))
            {
                bcdResponse.ErrorMessage = bcdResponse.Exception ?? "BCD processing failed";
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to process BCD response");
            bcdResponse.IsSuccess = false;
            bcdResponse.ErrorMessage = "Failed to process BCD response";
        }
    }

    private bool IsHttpResponseSuccessful(string? httpResponse)
    {
        if (string.IsNullOrEmpty(httpResponse)) return false;

        // Look for HTTP/1.1 2xx status codes
        var statusMatch = System.Text.RegularExpressions.Regex.Match(httpResponse, @"HTTP/1\.1\s+(\d{3})");
        if (statusMatch.Success)
        {
            var statusCode = statusMatch.Groups[1].Value;
            return statusCode.StartsWith("2"); // 2xx = success
        }

        return false;
    }

    private string ExtractJsonFromEventResponse(string eventResponse)
    {
        // Extract JSON after the :: delimiter
        var jsonStart = eventResponse.IndexOf("::{");
        if (jsonStart >= 0)
        {
            jsonStart += 2; // Skip the "::"
            var braceCount = 0;
            var jsonEnd = jsonStart;

            for (int i = jsonStart; i < eventResponse.Length; i++)
            {
                if (eventResponse[i] == '{') braceCount++;
                else if (eventResponse[i] == '}') braceCount--;

                if (braceCount == 0)
                {
                    jsonEnd = i + 1;
                    break;
                }
            }

            if (jsonEnd > jsonStart)
            {
                return eventResponse.Substring(jsonStart, jsonEnd - jsonStart);
            }
        }

        return string.Empty;
    }
}

// Base class for BCD responses
public class BCDResponseBase
{
    [JsonPropertyName("scriptResult")]
    public bool ScriptResult { get; set; }

    [JsonPropertyName("Exception")]
    public string? Exception { get; set; }

    [JsonPropertyName("eFlowEventResponse")]
    public string? EFlowEventResponse { get; set; }

    [JsonPropertyName("httpResponse")]
    public string? HttpResponse { get; set; }

    [JsonPropertyName("httpRequest")]
    public string? HttpRequest { get; set; }

    // Derived properties for easier access
    [JsonIgnore]
    public bool IsSuccess { get; set; }

    [JsonIgnore]
    public string EntityId { get; set; } = string.Empty;

    [JsonIgnore]
    public int? Number { get; set; } = 0;

    [JsonIgnore]
    public string ErrorMessage { get; set; } = string.Empty;

    [JsonIgnore]
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}

public class BCDEventResponseData
{
    [JsonPropertyName("evtcls")]
    public string? Evtcls { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("error")]
    public object? Error { get; set; }

    // Add other properties as needed for success mapping
    [JsonPropertyName("vendorNumber")]
    public string? VendorNumber { get; set; }

    [JsonPropertyName("totalAmountIncludingTax")]
    public decimal? TotalAmountIncludingTax { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
}
