using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.domain;

public class ConvertingMachinePerformanceDto : IPlantEntity
{
    [JsonProperty("ConvertingMachinePerformanceLink")]
    public int ConvertingMachinePerformanceLink { get; set; }

    [JsonProperty("MachineLink")]
    public int MachineLink { get; set; }

    [JsonProperty("PiecesCounted")]
    public int PiecesCounted { get; set; }

    [JsonProperty("Speed")]
    public int Speed { get; set; }

    [JsonProperty("OperationLink")]
    public int OperationLink { get; set; }

    [JsonProperty("EventDateTime")]
    public string? EventDateTime { get; set; }

    [JsonProperty("TaskID")]
    public string? TaskID { get; set; }

    [JsonProperty("MachineID")]
    public string? MachineID { get; set; }

    [JsonProperty("JobID")]
    public string? JobID { get; set; }

    [JsonProperty("OrderID")]
    public string? OrderID { get; set; }

    [JsonProperty("PartID")]
    public string? PartID { get; set; }

    [JsonProperty("SplitNumber")]
    public int SplitNumber { get; set; }

    [JsonProperty("OperationNo")]
    public int OperationNo { get; set; }

    [JsonProperty("OPSplitNumber")]
    public int OPSplitNumber { get; set; }

    [JsonProperty("RunStartDate")]
    public DateTime RunStartDate { get; set; }

    [JsonProperty("TotalCount")]
    public int? TotalCount { get; set; }

    [JsonProperty("GoodCount")]
    public int? GoodCount { get; set; }

    [JsonProperty("ImportStatus")]
    public string? ImportStatus { get; set; }

    [JsonProperty("RejectionReason")]
    public string? RejectionReason { get; set; }

    [JsonProperty("PiecesCountedIn")]
    public int? PiecesCountedIn { get; set; }

    [JsonProperty("PiecesGoodOut")]
    public int? PiecesGoodOut { get; set; }    

    [JsonProperty("PiecesWaste")]
    public int? PiecesWaste { get; set; }    

    [JsonProperty("ShiftLink")]
    public int? ShiftLink { get; set; }          

    [JsonProperty("DataInt2301")]
    public int? DataInt2301 { get; set; }

    [JsonProperty("DataInt2302")]
    public int? DataInt2302 { get; set; }

    [JsonProperty("DataInt2303")]
    public int? DataInt2303 { get; set; }

    [JsonProperty("DataInt2304")]
    public int? DataInt2304 { get; set; }            
}