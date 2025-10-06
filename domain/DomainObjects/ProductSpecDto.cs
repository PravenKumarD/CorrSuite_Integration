using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using corr.integration.common;

namespace corr.integration.domain;

public class ProductSpecQueryDto : IPlantEntity
{
    [Key]
    public int ProductLink { get; set; }

    public string SpecID { get; set; }
    
}

public class ProductSpecDto : SyncEntityDto
{       

    [JsonIgnore]
    public int ProductLink { get; set; }
    public ItemSpecDto ItemSpec { get; set; }
    public List<SpecOperationDto> Operations { get; set; }
}

public class ItemSpecDto
{
    public string ItemID { get; set; }
    public int Purchased { get; set; }
    public int Sold { get; set; }
    public List<SpecificationDto> Specification { get; set; }
    public ProductDto Product { get; set; }
    public List<DocumentDto> Documents { get; set; }
    public List<BOMDto> BOM { get; set; }
    public List<ToolDto> Tools { get; set; }
}

public class SpecificationDto
{
    public string ID { get; set; }
    public ItemSpecCustomerDto Customer { get; set; }
    public int Number { get; set; }
    public int Revision { get; set; }
    public CodeDescriptionDto Status { get; set; }

    public List<EstimateDto> Estimate { get; set; }
}

public class EstimateDto
{
    public int DeliverySpecLink { get; set; } 
    public int Revision { get; set; }
    public string Status { get; set; }
    public string Currency { get; set; }
    public SOCustomerDto CustomerShipTo { get; set; }
    public PalletisationDto Palletisation { get; set; }
    public List<EstimateQuantityDto> Quantity { get; set; }



}

public class PalletisationDto
{
    public string UnitizingTypeID { get; set; }
    public int UnitizingTypeLink { get; set; }
    public List<PartUnitizingDto> PartUnitizing { get; set; }
    public double Caliper { get; set; }
    public int ItemsPerBundle { get; set; }
    public string? StackingPattern { get; set; }
    public int? BundlesPerLayerWidth { get; set; }
    public int? BundlesPerLayerLength { get; set; }
    public int? BundlesPerLayer { get; set; }
    public int? LayersPerUnit { get; set; }
    public int? MaxUnitStack { get; set; }
    public double? Width { get; set; }
    public int? ProductRevisionLink { get; set; }
    public double? Length { get; set; }
    public double? UnitHeight { get; set; }
    public int? ItemsPerLayer { get; set; }
    public int? ItemsPerUnit { get; set; }
    public int? ItemsPerUnitForSheet { get; set; }
    public double? MinAllowedUnderHang { get; set; }
    public double? MaxAllowedOverHang { get; set; }
    public double? CalculatedMinUnderHang { get; set; }
    public double? CalculatedMaxOverHang { get; set; }
    public bool DoNotUseOverHang { get; set; }
    public bool RestrictSave { get; set; }
    public string? PalletWarning { get; set; }
    public int? NumberOfStrapsAcrossTheLoad { get; set; }
    public int? NumberOfStrapsWithTheLoad { get; set; }
    public double? Hours { get; set; }
    public bool DoneOnTheForm { get; set; }
}

public class PartUnitizingDto
{
    public string UnitizingTypeID { get; set; }
    public int UnitizingTypeLink { get; set; }
    public PartUnitizingDto[] PartUnitizing { get; set; } 
    public double Caliper { get; set; }
    public int ItemsPerBundle { get; set; }
    public string StackingPattern { get; set; }
    public int? BundlesPerLayerWidth { get; set; }
    public int? BundlesPerLayerLength { get; set; }
    public int? BundlesPerLayer { get; set; }
    public int? LayersPerUnit { get; set; }
    public int? MaxUnitStack { get; set; }
    public double? Width { get; set; }
    public int? ProductRevisionLink { get; set; }
    public double? Length { get; set; }
    public double? UnitHeight { get; set; }
    public int? ItemsPerLayer { get; set; }
    public int? ItemsPerUnit { get; set; }
    public int? ItemsPerUnitForSheet { get; set; }
    public double? MinAllowedUnderHang { get; set; }
    public double? MaxAllowedOverHang { get; set; }
    public double? CalculatedMinUnderHang { get; set; }
    public double? CalculatedMaxOverHang { get; set; }
    public bool DoNotUseOverHang { get; set; }
    public bool RestrictSave { get; set; }
    public string PalletWarning { get; set; }
    public int? NumberOfStrapsAcrossTheLoad { get; set; }
    public int? NumberOfStrapsWithTheLoad { get; set; }
    public double? Hours { get; set; }
    public bool DoneOnTheForm { get; set; }
}

public class PackagingMaterialsDto
{
    public string BOM { get; set; }
}

public class PackagingPropertiesDto
{
    public string Strapping { get; set; }
    public string CornerProtection { get; set; }
    public string PalletCover { get; set; }
}

public class EstimateQuantityDto
{   
    public int? EstimateLink { get; set; }
    public string EstimateName { get;  set; }
    public int? Quantity { get; set; }
    public string CostUOM { get; set; }
    public double? Cost { get;  set; }
    public string PriceUOM { get; set; }
    public double? PriceFixed { get;  set; }
    public double? PriceVariable { get;  set; }
    public double? Price { get;  set; }
    public string AdditionalCosts { get; set; }
    public DateTime EffectiveDateStart { get;  set; }
    public DateTime? EffectiveDateEnd { get;  set; }
    public string CostModelGroupName { get;  set; }
    public string PricingStrategy { get;  set; }
    public object PricingStrategyKey { get;  set; }

    public int PriceApprovedStatus { get;  set; }
    public string PriceApprovedStatusKey { get;  set; }
    public List<RouteDto> Routes { get; set; }

    //public List<ReportCost> Costs { get; set; }
}


public class RouteDto
{
    public string Name { get; set; }
    public double RouteUtilisationPercentage { get; set; }
    public double? Cost { get; set; }
    public double? CostPerThousand { get; set; }
    public string CostPerArea { get; set; }
    public List<SpecMachineDto> Machines { get; set; }
}

public class SpecMachineDto
{
    public string? Name { get; set; }
    public string? Type { get; set; }
    public List<string> Operations { get; set; }
    public decimal SetTimeMins { get; set; }
    public decimal RunTimeMins { get; set; }
    public decimal TotalTime { get; set; }
    public int? NumberIn { get; set; }
    public int? NumberOut { get; set; }
    public int? NumberUp { get; set; }
    public int? OutputProjectedWaste { get; set; }
    public int? OutputCostedWaste { get; set; }
    public RunningCostDto RunningCost { get; set; }
    public List<ToolDto> Tools { get; set; }
    public List<InputMaterialDto> InputMaterials { get; set; }
    public List<OutputMaterialDto> OutputMaterials { get; set; }
    public int? SetupWaste { get;  set; }
    public int? RunWaste { get;  set; }
}

public class RunningCostDto
{
    public double TotalCost { get;  set; }
    public double? LaborCost { get;  set; }
    public double? MaterialCost { get;  set; }
    public double? Overhead { get;  set; }
}

public class InputMaterialDto
{
    public string Type { get; set; }
    public string ID { get; set; }
    public double QtyRequired { get; set; }
    public string ConsumptionUOM { get; set; }
    public double? EstimatedWaste { get; set; }
    public string WasteUOM { get; set; }
}

public class OutputMaterialDto
{
    public string OutputMaterialID { get; set; }
    public string Type { get; set; }
    public string Qty { get; set; }
    public string ConsumptionUOM { get; set; }
    public decimal EstimatedWaste { get; set; }
    public string WasteUOM { get; set; }
}


public class ProductDto
{
    public CodeDescriptionDto ProductStyle { get; set; }
    public string MeasuringSystem { get; set; }
    public DimensionsDto Dimensions { get; set; }
    public MaterialDto Material { get; set; }
    public PrintingDto Printing { get; set; }
    public List<CoatingDto> Coatings { get; set; }
    public ManufacturingDto Manufacturing { get; set; }
    public PackagingDto Packaging { get; set; }
}


public class BoardDimensionsDto
{
    public ItemSpecQuantityDto Width { get; set; }
    public ItemSpecQuantityDto Length { get; set; }

}
public class DimensionsDto
{
    public ItemSpecQuantityDto Width { get; set; }
    public ItemSpecQuantityDto Height { get; set; }
    public ItemSpecQuantityDto Length { get; set; }
    public decimal NetArea { get; set; }
    public decimal ItemArea { get; set; }
    public string AreaUOM { get; set; }
    public decimal FanFoldCreaseLength { get; set; }
}

public class MaterialDto
{
    public BoardDto Board { get; set; }
    public string MaterialID { get; set; }
}

public class BoardDto
{
    public string Grade { get; set; }
    public BoardDimensionsDto Dimentions { get; set; }
    public List<LayerDto> Layers { get; set; }
    public List<ScoreDto> Scores { get; set; }
    public List<ProcessCodeDto> ProcessCodes { get; set; }
    public List<ChainOfCustodyDto> ChainOfCustody { get; set; }
}

public class LayerDto
{
    public string Liner { get; set; }
    public string Flute { get; set; }
    public int Sequence { get; set; }
}

public class ScoreDto
{
    public string Position { get; set; }
    public string Type { get; set; }
    public string Direction { get; set; }
    public int Sequence { get; set; }
}

public class ProcessCodeDto
{
    public string Code { get; set; }
    public List<string> Parameters { get; set; }
}

public class ChainOfCustodyDto
{
    public string AccreditationScheme { get; set; }
    public string Level { get; set; }
}

public class PrintingDto
{
    public int TotalColours { get; set; }
    public List<PrintDto> Print { get; set; }
}

public class PrintDto
{
    public string ArtworkID { get; set; }
    public string Placement { get; set; }
    public int NumberOfColors { get; set; }
    public string PrintTypeRequired { get; set; }
    public List<ColorDto> Colors { get; set; }
}

public class ColorDto
{
    public string Color { get; set; }
    public double CoveragePercentage { get; set; }
}

public class CoatingDto
{
    public string Type { get; set; }
    public string Position { get; set; }
    public double CoveragePercentage { get; set; }
    public string? Placement { get;  set; }
}

public class ManufacturingDto
{
    public int? NumberOutPerSheet { get; set; }
    public int PanelCount { get; set; }
    public int SlotCount { get; set; }
}

public class PackagingDto
{
    public BundlingDto Bundling { get; set; }
}

public class BundlingDto
{
    public string ItemsPerBundle { get; set; }
    public string BundlingMaterial { get; set; }
}

public class DocumentDto
{
    public int ID { get; set; }
    public string Type { get; set; }
    public string Path { get; set; }
}

public class BOMDto
{
    public int BOMMaterialInstance { get; set; }
    public string MaterialID { get; set; }
    public string MaterialName { get; set; }
    public string MaterialType { get; set; }
}

public class ToolDto
{
    public string ToolID { get; set; }
    public string ToolType { get; set; }
    public CodeDescriptionDto ToolStatus { get; set; }
}

public class SpecOperationDto
{
    public string Name { get; set; }
    public List<OperationPropertyDto> Properties { get; set; }
}

public class OperationPropertyDto
{
    public string Name { get; set; }
    public string Value { get; set; }
}

public class ItemSpecCustomerDto : SyncEntityDto
{    

    public int? CustomerLink { get; set; }
    public string CustID { get; set; }
    public string Name { get; set; }

}

public class ItemSpecQuantityDto
{
    public string Quantity { get; set; }
    public string UnitOfMeasure { get; set; }
}