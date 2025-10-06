using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;

public class SupplierDto : IPlantEntity
{
    [Key]
    public int SupplierLink { get; set; }

    public string SupplierID { get; set; }

    public string Name { get; set; }

    public int? DataInt2305 { get; set; }
}

public class SupplierImportDto
{
    public List<SupplierExportDto> Suppliers { get; set; }
}

public class SupplierExportDto : SyncEntityDto
{
    public int SupplierLink { get; set; }
    public string SupplierCode { get; set; }
    public string Name { get; set; }
    public Boolean AllowBoardCollection { get; set; }

    public string SecondarySupplierCode { get; set; }
    public string FiscalClassificationCode { get; set; }
    public bool EDIActive { get; set; }
    public string Currency { get; set; }
    public string MappedCustomerID { get; set; }
    public string SupplierType { get; set; }
    public IPlantDto Plant { get; set; }
    public AddressDto Address { get; set; }
    public ContactDto Contact { get; set; }
    public DeliveryTermsDto DeliveryTerms { get; set; }

    public WarehouseDto Warehouse { get; set; }

    public List<ShippingMethodDto> ShippingMethod { get; set; }
    public List<GradePriceListDto> GradePriceList { get; set; }
    public List<PriceListDto> PriceList { get; set; }
}

public class SupplierTypeDto
{
    public string Any { get; set; }
    public string Roll { get; set; }
    public string Sheet { get; set; }
    public string Board { get; set; }
}

public class DeliveryTermsDto
{
    public int? MinUnder { get; set; }
    public int? MaxOver { get; set; }
    public int? LeadTime { get; set; }
}

public class WarehouseDto
{
    public string WarehouseID { get; set; }
    public double? DrivingDistance { get; set; }
    public int? DrivingDuration { get; set; }
    public string ShipZoneID { get; set; }
}

public class ShippingMethodDto
{
    public string ShippingMethodID { get; set; }
    public bool? IsDefault { get; set; }
}

public class GradePriceListDto
{
    public int? PriceListID { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class PriceListDto
{
    public int PriceListID { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}