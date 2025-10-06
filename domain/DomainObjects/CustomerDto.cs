using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using corr.integration.common;

namespace corr.integration.domain;

public class CustomerImportDto
{
    public List<CustomerDto> Customers { get; set; } = new List<CustomerDto>();  
} 
public class CustomerDto : SyncEntityDto
{
    [Key]
    public int? CustomerLink { get; set; }

    public string? CustID { get; set; }

    public string? Name { get; set; }

    public string? CustomerShortName { get; set; }

    public decimal CreditLimit { get; set; }

    public bool IsActive { get; set; }

    public int? DataInt2305 { get; set; }

    public int? BillToLink { get; set; }


    public int? CustomerTypeLink { get; set; }
    public string CustomerTypeName { get; set; }


    public AddressDto? Address { get; set; }
    public List<ContactDto>? Contacts { get; set; }
    public List<RepDto>? Rep { get; set; }
    public List<CommercialDto>? Commercial { get; set; }
    public List<ShipToDto>? ShipTo { get; set; }


    [JsonIgnore]
    public bool IsNew { get; set; }

}

public class RepDto
{
    public string Type { get; set; }
    public string Name { get; set; }
    public int? RepLink { get; set; }
}

public class CommercialDto
{
    public string Currency { get; set; }
    public string TaxID { get; set; }
    public double? CreditLimit { get; set; }
    public double? CreditLimitAvailable { get; set; }
    public string CreditLimitCurrency { get; set; }
    public string CreditLimitPeriod { get; set; }
    public string CreditLimitPeriodType { get; set; }
    public object CreditLimitPeriodTypeValue { get; set; }
    public double? InsuredLimit { get; set; }
    public string InsuranceNumber { get; set; }
    public string InsuranceExpiryDate { get; set; }
}

public class ShipToDto : SyncEntityDto
{
    public string ID { get; set; }
    public string Name { get; set; }
    public string Default { get; set; }
    public string CorrChainDestinationID { get; set; }
    public int? CustomerLink { get; set; }


    public ShippingDto Shipping { get; set; }
    public DeliveryDto Delivery { get; set; }
    public UnitizingDto Unitizing { get; set; }
    public List<SheetOrderGradePriceListDto> SheetOrderGradePriceList { get; set; }
    public AddressDto Address { get; set; }
    public List<ContactDto> Contact { get; set; }
    public List<ManufacturingPlantDto> ManufacturingPlant { get; set; }
}

public class ShippingDto
{
    public int? MinUnder { get; set; }
    public int? MaxOver { get; set; }
    public string GroupByDeliveryNote { get; set; }
    public int? DefaultWarehouseStorageTimeLimit { get; set; }
    public int? DefaultWarehouseStorageTime { get; set; }
    public int ShipmentNotification { get; set; }
    public int ShipmentNotificationMethod { get; set; }
}

public class DeliveryDto
{
    public int ShipZoneLink { get; set; }
    public string ShipZoneCostingEnabledForShipTo { get; set; }
    public int? RestrictDeliveryOrder { get; set; }
    public bool? ShippingAppointmentNeeded { get; set; }
    public int? ShippingAppointmentMethod { get; set; }
    public bool? AdvanceTimeRequiredForAppointmentNeeded { get; set; }
    public double? AdvanceTimeRequiredForAppointmentHours { get; set; }
    public bool? PartialShipmentAllowed { get; set; }
    public string DeliveryHoursStartTime { get; set; }
    public string DeliveryHoursEndTime { get; set; }
    public string LatestDeliveryArrivalTime { get; set; }
    public List<AllowedDeliveryDaysDto> AllowedDeliveryDays { get; set; }
}

public class AllowedDeliveryDaysDto
{
    public string Sunday { get; set; }
    public string Monday { get; set; }
    public string Tuesday { get; set; }
    public string Wednesday { get; set; }
    public string Thursday { get; set; }
    public string Friday { get; set; }
    public string Saturday { get; set; }
}

public class UnitizingDto
{
    public List<DefaultStackingPatternDto> DefaultStackingPattern { get; set; }
    public List<DefaultStrappingTypeDto> DefaultStrappingType { get; set; }
    public List<DefaultPalletTypeDto> DefaultPalletType { get; set; }
    public List<DefaultDressingStyleDto> DefaultDressingStyle { get; set; }
    public string LoadTagFormat { get; set; }
    public string DefaultStrappingInstructions { get; set; }
    public bool? DefaultAcceptFullUnitsOnly { get; set; }
    public bool? DefaultAcceptTallUnits { get; set; }
    public bool? DefaultAcceptShortUnits { get; set; }
    public int? OverhangForbidden { get; set; }
}

public class DefaultStackingPatternDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
    public List<BundlesPerLayerDto> BundlesPerLayer { get; set; }
    public int TotalBundlesPerLayer { get; set; }
    public int WidthStraps { get; set; }
    public int LengthStraps { get; set; }
}

public class BundlesPerLayerDto
{
    public int Width { get; set; }
    public int Length { get; set; }
}

public class DefaultStrappingTypeDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DefaultPalletTypeDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DefaultDressingStyleDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class SheetOrderGradePriceListDto
{
    public List<PricelistDto> Pricelist { get; set; }
}

public class PricelistDto
{
    public string ID { get; set; }
    public string Name { get; set; }
    public string EffectiveStartDate { get; set; }
    public string EffectiveEndDate { get; set; }
    public bool Default { get; set; }
}

public class IPlantDto
{
    public string ID { get; set; }
    public string Name { get; set; }
}

public class ManufacturingPlantDto
{
    public IPlantDto Plant { get; set; }
    public TaxTypeDto TaxType { get; set; }
    public DefaultShippingMethodDto DefaultShippingMethod { get; set; }
    public int? DrivingDurationHours { get; set; }
    public DrivingDistanceDto DrivingDistance { get; set; }
    public int? LeadTimeDurationHours { get; set; }
    public PlantShippingDto Shipping { get; set; }
    public PlantUnitizingDto Unitizing { get; set; }
    public PlantCostingDto Costing { get; set; }
}


public class TaxTypeDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DefaultShippingMethodDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DrivingDistanceDto
{
    public double? Distance { get; set; }
    public string UOM { get; set; }
}

public class PlantShippingDto
{
    public int? DefaultTrimMaxOver { get; set; }
    public int? DefaultTrimMinUnder { get; set; }
    public int? DefaultTrimPreferredOver { get; set; }
    public int? DefaultTargetPercentage { get; set; }
    public int? DefaultTargetAllowed { get; set; }
    public int? DefaultUnderTargetAllowed { get; set; }
    public DefaultTrailerTypeDto DefaultTrailerType { get; set; }
    public string DefaultShippingInstructions { get; set; }
    public string DefaultOrderSpecialInstructions { get; set; }
    public DefaultWarehouseDto DefaultWarehouse { get; set; }
}

public class DefaultTrailerTypeDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DefaultWarehouseDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class PlantUnitizingDto
{
    public DefaultBundleMaterialDto DefaultBundleMaterial { get; set; }
    public MaxStackHeightDto MaxStackHeight { get; set; }
    public string DefaultTagPlacementInstructions { get; set; }
    public int? TagsPerLoad { get; set; }
}

public class DefaultBundleMaterialDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class MaxStackHeightDto
{
    public double Height { get; set; }
    public string UOM { get; set; }
}

public class PlantCostingDto
{
    public DefaultOrderChargeDto DefaultOrderCharge { get; set; }
    public DefaultSalesChargeDto DefaultSalesCharge { get; set; }
    public DefaultAdminChargeDto DefaultAdminCharge { get; set; }
    public DefaultFreightPricingMethodDto DefaultFreightPricingMethod { get; set; }
    public DefaultFreightChargeDto DefaultFreightCharge { get; set; }
}

public class DefaultOrderChargeDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DefaultSalesChargeDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DefaultAdminChargeDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DefaultFreightPricingMethodDto
{
    public int? ID { get; set; }
    public string Name { get; set; }
}

public class DefaultFreightChargeDto
{
    public double? Charge { get; set; }
    public string Currency { get; set; }
}

public class ShipToResponseDto
{
    public int? total { get; set; }
    public int? page { get; set; }
    public int? records { get; set; }
    public List<ShipPlantDto> rows { get; set; }
}

public class ShipPlantDto
{
    public int? ShipToCustomerLink { get; set; }
    public string PlantLink { get; set; }
    public string PlantName { get; set; }
    public string TaxTypeName { get; set; }
    public int? TaxTypeLink { get; set; }
    public int? ShippingMethodLink { get; set; }
    public string ShippingMethodID { get; set; }
    public int? DrivingDuration { get; set; }
    public double? DrivingDistance { get; set; }
    public int? LeadTimeDuration { get; set; }

    public int? ChargeOrderLink { get; set; }
    public int? ChargeSalesLink { get; set; }
    public int? ChargeAdministrativeLink { get; set; }

    public int? PricingTypeFreightLink { get; set; }
    public double? Freightcharge { get; set; }

    public string AutoChargeOrder { get; set; }
    public string AutoChargeSale { get; set; }
    public string AutoChargeAdministrative { get; set; }
    public string AutoDefFreightPricingMethod { get; set; }

    public int? TagsPerLoad { get; set; }
    public string DefTagPlacementInstructions { get; set; }

    public double? MaxStackHeight { get; set; }
    public string Uom { get; set; }

    public int? MaterialDefaultBundleStrappingLink { get; set; }
    public string AutoMaterialDefaultBundleStrapping { get; set; }

    public int? DefMaxOver { get; set; }
    public int? DefPreFOver { get; set; }
    public int? DefMinUnder { get; set; }

    public int? DefTargetPercentage { get; set; }
    public int? DefOverTargetAllowed { get; set; }
    public int? DefUnderTargetAllowed { get; set; }

    public int? DefManufacturingPlantLink { get; set; }
    public int? DefTrailerFleetLink { get; set; }
    public string DefShipInstructions { get; set; }
    public int? DefWarehouseLink { get; set; }

    public string SpecialInstructionsOrder { get; set; }

    public string AutoDefTrailerFleet { get; set; }
    public string AutoDefWarehouse { get; set; }
    public string Currency { get; set; }

    public bool AllowToDelete { get; set; }
}