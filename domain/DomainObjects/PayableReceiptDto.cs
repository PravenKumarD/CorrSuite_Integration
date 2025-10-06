using System.ComponentModel.DataAnnotations;
using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.domain;

/// <summary>
/// Payable Receipt Query DTO for Business Central integration
/// Represents data from MaterialInvoiceLines and MaterialInvoiceHeads
/// </summary>
public class PayableReceiptQueryDto : IPlantEntity
{
    // Core identification
    public int? MaterialInvoiceLineLink { get; set; }
    public int? MaterialInvoiceHeadLink { get; set; }
    public string? SupplierInvoiceID { get; set; }
    public string? BatchId { get; set; }
    public string? InvoiceID { get; set; }

    // Supplier information
    public int? SupplierLink { get; set; }
    public string? SupplierCode { get; set; }
    public string? SupplierName { get; set; }
    public string? SupplierAddress1 { get; set; }
    public string? SupplierAddress2 { get; set; }
    public string? SupplierCity { get; set; }
    public string? SupplierState { get; set; }
    public string? SupplierZip { get; set; }
    public string? SupplierPhone { get; set; }
    public string? SupplierContact { get; set; }

    // Invoice dates and control
    public DateTime? InvoiceDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ShipDate { get; set; }
    public DateTime? RcvdDate { get; set; }

    // Line item details
    public int? MaterialLink { get; set; }
    public string? Description_Temp { get; set; }
    public string? OrderID_Temp { get; set; }
    public string? PONumber_Temp { get; set; }
    public string? UOM { get; set; }
    public double? QtyInCostUOM { get; set; }
    public double? UnitCost { get; set; }
    public int? ChargeType { get; set; }  // 0=Tax, 1=Freight, 2=Other
    public string? GLCode_Temp { get; set; }

    // Receipt information
    public string? ItemNotes { get; set; }
    public short? PCFlag { get; set; }

    // Plant information
    public int PlantLink { get; set; }
    public string? PlantID { get; set; }
    public string? CompanyID { get; set; }

    // Payment/Discount information
    public string? DiscountID { get; set; }
    public double? Discount { get; set; }

    // Upload status
    public int? Uploaded { get; set; }
    public int? InvoiceStatus { get; set; }

    // Required for IPlantEntity
    public override string PlantId => PlantID ?? "";
    public override string? EntityId => MaterialInvoiceLineLink?.ToString();
}

/// <summary>
/// Business Central Payable Receipt DTO following BC API structure
/// </summary>
public class PayableReceiptDto : SyncEntityDto
{
    // Header level information
    public PayableReceiptHeadDto ReceiptHead { get; set; } = new PayableReceiptHeadDto();

    // Line items
    public List<PayableReceiptLineDto> ReceiptLines { get; set; } = new List<PayableReceiptLineDto>();

    // Core identification from query
    public int? MaterialInvoiceHeadLink { get; set; }
    public string? SupplierInvoiceID { get; set; }
    public string? BatchId { get; set; }
}

/// <summary>
/// Business Central Payable Receipt Header DTO
/// Maps to Business Central Purchase Invoice/Receipt structure
/// </summary>
public class PayableReceiptHeadDto : SyncEntityDto
{
    // BC Purchase Invoice Header fields
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("vendorInvoiceNumber")]
    public string? VendorInvoiceNumber { get; set; }

    [JsonProperty("externalDocumentNumber")]
    public string? ExternalDocumentNumber { get; set; }

    [JsonProperty("vendorNumber")]
    public string? VendorNumber { get; set; }

    [JsonProperty("vendorName")]
    public string? VendorName { get; set; }

    [JsonProperty("invoiceDate")]
    public DateTime? InvoiceDate { get; set; }

    [JsonProperty("dueDate")]
    public DateTime? DueDate { get; set; }

    [JsonProperty("postingDate")]
    public DateTime? PostingDate { get; set; }

    [JsonProperty("documentDate")]
    public DateTime? DocumentDate { get; set; }

    [JsonProperty("shipmentDate")]
    public DateTime? ShipmentDate { get; set; }

    [JsonProperty("yourReference")]
    public string? YourReference { get; set; }

    [JsonProperty("paymentTermsId")]
    public string? PaymentTermsId { get; set; }

    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }

    [JsonProperty("currencyFactor")]
    public decimal ExchangeRate { get; set; } = 1.0M;

    [JsonProperty("totalAmountExcludingTax")]
    public decimal SubTotal { get; set; }

    [JsonProperty("totalAmountIncludingTax")]
    public decimal TotalAmount { get; set; }

    [JsonProperty("totalTaxAmount")]
    public decimal TaxAmount { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("lastModifiedDateTime")]
    public DateTime? LastModifiedDateTime { get; set; }

    // Internal tracking fields
    public string? CompanyId { get; set; }
    public int PlantLink { get; set; }
    public string? LocationCode { get; set; }

    // Supplier information
    public PayableReceiptSupplierDto Supplier { get; set; } = new PayableReceiptSupplierDto();
}

/// <summary>
/// Business Central Payable Receipt Line DTO
/// Maps to Business Central Purchase Invoice Line structure
/// </summary>
public class PayableReceiptLineDto : SyncEntityDto
{
    // BC Purchase Invoice Line fields
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("lineNumber")]
    public int LineNumber { get; set; }

    [JsonProperty("sequence")]
    public int Sequence { get; set; }

    [JsonProperty("itemId")]
    public string? ItemId { get; set; }

    [JsonProperty("itemReference")]
    public string? ItemReference { get; set; }

    [JsonProperty("vendorItemNo")]
    public string? VendorItemNo { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("quantity")]
    public decimal Quantity { get; set; }

    [JsonProperty("unitOfMeasureId")]
    public string? UnitOfMeasureId { get; set; }

    [JsonProperty("directUnitCost")]
    public decimal DirectUnitCost { get; set; }

    [JsonProperty("unitCost")]
    public decimal UnitCost { get; set; }

    [JsonProperty("lineAmountExcludingTax")]
    public decimal LineAmountExcludingTax { get; set; }

    [JsonProperty("lineAmountIncludingTax")]
    public decimal LineAmountIncludingTax { get; set; }

    [JsonProperty("taxAmount")]
    public decimal TaxAmount { get; set; }

    [JsonProperty("taxPercent")]
    public decimal TaxPercent { get; set; }

    [JsonProperty("discountAmount")]
    public decimal DiscountAmount { get; set; }

    [JsonProperty("discountPercent")]
    public decimal DiscountPercent { get; set; }

    // Additional fields for integration
    public int? MaterialInvoiceLineLink { get; set; }
    public int? MaterialLink { get; set; }
    public string? OrderId { get; set; }
    public string? PONumber { get; set; }
    public string? GLCode { get; set; }
    public int ChargeType { get; set; }  // 0=Tax, 1=Freight, 2=Other
    public bool IsTax => ChargeType == 0;
    public bool IsFreight => ChargeType == 1;
    public bool IsOtherCharges => ChargeType == 2;
    public string? ItemNotes { get; set; }
    public bool PCFlag { get; set; }
    public ReceiptProductDto Product { get; set; } = new ReceiptProductDto();
}

/// <summary>
/// Supplier information for Payable Receipts
/// </summary>
public class PayableReceiptSupplierDto : SyncEntityDto
{
    public int SupplierLink { get; set; }
    public string? SupplierCode { get; set; }
    public string? Name { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public string? Phone { get; set; }
    public string? Contact { get; set; }
}