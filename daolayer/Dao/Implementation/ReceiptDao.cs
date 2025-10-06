using System.Data;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using eps.radius.common.Interface;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PBS.Utilities;

namespace corr.integration.daolayer;

public class ReceiptDao : IReceiptDao, IScopedService
{
    private readonly IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly CorrDataDbContext dbContext;

    public ReceiptDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration, CorrDataDbContext ctiDbContext)
    {
        _connection = connection.GetSqlConnection();
        _httpClient = httpClient;
        _configuration = configuration;
        dbContext = ctiDbContext;
    }

    public async Task<List<ExportData<ReceiptDto>>> GetAllReceipts(string query)
    {
        var result = await _connection.QueryAsync<ReceiptQueryDto>(query);
        return result.Select((x, i) =>
        {
            return new ExportData<ReceiptDto>
            {
                Data = GetReceiptSync(x)
            };
        }).ToList();
    }

    public async Task<List<ExportData<ReceiptDto>>> GetAllReceiptsData(string query)
    {
        var result = await _connection.QueryAsync<ReceiptQueryDto>(query);
        return result.Select((x, i) =>
        {
            return new ExportData<ReceiptDto>
            {
                Data = GetReceiptSync(x)
            };
        }).ToList();
    }


    private ReceiptDto GetReceiptSync(ReceiptQueryDto receiptQuery)
    {
        // Determine receipt type based on machine flags (CTI CBS compatibility)
        var isSheetReceipt = receiptQuery.ReceivingMachineFlag == 1;
        var isProcessPurchase = receiptQuery.OutsideProcessingFlag == 2;
        var batchPrefix = isSheetReceipt ? "SHEET" : (isProcessPurchase ? "PP" : "RECEIPT");

        // Create the main receipt DTO with GP-compatible structure
        var receiptDto = new ReceiptDto
        {
            OrderLink = receiptQuery.OrderLink,

            // GP Receipt Header structure
            ReceiptHead = new ReceiptHeadDto
            {
                BatchKey = $"{batchPrefix}_{receiptQuery.OrderLink}_{DateTime.Now:yyyyMMdd_HHmmss}",
                ReceiptID = receiptQuery.ReceiptID,
                VendorDocNumber = receiptQuery.SheetBoardSupplierOrderID ?? receiptQuery.OrderID,
                DateTimeEntered = receiptQuery.DateTimeEntered,
                ReceiptInvoiceDate = receiptQuery.ReceiptInvoiceDate ?? DateTime.Now,
                ReceiptDueDate = receiptQuery.ReceiptDueDate,
                SupplierPODate = receiptQuery.SupplierPODate,
                ShipDate = receiptQuery.SupplierPODate ?? receiptQuery.DateTimeEntered,
                ReceivedDate = receiptQuery.ReceiptInvoiceDate ?? DateTime.Now,
                PlantLink = receiptQuery.PlantLink,
                CompanyId = receiptQuery.SupplierName,
                TrackingStatus = receiptQuery.TrackingStatus,
                
                // Populate ExternalID array for receipt head
                ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, receiptQuery.OrderLink, ExternalCode.ExternalCodeTypes.RECEIPT_HEAD),

                // GP Integration fields (CTI CBS compatible)
                PopType = receiptQuery.PartialReceipt == 1 ? "PARTIAL" :
                         (isSheetReceipt ? "SHEETRECEIPT" :
                          isProcessPurchase ? "PROCESSPURCHASE" : "RECEIVINGMATERIAL"),
                // PurchaseTransactionKey alignment:
                //  - Process Purchase: PP{OrderID}-{SplitNumber}
                //  - Sheet (and default) receipts: legacy style PORCPT_{OrderID}
                PurchaseTransactionKey = isProcessPurchase ?
                    $"PP{receiptQuery.OrderID}-{receiptQuery.SplitNumber ?? 1}" :
                    $"PORCPT_{receiptQuery.OrderID}",
                VendorKey = receiptQuery.SupplierCode,
                //PaymentTermId =receiptQuery.pa,
                CurrencyId = receiptQuery.CurrType,


                ReferenceNumber = receiptQuery.CustPO,

                // Supplier information
                Supplier = receiptQuery.SupplierLink.HasValue ? new ReceiptSupplierDto
                {
                    SupplierLink = receiptQuery.SupplierLink.Value,
                    SupplierCode = receiptQuery.SupplierCode,
                    Name = receiptQuery.SupplierName,
                    Address1 = receiptQuery.SupplierAddress1,
                    Address2 = receiptQuery.SupplierAddress2,
                    City = receiptQuery.SupplierCity,
                    State = receiptQuery.SupplierState,
                    Zip = receiptQuery.SupplierZip,
                    Phone = receiptQuery.SupplierPhone,
                    Contact = receiptQuery.SupplierContact,
                    ExternalID=PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext,receiptQuery.SupplierLink, ExternalCode.ExternalCodeTypes.SUPPLIER)
                } : new ReceiptSupplierDto()
            },

            // GP Receipt Lines structure
            ReceiptLines = new List<ReceiptLineDto>
            {
                new ReceiptLineDto
                {
                    LineNumber = 1,
                    OperationLink = receiptQuery.OperationLink,
                    OrderLink = receiptQuery.OrderLink,
                    OrderID = receiptQuery.OrderID,
                    PartID = receiptQuery.PartID,
                    SpecID = receiptQuery.SpecID,
                    CustPO = receiptQuery.CustPO,
                    CustItemID = receiptQuery.CustItemID,
                    
                    // Populate ExternalID array for receipt line
                    ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, receiptQuery.OperationLink, ExternalCode.ExternalCodeTypes.RECEIPT_LINE),
                    
                    // Product information
                    Product = new ReceiptProductDto
                    {
                        ProductDescription = receiptQuery.ProductDescription,
                        HostProductID = receiptQuery.HostProductID,
                        SheetBoardSupplierOrderID = receiptQuery.SheetBoardSupplierOrderID,
                        PricePerArea = receiptQuery.PricePerArea,
                        BlanksRequired = receiptQuery.BlanksRequired,
                        BlankLength = receiptQuery.BlankLength,
                        BlankWidth = receiptQuery.BlankWidth,
                        ExternalID= PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext,receiptQuery.SpecLink,ExternalCode.ExternalCodeTypes.PRODUCT)
                    },
                    
                    // Operation details (CTI CBS enhanced)
                    Operation = receiptQuery.OperationLink.HasValue ? new ReceiptOperationDto
                    {
                        OperationLink = receiptQuery.OperationLink,
                        ReceiptID = receiptQuery.ReceiptID,
                        ReceiptUOM = receiptQuery.ReceiptUOM,
                        ReceiptInvoiceDate = receiptQuery.ReceiptInvoiceDate,
                        ReceiptDueDate = receiptQuery.ReceiptDueDate,
                        UnitCost = receiptQuery.UnitCost,
                        PartialReceipt = receiptQuery.PartialReceipt,
                        SupplierPODate = receiptQuery.SupplierPODate,
                        // Enhanced operation fields from query
                        ReceiptRunStartDate = receiptQuery.ReceiptRunStartDate,
                        ReceiptRunStopDate = receiptQuery.ReceiptRunStopDate,
                        ReceiptQuantity = receiptQuery.ReceiptQuantity,
                        OperationHostID = receiptQuery.OperationHostID,
                        OperationLineupItemID = receiptQuery.OperationLineupItemID,
                        // CTI CBS specific fields
                        OperationState = receiptQuery.OPState,
                        ReceivingMachineFlag = receiptQuery.ReceivingMachineFlag,
                        ExportFlag = receiptQuery.ExportFlag,
                       
                    } : new ReceiptOperationDto(),
                    
                    // Quantity and pricing (GP compatible)
                    ReceiptQuantity = receiptQuery.ReceiptQuantity ?? receiptQuery.BlanksRequired ?? 1,
                    ReceiptUOM = receiptQuery.InvoiceUnitName ?? receiptQuery.ReceiptUOM ?? "EA",
                    UnitCost = receiptQuery.UnitCost ?? receiptQuery.InvoiceCostPerUnit ?? receiptQuery.PricePerArea ?? 0.0,
                    ExtendedCost = (receiptQuery.UnitCost ?? receiptQuery.InvoiceCostPerUnit ?? receiptQuery.PricePerArea ?? 0.0) *
                                  (receiptQuery.ReceiptQuantity ?? receiptQuery.BlanksRequired ?? 1),
                    
                    // Invoice integration
                    Invoice = receiptQuery.InvoiceUnitCount.HasValue ? new ReceiptInvoiceDto
                    {
                        InvoiceUnitCount = receiptQuery.InvoiceUnitCount,
                        InvoicePricePerUnit = receiptQuery.InvoicePricePerUnit,
                        InvoiceCostPerUnit = receiptQuery.InvoiceCostPerUnit,
                        InvoiceUnitName = receiptQuery.InvoiceUnitName,
                        InvoiceDescription = receiptQuery.InvoiceDescription,
                        InvoiceHostCode = receiptQuery.InvoiceHostCode,
                        PCFlag = receiptQuery.PCFlag
                    } : null,
                    
                    // GP Integration fields (CTI CBS compatible)
                    PurchaseOrderKey = isProcessPurchase ?
                        $"PP{receiptQuery.OrderID}-1" :
                        $"{receiptQuery.OrderID}_{receiptQuery.PartID}",
                    PurchaseOrderLineNumber = 1,
                    VendorItemNumber = receiptQuery.HostProductID ?? receiptQuery.SpecID ?? "",
                    ItemDescription = GenerateItemDescription(receiptQuery, isSheetReceipt, isProcessPurchase),
                    VendorItemDescription = receiptQuery.ProductDescription,

                    //SequenceNumber = 1,
                    CurrencyId = receiptQuery.CurrType,
                    //ExchangeRate = 1.0,
                    //RateExpression = 1,
                    //RateType = 1,
                    //RateDate = DateTime.Now,
                    //LineOrigin = 1,
                    //ItemSequence = 1,
                    //InventoryIndex = 1,
                    
                    // Additional GP fields for complete compatibility
                    BreakField1 = receiptQuery.BlankLength,  // Length
                    BreakField2 = receiptQuery.BlankWidth,   // Width
                    BreakField3 = receiptQuery.BlanksRequired, // Quantity
                    
                    // System control (CTI CBS compatible)
                    PCFlag = DeterminePCFlag(receiptQuery),
                    DateReceived = receiptQuery.ReceiptInvoiceDate ?? DateTime.Now
                }
            }
        }; 

        return receiptDto;
    }

    /// <summary>
    /// Generate item description following CTI CBS patterns
    /// </summary>
    private string GenerateItemDescription(ReceiptQueryDto receiptQuery, bool isSheetReceipt, bool isProcessPurchase)
    {
        if (isSheetReceipt)
        {
            // CTI CBS Sheet Receipt pattern: WIDTH x LENGTH - GRADE - SCORES
            var dimensions = $"{receiptQuery.BlankWidth} x {receiptQuery.BlankLength}";
            var baseDesc = $"{dimensions} - {receiptQuery.SpecID}";
            var scores = BuildScoreString(receiptQuery.OperationLink);
            return string.IsNullOrWhiteSpace(scores) ? baseDesc : $"{baseDesc} - {scores}";
        }
        else if (isProcessPurchase)
        {
            // CTI CBS Process Purchase pattern: use CustItemID for operation description
            return receiptQuery.CustItemID ?? receiptQuery.ProductDescription ?? receiptQuery.SpecID ?? "";
        }
        else
        {
            // Default description
            return receiptQuery.InvoiceDescription ?? receiptQuery.ProductDescription ?? receiptQuery.SpecID ?? "";
        }
    }

    /// <summary>
    /// Determine PCFlag following CTI CBS logic
    /// </summary>
    private bool DeterminePCFlag(ReceiptQueryDto receiptQuery)
    {
        // Unified semantics: PCFlag true means processing complete (no further splits expected)
        // Priority: explicit PCFlag from source if present; else infer from PartialReceipt (partial => not complete)
        if (receiptQuery.PCFlag.HasValue)
            return receiptQuery.PCFlag.Value == 1;
        return receiptQuery.PartialReceipt == 1 ? false : true;
    }

    /// <summary>
    /// Build score string for sheet receipts from OPERSCOREINFO / PSOPERSCOREINFO (legacy RelScore equivalent).
    /// Format assumption (legacy style): positions in ascending SCOREINDEX separated by '/'.
    /// Returns empty string if no scores found or operation not specified.
    /// </summary>
    private string BuildScoreString(int? operationLink)
    {
        try
        {
            if (!operationLink.HasValue) return string.Empty;

            // Query both possible score tables (OPERSCOREINFO is preferred; PSOPERSCOREINFO as fallback)
            var sql = @"SELECT SCOREPOSITION FROM OPERSCOREINFO WHERE OPERATIONINDEX = @OperationLink
                        UNION ALL
                        SELECT SCOREPOSITION FROM PSOPERSCOREINFO WHERE OPERATIONINDEX = @OperationLink
                        ORDER BY SCOREPOSITION"; // ordering by position gives increasing layout

            var positions = _connection.Query<double?>(sql, new { OperationLink = operationLink.Value })
                .Where(p => p.HasValue)
                .Select(p => p!.Value)
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            if (positions.Count == 0) return string.Empty;

            // Convert numeric values to trimmed strings (legacy often used no trailing zeros beyond 3 decimals)
            var scoreParts = positions.Select(p => p.ToString("0.###"));
            return string.Join('/', scoreParts);
        }
        catch
        {
            // Fail-safe: never block export due to score retrieval issues
            return string.Empty;
        }
    }

    private ReceiptDto MapOrderToReceiptDto(Order order)
    {
        var receiptDto = new ReceiptDto
        {
            OrderLink = order.OrderLink
        };

        // Map receipt header information
        receiptDto.ReceiptHead = new ReceiptHeadDto
        {
            DateTimeEntered = order.DateTimeEntered,
            PlantLink = order.PlantLink,
            TrackingStatus = order.TrackingStatus
        };

        // Initialize supplier information from available order properties
        receiptDto.ReceiptHead.Supplier = new ReceiptSupplierDto
        {
            SupplierLink = order.SheetSupplierLink ?? 0,
            SupplierCode = order.Supplier?.SupplierId ?? "UNKNOWN",
            Name = order.Supplier?.Name ?? "Unknown Supplier"
        };

        // Create receipt lines from order data
        receiptDto.ReceiptLines = new List<ReceiptLineDto>();

        if (order.InvoiceItems?.Any() == true)
        {
            var lineNumber = 1;
            foreach (var invoiceItem in order.InvoiceItems)
            {
                var receiptLine = new ReceiptLineDto
                {
                    LineNumber = lineNumber++,
                    OrderLink = order.OrderLink,
                    OrderID = order.OrderId,
                    PartID = order.PartId,
                    SpecID = order.SpecId,
                    CustPO = order.CustPo,
                    CustItemID = order.CustItemId,
                    PurchaseOrderKey = $"{order.OrderId}_{order.PartId}",
                    ItemKey = order.SpecId ?? order.CustItemId,
                    VendorItemNumber = invoiceItem.HostCode ?? order.HostProductId ?? "",
                    ItemDescription = invoiceItem.Description ?? order.ProductDescription,
                    UnitCost = invoiceItem.CostPerUnit ?? order.PricePerArea ?? 0.0,
                    ReceiptUOM = invoiceItem.UnitName ?? "EA",
                    ReceiptQuantity = invoiceItem.UnitCount != 0 ? (int?)invoiceItem.UnitCount : (order.BlanksRequired != 0 ? (int?)order.BlanksRequired : 1),
                    PCFlag = invoiceItem.Pcflag == 1
                };

                // Map product information to this line
                receiptLine.Product = new ReceiptProductDto
                {
                    ProductDescription = order.ProductDescription,
                    HostProductID = order.HostProductId,
                    SheetBoardSupplierOrderID = order.SheetBoardSupplierOrderId,
                    PricePerArea = order.PricePerArea,
                    BlanksRequired = order.BlanksRequired,
                    BlankLength = order.BlankLength,
                    BlankWidth = order.BlankWidth
                };

                // Initialize operation information (will be populated from separate queries if needed)
                receiptLine.Operation = new ReceiptOperationDto
                {
                    ReceiptUOM = "EA",
                    UnitCost = invoiceItem.CostPerUnit ?? 0.0
                };

                receiptDto.ReceiptLines.Add(receiptLine);
            }
        }
        else
        {
            // Create default receipt line from order data
            var receiptLine = new ReceiptLineDto
            {
                LineNumber = 1,
                OrderLink = order.OrderLink,
                OrderID = order.OrderId,
                PartID = order.PartId,
                SpecID = order.SpecId,
                CustPO = order.CustPo,
                CustItemID = order.CustItemId,
                PurchaseOrderKey = $"{order.OrderId}_{order.PartId}",
                ItemKey = order.SpecId ?? order.CustItemId,
                VendorItemNumber = order.HostProductId ?? "",
                ItemDescription = order.ProductDescription,
                UnitCost = order.PricePerArea ?? 0.0,
                ReceiptUOM = "EA",
                ReceiptQuantity = (order.BlanksRequired != 0 ? order.BlanksRequired : 1),
                PCFlag = false
            };

            // Map product information to this line
            receiptLine.Product = new ReceiptProductDto
            {
                ProductDescription = order.ProductDescription,
                HostProductID = order.HostProductId,
                SheetBoardSupplierOrderID = order.SheetBoardSupplierOrderId,
                PricePerArea = order.PricePerArea,
                BlanksRequired = order.BlanksRequired,
                BlankLength = order.BlankLength,
                BlankWidth = order.BlankWidth
            };

            // Initialize operation information
            receiptLine.Operation = new ReceiptOperationDto
            {
                ReceiptUOM = "EA",
                UnitCost = order.PricePerArea ?? 0.0
            };

            receiptDto.ReceiptLines.Add(receiptLine);
        }

        // Map additional GP fields for Head record
        receiptDto.ReceiptHead.BatchKey = $"RCT_{order.OrderId}_{DateTime.Now:yyyyMMddHHmm}";
        receiptDto.ReceiptHead.PurchaseTransactionKey = $"PORCPT_{order.OrderId}";
        receiptDto.ReceiptHead.VendorKey = receiptDto.ReceiptHead.Supplier?.SupplierCode ?? "DEFAULT";
        receiptDto.ReceiptHead.VendorDocNumber = order.CustPo ?? "";
        receiptDto.ReceiptHead.ShipDate = order.DateTimeEntered ?? DateTime.Now;
        receiptDto.ReceiptHead.ReceivedDate = DateTime.Now;
        receiptDto.ReceiptHead.PopType = "Standard";
        receiptDto.ReceiptHead.CompanyId = "1";

        return receiptDto;
    }

    public async Task UpdateOperationsUploadedStatusBatch(List<int> operationLinks, bool status)
    {
        if (operationLinks == null || operationLinks.Count == 0)
            return;

        // OPUploaded is Int16? in the Operation table, so use 1 for true, 0 for false
        short uploadedValue = status ? (short)1 : (short)0;

        // Use a parameterized query for safety and performance
        string sql = $@"
            UPDATE Operation
            SET OPUploaded = @uploadedValue
            WHERE OperationLink IN @operationLinks";

        await _connection.ExecuteAsync(sql, new { uploadedValue, operationLinks });
    }
}