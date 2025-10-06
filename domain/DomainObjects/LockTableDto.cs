using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.domain;

public class LockTableDto: IPlantEntity {
    [JsonProperty("LockLink")]
    public int LockLink { get; set; }

    [JsonProperty("TableName")]
    public string? TableName { get; set; }    

    [JsonProperty("NodeLink")]
    public Int16 NodeLink { get; set; }  

    [JsonProperty("ApplicationID")]
    public int ApplicationID { get; set; }   

    [JsonProperty("DataInt1")]
    public int? DataInt1 { get; set; }    

    [JsonProperty("DataInt2")]
    public int? DataInt2 { get; set; }   

    [JsonProperty("DataInt3")]
    public int? DataInt3 { get; set; } 

    [JsonProperty("EventDateTime")]
    public DateTime? EventDateTime { get; set; }                   
   
}