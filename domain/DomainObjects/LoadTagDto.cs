using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.domain;

public class LoadTagDto: IPlantEntity {
    [JsonProperty("LoadtagIdx")]
    public int LoadtagIdx { get; set; }
   
    [JsonProperty("LoadIdx")]
    public int LoadIdx { get; set; }

    [JsonProperty("LoadNumber")]
    public string LoadNumber { get; set; }

    [JsonProperty("TagNumber")]
    public int TagNumber { get; set; }

    [JsonProperty("SheetsPerload")]
    public int SheetsPerload { get; set; }

    [JsonProperty("StacksPerload")]
    public int StacksPerload { get; set; }  

    [JsonProperty("StationIdx")]
    public int StationIdx { get; set; }  

    [JsonProperty("LoadCreationTime")]
    public DateTime LoadCreationTime { get; set; }

    [JsonProperty("OrderID")]
    public string? OrderID { get; set; }

    [JsonProperty("PartID")]
    public string? PartID { get; set;} 

    [JsonProperty("SplitNumber")]
    public int SplitNumber { get; set; }  

    [JsonProperty("OperationNo")]
    public int OperationNo { get; set; }

    [JsonProperty("OPSplitNumber")]
    public int OPSplitNumber { get; set; }

    [JsonProperty("OperationLink")]
    public int OperationLink { get; set; }  

    [JsonProperty("OriginalOrderLink")]
    public int OriginalOrderLink { get; set; }

    [JsonProperty("Item")]
    public string? Item { get; set; }  

    [JsonProperty("TaskId")]
    public string? TaskId { get; set; }  

    [JsonProperty("AutoCountMachineId")]
    public string? AutoCountMachineId { get; set; }  

    [JsonProperty("Job")]
    public string? Job { get; set; }      

    [JsonProperty("Operation")]
    public string? Operation { get; set; } 

    [JsonProperty("Form")]
    public string? Form { get; set; } 

    [JsonProperty("RunQueue")]
    public string? RunQueue { get; set; } 

    [JsonProperty("MaterialTransactionId")]
    public string? MaterialTransactionId { get; set; } 

    [JsonProperty("PresetupWaste")]
    public double? PresetupWaste { get; set; } 

    [JsonProperty("DamageCodeId")]
    public string? DamageCodeId { get; set; }

    [JsonProperty("PlantID")]
    public string? PlantID { get; set; }

    [JsonProperty("StartDateTime")]
    public DateTime StartDateTime { get; set; }  

    [JsonProperty("EndDateTime")]
    public DateTime EndDateTime { get; set; }  

    [JsonProperty("GrossQuantity")]
    public double? GrossQuantity { get; set; }     

    [JsonProperty("RemainingQuantity")]
    public double? RemainingQuantity { get; set; }    

    [JsonProperty("RollId")]
    public string? RollId { get; set; }  

    [JsonProperty("MaterialId")]
    public string? MaterialId { get; set; } 

    [JsonProperty("EmployeeId")]  
    public string? EmployeeId { get; set; }

    [JsonProperty("CreateTransact")]  
    public bool CreateTransact { get; set; }  

    [JsonProperty("LoadTagStationStatus")]  
    public int LoadTagStationStatus { get; set; }   

    [JsonProperty("WasteComments")]
    public string? WasteComments { get; set; }    

    [JsonProperty("VendorTicketNumber")]
    public string? VendorTicketNumber { get; set; }                  

    [JsonProperty("ImportStatus")]
    public string? ImportStatus { get; set; } 

    [JsonProperty("RejectionReason")]
    public string? RejectionReason { get; set; }
}