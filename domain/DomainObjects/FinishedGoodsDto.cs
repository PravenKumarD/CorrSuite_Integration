using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;

public class DataTransactionDto : IPlantEntity
{
    [Key]
    public int TransactionLink { get; set; }

    public int TransactionType { get; set; }

    public DateTime? EventDateTime { get; set; }

    public int DataInt1 { get; set; }
    public int DataInt9 { get; set; }
    public int DataInt7 { get; set; }
    public int DataInt6 { get; set; }
    public string DataStr4 { get; set; }
}

public class FinishedGoodsDto
{
    public List<UnitDto> Unit { get; set; }
}

public class UnitDto : IPlantEntity
{
    public int TransactionLink { get; set; }
    public string DefaultSchemeAgencyID { get; set; }
    public string SpecID { get; set; }
    public string SpecDescription { get; set; }
    public string SpecNumber { get; set; }
    public object Cost { get; set; }
    public HeaderDto Header { get; set; }
    public FGOrderInfoDto OrderInfo { get; set; }
    public QuantitiesDto Quantities { get; set; }
    public UnitDressingInfoDto UnitDessingInfo { get; set; }
    public ManufacturingInfoDto ManufacturingInfo { get; set; }
    public UnitInfoDto UnitInfo { get; set; }
    public PalletInfoDto PalletInfo { get; set; }
}

public class HeaderDto
{
    public string FGStatus { get; set; }
    public string TransactionType { get; set; }
    public string WorkstationID { get; set; }
    public string LocationID { get; set; }
    public string WarehouseID { get; set; }
    public string PlantID { get; set; }
    public DateTime SendDate { get; set; }
}

public class FGOrderInfoDto
{
    public string OrderID { get; set; }
    public string PartID { get; set; }
    public string SplitNumber { get; set; }
    public string CustomerBillToID { get; set; }
    public string CustomerName { get; set; }
    public string CustomerShipToID { get; set; }
}

public class QuantitiesDto
{
    public int Sheets { get; set; }
    public double AreaPerPiece { get; set; }
    public double WeightPerPiece { get; set; }
    public int TotalQuantity { get; set; }
}

public class UnitDressingInfoDto
{
    public string StrappingPressure { get; set; }
    public string Pattern { get; set; }
    public string StrappingID { get;  set; }
}

public class ManufacturingInfoDto
{
    public string MachineID { get; set; }
    public int ConvertingStepNumber { get; set; }
    public string ShiftID { get; set; }
    public string CrewLeaderID { get; set; }
}

public class UnitInfoDto
{
    public string UniqueUnitID { get; set; }
    public DateTime CreatedDate { get; set; }
    public object ProductionDate { get; set; }
    public object PrintDate { get; set; }
    public string UnitType { get; set; }
    public string LoadNumber { get; set; }
    public string Barcode { get; set; }
    public int ItemsPerBundle { get; set; }
    public int BundlesOnUnit { get; set; }
    public string IsFinishedGoodPallet { get; set; }
    public string IsLastPallet { get; set; }
    public int IsReprinteded { get; set; }
    public int StacksPerUnit { get; set; }
    public string UnitOfMeasure { get; set; }
    public double PricePerThousand { get; set; }
    public DateTime? BatchExpiryDate { get; set; }
    public string BatchAttribute { get; set; }
}

public class PalletInfoDto
{


    public string PalletID { get; set; }
    public string PalletType { get; set; }
    public double PalletWidth { get; set; }
    public double PalletLength { get; set; }
    public double PalletOverallWidth { get; set; }
    public double PalletOverallLength { get; set; }
    public double PalletOverallHeight { get; set; }
    public int PalletQuantity { get; set; }
    public DateTime PalletCreatedDate { get; set; }
    public string PalletName { get;  set; }
}