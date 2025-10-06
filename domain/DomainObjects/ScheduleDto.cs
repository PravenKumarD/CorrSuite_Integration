using Newtonsoft.Json;
using corr.integration.common;
namespace corr.integration.domain;

public class ScheduleDto : IPlantEntity
{
    [JsonProperty("OrderID")]
    public string OrderID { get; set; }

    [JsonProperty("OrderLink")]
    public int OrderLink { get; set; }

    [JsonProperty("CustID")]
    public string CustID { get; set; }

    [JsonProperty("CustomerLink")]
    public int CustomerLink { get; set; }

    [JsonProperty("CustomerName")]
    public string CustomerName { get; set; }

    [JsonProperty("CustomerShortName")]
    public string CustomerShortName { get; set; }

    [JsonProperty("Quantity")]
    public int Quantity { get; set; }

    [JsonProperty("SpecialInstructions")]
    public string SpecialInstructions { get; set; }

    [JsonProperty("SpecID")]
    public string SpecID { get; set; }

    [JsonProperty("SpecLink")]
    public int SpecLink { get; set; }

    [JsonProperty("CustItemID")]
    public string CustItemID { get; set; }

    [JsonProperty("Flute")]
    public string Flute { get; set; }

    [JsonProperty("GradeID")]
    public string GradeID { get; set; }

    [JsonProperty("StyleCode")]
    public string StyleCode { get; set; }

    [JsonProperty("BlankWidth")]
    public double BlankWidth { get; set; }

    [JsonProperty("BlankLength")]
    public double BlankLength { get; set; }

    [JsonProperty("ItemWidth")]
    public double ItemWidth { get; set; }

    [JsonProperty("ItemLength")]
    public double ItemLength { get; set; }

    [JsonProperty("ItemDepth")]
    public double ItemDepth { get; set; }

    [JsonProperty("SheetWidth")]
    public double SheetWidth { get; set; }

    [JsonProperty("SheetLength")]
    public double SheetLength { get; set; }

    [JsonProperty("Station1")]
    public string Station1 { get; set; }

    [JsonProperty("Station2")]
    public string Station2 { get; set; }

    [JsonProperty("Station3")]
    public string Station3 { get; set; }

    [JsonProperty("OrderType")]
    public int OrderType { get; set; }

    [JsonProperty("DueDateTime")]
    public DateTime DueDateTime { get; set; }

    [JsonProperty("LateProductionDateTime")]
    public DateTime LateProductionDateTime { get; set; }

    [JsonProperty("CurrentDateTime")]
    public DateTime CurrentDateTime { get; set; }

    [JsonProperty("CorrStopDateTime")]
    public DateTime? CorrStopDateTime { get; set; }

    [JsonProperty("CorrEndOfSchedule")]
    public DateTime CorrEndOfSchedule { get; set; }

    [JsonProperty("SetupID")]
    public string SetupID { get; set; }   

    [JsonProperty("StartSetupDateTime")]
    public DateTime StartSetupDateTime { get; set; }

    [JsonProperty("StartRunDateTime")]
    public DateTime StartRunDateTime { get; set; }

    [JsonProperty("EndRunDateTime")]
    public DateTime EndRunDateTime { get; set; }

    [JsonProperty("SchPrimaryID")]
    public string SchPrimaryID { get; set; }

    [JsonProperty("SchSystemConfig")]
    public string SchSystemConfig { get; set; }

    [JsonProperty("SchWorkCenter")]
    public string SchWorkCenter { get; set; }

    [JsonProperty("SchJobID")]
    public string SchJobID { get; set; }

    [JsonProperty("SchFormID")]
    public string SchFormID { get; set; }   

    [JsonProperty("SchTaskID")]
    public string SchTaskID { get; set; }  

    [JsonProperty("TransactionLink")]
    public int TransactionLink { get; set; }  

    [JsonProperty("Dataint1")]
    public string Dataint1 { get; set; }  

    public List<ExportData<ScheduleDto>> Schedules { get; set; }  = new List<ExportData<ScheduleDto>>();  
}