using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class InventoryBalanceDto: IPlantEntity 
{
    [Key]
    public int LoadtagIdx { get; set; }

    public int Transactionlink { get; set; }

    public int TagNumber { get; set; }

    public string OrderID { get; set; }

    public string PartID { get; set; }

    public string ControllerOrderID { get; set; }

    public string SpecID { get; set; }

    public string PlantId { get; set; }

    public int OperationNo { get; set; }

    public string Description { get; set; }

    public string MachineId { get; set; }

    public decimal SheetsPerLoad { get; set; }
    
    public string ItemPrimaryID { get; set; }

    public int CommittedOperationLink { get; set; }

    public int CommittedOperationNo { get; set; }

    public int orderlink { get; set; }

    public int opmachinelink { get; set; }

    public int OPState { get; set; }

    public int PreviousOperationNo { get; set; }

    public int PreviousOperationLink { get; set; }

    public int ProducedByOperationNo { get; set; }

    public int stationidx { get; set; }

    public int Status { get; set; }

    public int LocationType { get; set; }

    public string StationName { get; set; }

    public string Setting {get; set;}
    
    public int SeqNumber {get; set;}   

}