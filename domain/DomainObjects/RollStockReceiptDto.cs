using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;

/// <summary>
/// RollStock Receipt DTO - Main container for RollStock receipt data
/// Follows the same pattern as ReceiptDto for Business Central integration
/// </summary>
public class RollStockReceiptDto : SyncEntityDto
{
    [Key]
    public int RollRcptLink { get; set; }

    /// <summary>
    /// Receipt Header containing batch-level information
    /// Maps to RollStock receipt head structure
    /// </summary>
    public RollStockReceiptHeadDto ReceiptHead { get; set; } = new RollStockReceiptHeadDto();

    /// <summary>
    /// Collection of receipt lines for the header
    /// Each line represents a RollStock receipt item with full traceability
    /// </summary>
    public List<RollStockReceiptLineDto> ReceiptLines { get; set; } = new List<RollStockReceiptLineDto>();
}

/// <summary>
/// RollStock Receipt Header DTO - contains batch/header level information
/// Designed to align with RollStock receipt structure for Business Central integration
/// </summary>
public class RollStockReceiptHeadDto : SyncEntityDto
{
    // Header Identification
    public string? ReceiptID { get; set; }
    public string? BatchKey { get; set; }
    public string? VendorDocNumber { get; set; }
    
    // Supplier Information (Header Level)
    public RollStockSupplierDto Supplier { get; set; } = new RollStockSupplierDto();
    
    // Header Dates and Control
    public DateTime? DateTimeEntered { get; set; }
    public DateTime? ShipDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    
    // System Fields
    public int PlantLink { get; set; }
    public string? CompanyId { get; set; }
    
    // GP Integration Fields
    public string? PopType { get; set; } // Purchase Order Type for GP
    public string? PurchaseTransactionKey { get; set; }
    public string? VendorKey { get; set; }
}

/// <summary>
/// RollStock Receipt Line DTO - contains individual receipt line information
/// Each line represents a complete RollStock receipt with full traceability
/// </summary>
public class RollStockReceiptLineDto : SyncEntityDto
{
    // Line Identification
    public int LineNumber { get; set; }
    public string? SuppIdent { get; set; }
    
    // Product Information
    public RollStockProductDto Product { get; set; } = new RollStockProductDto();
    
    // RollStock Specific Fields
    public double? LinealInit { get; set; }
    public double? MillWidth { get; set; }
    public double? Width { get; set; }
    public double? CostOfRoll1 { get; set; }
    public string? PaperGradeID { get; set; }
    public string? PoIdent { get; set; }
    public double MSF { get; set; }
    public double UnitCost { get; set; }
    
    // Quantity and Pricing
    public int Quantity { get; set; } = 1;
    public string? UoM { get; set; }
    
    // GP Integration Fields
    public string? ItemKey { get; set; }
    public string? VendorItemNumber { get; set; }
    public string? ItemDescription { get; set; }
    
    // System Control
    public bool PCFlag { get; set; } = false;
}

/// <summary>
/// RollStock Supplier DTO with ExternalID support for Business Central integration
/// </summary>
public class RollStockSupplierDto : SyncEntityDto
{
    public string? SupplierCode { get; set; }
    public string? SupplierID { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public string? Country { get; set; }
    public short? SupplierType { get; set; } = 0; // 0 = Rollstock
}

/// <summary>
/// RollStock Product DTO with ExternalID support for Business Central integration
/// </summary>
public class RollStockProductDto : SyncEntityDto
{
    public string? HostProductID { get; set; }
    public string? ProductDescription { get; set; }
    public string? RollSerialNumber { get; set; }
    public string? VendorRollID { get; set; }
    public string? ProductGradeCode { get; set; }
    public double? ItemDiameter { get; set; }
    public double? ItemWidth { get; set; }
    public double? ItemLength { get; set; }
    public double? ItemGrossWeight { get; set; }
    public double? PricePerArea { get; set; }
}
