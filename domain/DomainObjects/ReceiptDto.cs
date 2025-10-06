using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;

public class ReceiptImportDto
{
    public List<ReceiptDto> Receipts { get; set; } = new List<ReceiptDto>();
}

public class ReceiptQueryDto : IPlantEntity
{
    public int OrderLink { get; set; }
    public string? OrderID { get; set; }
    public string? PartID { get; set; }
    public string? SpecID { get; set; }

    public int? SpecLink { get; set; }
    public string? CustPO { get; set; }
    public string? CustItemID { get; set; }
    public DateTime? DateTimeEntered { get; set; }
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
    public double? PricePerArea { get; set; }
    public int? BlanksRequired { get; set; }
    public double? BlankLength { get; set; }
    public double? BlankWidth { get; set; }
    public int? OperationLink { get; set; }
    public string? ReceiptID { get; set; }
    public string? ReceiptUOM { get; set; }
    public DateTime? ReceiptInvoiceDate { get; set; }
    public DateTime? ReceiptDueDate { get; set; }
    public double? UnitCost { get; set; }
    public int? PartialReceipt { get; set; }
    public DateTime? SupplierPODate { get; set; }
    public string? ProductDescription { get; set; }
    public string? HostProductID { get; set; }
    public string? SheetBoardSupplierOrderID { get; set; }
    public double? InvoiceUnitCount { get; set; }
    public double? InvoicePricePerUnit { get; set; }
    public double? InvoiceCostPerUnit { get; set; }
    public string? InvoiceUnitName { get; set; }
    public string? InvoiceDescription { get; set; }
    public string? InvoiceHostCode { get; set; }
    public int PlantLink { get; set; }
    public short? PCFlag { get; set; }
    public short? TrackingStatus { get; set; }
    // Enhanced fields for GP compatibility
    public DateTime? ReceiptRunStartDate { get; set; }
    public DateTime? ReceiptRunStopDate { get; set; }
    public int? ReceiptQuantity { get; set; }
    public string? OperationHostID { get; set; }
    public string? OperationLineupItemID { get; set; }
    
    // CTI CBS specific fields for machine-based filtering
    public short? OPState { get; set; }                   // Maps to OPState in Operation table
    public short? ReceivingMachineFlag { get; set; }      // Maps to ReceivingMachineFlag (1 = sheet receipt)
    public short? OutsideProcessingFlag { get; set; }     // Maps to OutsideProcessingFlag (2 = process purchase)
    public short? ExportFlag { get; set; }                // Maps to ExportFlag for upload tracking
    public bool? OPUploaded { get; set; }                 // Maps to OPUploaded bit for upload status
    public int? SplitNumber { get; set; }
    public string? CurrType { get; set; }    // Maps to SplitNumber for operation splits
}

/// <summary>
/// Enhanced Receipt DTO following CTI-CBS GP integration Head/Lines pattern
/// This structure aligns with GPReceiptHead/GPReceiptLine for seamless GP integration
/// </summary>
public class ReceiptDto : SyncEntityDto
{
    [Key]
    public int OrderLink { get; set; }

    /// <summary>
    /// Receipt Header containing batch-level information
    /// Maps to GPReceiptHead in existing CTI-CBS integration
    /// </summary>
    public ReceiptHeadDto ReceiptHead { get; set; } = new ReceiptHeadDto();

    /// <summary>
    /// Collection of receipt lines for the header
    /// Maps to GPReceiptLine[] in existing CTI-CBS integration
    /// Each line represents an operation receipt with full traceability
    /// </summary>
    public List<ReceiptLineDto> ReceiptLines { get; set; } = new List<ReceiptLineDto>();
}

/// <summary>
/// Receipt Header DTO - contains batch/header level information
/// Designed to align with existing CTI-CBS GPReceiptHead structure
/// </summary>
public class ReceiptHeadDto : SyncEntityDto
{
    // Header Identification
    public string? ReceiptID { get; set; }  // Maps to POPRCTNM
    public string? BatchKey { get; set; }   // Maps to BACHNUMB
    public string? VendorDocNumber { get; set; } // Maps to vendor reference
    
    // Supplier Information (Header Level)
    public ReceiptSupplierDto Supplier { get; set; } = new ReceiptSupplierDto();
    
    // Header Dates and Control
    public DateTime? DateTimeEntered { get; set; }
    public DateTime? ReceiptInvoiceDate { get; set; }  // Maps to RCTDATE
    public DateTime? ReceiptDueDate { get; set; }
    public DateTime? SupplierPODate { get; set; }
    public DateTime? ShipDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    
    // Header Totals (calculated from lines)
    public double SubTotal { get; set; }
    public double TotalAmount { get; set; }
    public double TaxAmount { get; set; }
    public double FreightAmount { get; set; }
    public double MiscAmount { get; set; }
    
    // System Fields
    public int PlantLink { get; set; }
    public string? CompanyId { get; set; }
    public short? TrackingStatus { get; set; }
    
    // GP Integration Fields
    public string? PopType { get; set; } // Purchase Order Type for GP
    public string? PurchaseTransactionKey { get; set; }
    public string? VendorKey { get; set; }
    public string? PaymentTermId { get; set; }
    public string? CurrencyId { get; set; }
    public double ExchangeRate { get; set; } = 1.0;
    public string? ShippingMethod { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? NoteText { get; set; }
}

/// <summary>
/// Receipt Line DTO - contains individual receipt line information
/// Designed to align with existing CTI-CBS GPReceiptLine structure
/// Each line represents a complete operation receipt with full traceability
/// </summary>
public class ReceiptLineDto : SyncEntityDto
{
    // Line Identification
    public int LineNumber { get; set; }  // Sequential line number
    public int? OperationLink { get; set; }
    public int OrderLink { get; set; }
    
    // Order Information (Line Level)
    public string? OrderID { get; set; }
    public string? PartID { get; set; }
    public string? SpecID { get; set; }
    public string? CustPO { get; set; }
    public string? CustItemID { get; set; }
    
    // Product Information
    public ReceiptProductDto Product { get; set; } = new ReceiptProductDto();
    
    // Operation Receipt Details
    public ReceiptOperationDto Operation { get; set; } = new ReceiptOperationDto();
    
    // Quantity and Pricing
    public int? ReceiptQuantity { get; set; }         // Maps to QTYSHPPD, QTYINVCD
    public string? ReceiptUOM { get; set; }           // Maps to QTYBSUOM, QTYBSINV
    public double? UnitCost { get; set; }             // Maps to UNITCOST
    public double? ExtendedCost { get; set; }         // Maps to EXTDCOST
    
    // Invoice Integration
    public ReceiptInvoiceDto? Invoice { get; set; }
    
    // GP Integration Fields
    public string? PurchaseOrderKey { get; set; }     // Maps to PONUMBER
    public int? PurchaseOrderLineNumber { get; set; } // Maps to POLNENUM
    public string? ItemKey { get; set; }              // Maps to ITEMNMBR
    public string? VendorItemNumber { get; set; }     // Maps to VNDITNUM
    public string? ItemDescription { get; set; }      // Maps to ITEMDESC
    public string? VendorItemDescription { get; set; } // Maps to VNDITDSC
    public string? LocationCode { get; set; }         // Maps to LOCATIONCODE
    public int SequenceNumber { get; set; }           // Maps to SEQNUMBR
    public string? CurrencyId { get; set; }           // Maps to CURNCYID
    public double ExchangeRate { get; set; } = 1.0;   // Maps to XCHGRATE
    public short RateExpression { get; set; } = 1;    // Maps to RATEEXPR
    public short RateType { get; set; } = 1;          // Maps to RATETYPE
    public DateTime? RateDate { get; set; }           // Maps to RATEDATE
    public short LineOrigin { get; set; } = 1;        // Maps to LINEORIGIN
    public int ItemSequence { get; set; } = 1;        // Maps to LNITMSEQ
    public int InventoryIndex { get; set; } = 1;      // Maps to INVINDX
    
    // Additional GP Fields for complete compatibility
    public double? BreakField1 { get; set; }          // Maps to BRKFLD1 (Length)
    public double? BreakField2 { get; set; }          // Maps to BRKFLD2 (Width)
    public int? BreakField3 { get; set; }             // Maps to BRKFLD3 (Quantity)
    
    // System Control
    public bool PCFlag { get; set; }                  // Process Complete Flag
    public DateTime? DateReceived { get; set; }       // Maps to DATERECD
}

public class ReceiptSupplierDto:SyncEntityDto
{
    public int SupplierLink { get; set; }
    public string? SupplierCode { get; set; }         // Maps to VendorKey
    public string? Name { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public string? Phone { get; set; }
    public string? Contact { get; set; }
    public string? Email { get; set; }
    public short? SupplierType { get; set; }          // 0 = Rollstock, other = Sheet/Board
}

public class ReceiptOperationDto
{
    public int? OperationLink { get; set; }
    public string? ReceiptID { get; set; }
    public string? ReceiptUOM { get; set; }
    public DateTime? ReceiptInvoiceDate { get; set; }
    public DateTime? ReceiptDueDate { get; set; }
    public double? UnitCost { get; set; }
    public int? PartialReceipt { get; set; }
    public DateTime? SupplierPODate { get; set; }
    
    // Enhanced Operation Timing Fields for GP compatibility
    public DateTime? ReceiptRunStartDate { get; set; }    // Maps to OPRunStartDateTime
    public DateTime? ReceiptRunStopDate { get; set; }     // Maps to OPRunStopDateTime
    public int? ReceiptQuantity { get; set; }             // Maps to FPiecesGoodout
    public string? OperationHostID { get; set; }          // Maps to HostOperationID
    public string? OperationLineupItemID { get; set; }    // Maps to OPLineupItemID
    public short? OperationState { get; set; }            // Maps to OPState
    public short? OperationStatus { get; set; }           // Maps to OPStatus
    public short? ReceivingMachineFlag { get; set; }      // Maps to ReceivingMachineFlag
    public short? ExportFlag { get; set; }                // Maps to ExportFlag
}

public class ReceiptProductDto:SyncEntityDto
{
    public string? ProductDescription { get; set; }
    public string? HostProductID { get; set; }
    public string? SheetBoardSupplierOrderID { get; set; }
    public double? PricePerArea { get; set; }
    public int? BlanksRequired { get; set; }
    public double? BlankLength { get; set; }
    public double? BlankWidth { get; set; }
}

/// <summary>
/// Rollstock Receipt Query DTO for CTI CBS compatibility
/// Represents receipt data from RollRcptHead table structure
/// </summary>
public class RollstockReceiptQueryDto : IPlantEntity
{
    // Core identification
    public int RollReceiptLink { get; set; }
    public string? RollReceiptID { get; set; }
    public DateTime? ReceiptDate { get; set; }
    
    // Order/Operation linkage
    public int OrderLink { get; set; }
    public string? OrderID { get; set; }
    public int? OperationLink { get; set; }
    public string? PartID { get; set; }
    public string? SpecID { get; set; }
    
    // Supplier information
    public int? SupplierLink { get; set; }
    public string? SupplierCode { get; set; }
    public string? SupplierName { get; set; }
    
    // Product and quantity details
    public string? ProductDescription { get; set; }
    public double? ReceiptQuantity { get; set; }
    public string? ReceiptUOM { get; set; }
    public double? UnitCost { get; set; }
    
    // Roll specifications
    public double? RollWidth { get; set; }
    public double? RollLength { get; set; }
    public double? RollWeight { get; set; }
    public string? RollGrade { get; set; }
    
    // GP Integration fields
    public string? CustPO { get; set; }
    public string? CustItemID { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public double? ExtendedCost { get; set; }
    
    // CTI CBS compatibility
    public short? ReceivingMachineFlag { get; set; }
    public short? ExportFlag { get; set; }
    public bool? OPUploaded { get; set; }
    public short? PCFlag { get; set; }
    
    public int PlantLink { get; set; }
}

public class ReceiptInvoiceDto
{
    public double? InvoiceUnitCount { get; set; }
    public double? InvoicePricePerUnit { get; set; }
    public double? InvoiceCostPerUnit { get; set; }
    public string? InvoiceUnitName { get; set; }
    public string? InvoiceDescription { get; set; }
    public string? InvoiceHostCode { get; set; }
    public short? PCFlag { get; set; }
}

/// <summary>
/// Legacy ReceiptBatchDto - maintained for backward compatibility
/// </summary>
public class ReceiptBatchDto
{
    public string? BatchKey { get; set; }
    public string? PurchaseTransactionKey { get; set; }
    public string? VendorDocNumber { get; set; }
    public DateTime? ShipDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    public string? PopType { get; set; }
    public string? CompanyId { get; set; }
}