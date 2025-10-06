using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class ImportEventHandlerStatusDto {
    [JsonProperty("Id")]
    public int Id { get; set; }
    [JsonProperty("Status")]
    public short Status { get; set; }
    [JsonProperty("RecordsProcessed")]
    public long RecordsProcessed { get; set; } = 0;
    [JsonProperty("LastMsgReceived")]
    public long LastMsgReceived { get; set; } = 0;
    [JsonProperty("Error")]
    public string Error { get; set; } = string.Empty;
    [JsonProperty("CDate")]
    public DateTime CDate { get; set; }
    [JsonProperty("MDate")]
    public DateTime MDate { get; set; }

    [JsonProperty("ImportEventHandler")]
    public ImportEventHandlerDto? ImportEventHandler { get; set; } = null;
}