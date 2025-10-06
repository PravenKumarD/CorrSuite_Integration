using System.Text.Json;
using corr.integration.common.exception;

namespace corr.integration.common;

public class IntegrationError: Exception {
    private static JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            IgnoreReadOnlyProperties = true
        };
    public IntegrationError(string Message, ErrorCode Code) : base(Message) {
        this.Code = Code;
        this.ErrorMessage = Message;
    }
    public IntegrationError(string Message, Exception Inner, ErrorCode Code) : base(Message, Inner) {
        this.Code = Code;
        this.ErrorMessage = Message;
    }
    public IntegrationError(ErrorCode Code) {
        this.Code = Code;
        this.ErrorMessage = string.Empty;
    }
    public ErrorCode Code { get; set; }
    public string ErrorMessage { get; set; }

    public override string ToString() {
        return JsonSerializer.Serialize(this, options);
    }
}