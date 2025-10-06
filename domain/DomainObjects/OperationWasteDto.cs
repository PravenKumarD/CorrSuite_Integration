using Newtonsoft.Json;
using corr.integration.common;

namespace corr.integration.domain;

public class OperationWasteDto: IPlantEntity{

    [JsonProperty("OpWasteLink")]
    public int OpWasteLink { get; set; }

    [JsonProperty("OrderOpLink")]
    public int OrderOpLink { get; set; }

    [JsonProperty("WasteReasonLink")]
    public int WasteReasonLink { get; set; }

    [JsonProperty("WasteDateTime")]
    public DateTime WasteDateTime { get; set; }

    [JsonProperty("WasteCount")]
    public int WasteCount { get; set; }

    [JsonProperty("DataInt2301")]
    public int DataInt2301 { get; set; }

    [JsonProperty("LastEditDateTime")]
    public DateTime LastEditDateTime { get; set; }   

    [JsonProperty("Remarks")]
    public string Remarks { get; set; }

    [JsonProperty("DataStr2301")]
    public string DataStr2301 { get; set; }

    [JsonProperty("DataStr2302")]
    public string DataStr2302 { get; set; }    

    [JsonProperty("OpCode")]
    public string OpCode { get; set; }

    [JsonProperty("WasteCategory")]
    public Int16 WasteCategory { get; set; }    

}