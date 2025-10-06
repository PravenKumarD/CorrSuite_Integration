using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace corr.integration.common.model;

public class IntegrationMessageStatusRequest
{
    public string fusionid { get; set; }
    public IntegrationMessageSource? source { get; set; }
    public bool includeresponsepayload { get; set; } = false;
    public bool includerequestpayload { get; set; } = false;

}



public class EventResultDto
{

    [JsonPropertyName("fusionid")]
    public string fusionid { get; set; }

    [JsonPropertyName("correlationid")]
    public string correlationid { get; set; }

    [JsonPropertyName("sender")]
    public string sender { get; set; }

    [JsonPropertyName("receiver")]
    public string receiver { get; set; } = "CoreSuiteFusion";

    [JsonPropertyName("status")]
    public string status { get; set; }

    [JsonPropertyName("message")]
    public string message { get; set; }

    public string requestpayload { get; set; }
    public string responsepayload { get; set; }

    [JsonPropertyName("error")]
    public List<ErrorDetailDto> error { get; set; }
}



public class ErrorDetailDto
{
    [JsonPropertyName("field")]
    public string field { get; set; }

    [JsonPropertyName("errormessage")]
    public string errormessage { get; set; }
}


public class IntegrationMessageSource
{
    public string corelationid { get; set; }
    public string sendername { get; set; }


}

public class ErrorModal
{
    public string field { get; set; }
    public string errormessage { get; set; }

    public string path { get; set; }

}
public class ResponsePayload
{
    public ResponsePayload( )
    {
        Status = string.Empty;
        error = new List<ErrorModal>();
    }

    public ResponsePayload(string status)
    {
        Status = status;
        error = new List<ErrorModal>();
    }

    public string TransactionIndex { get; set; } = string.Empty;
    public string Status { get; set; }
    public List<ErrorModal> error { get; set; }
    public object data { get; set; }

    public bool IsError => error != null && error.Count > 0;
}

public class IntegrationMessageStatusResponse
{
    public string messagetypename { get; set; }
    public string source { get; set; }
    public string status { get; set; }
    public List<ErrorModal> errors { get; set; }
    public int retrycount { get; set; } = 0;
    public string? error { get; set; }
    public string corelationid { get; set; }
    public string fusionid { get; set; }
    public string? responsepayload { get; set; }
    public string? requestpayload { get; set; }
    public DateTime cdate { get; set; }
    public DateTime mdate { get; set; }
}