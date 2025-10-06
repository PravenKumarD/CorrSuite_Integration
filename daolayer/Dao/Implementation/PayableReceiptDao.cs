using System.Data;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.ctidb.model;
using corr.integration.domain;
using eps.radius.common.Interface;
using Dapper;
using PBS.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using corr.integration.core.repo;

namespace corr.integration.daolayer;

/// <summary>
/// Data Access Object for Payable Receipt operations
/// Handles MaterialInvoiceLines data for Business Central integration
/// </summary>
public class PayableReceiptDao : IPayableReceiptDao, IScopedService
{
    private readonly IDbConnection _connection;
    private readonly IConfiguration _configuration;
    private readonly CorrDataDbContext dbContext;

    public PayableReceiptDao(ICorrBizDBConnection connection, IConfiguration configuration, CorrDataDbContext ctiDbContext)
    {
        _connection = connection.GetSqlConnection();
        _configuration = configuration;
        dbContext = ctiDbContext;
    }

    public async Task<List<ExportData<PayableReceiptDto>>> GetAllPayableReceipts(string query)
    {
        try
        {
            var payableReceiptQueries = await _connection.QueryAsync<PayableReceiptQueryDto>(query);

            if (payableReceiptQueries?.Any() == true)
            {
                return payableReceiptQueries
                    .GroupBy(x => x.MaterialInvoiceHeadLink)
                    .Select(group => {
                        var data = GetPayableReceiptSync(group.ToList());
                        return new ExportData<PayableReceiptDto>
                        {
                            Data = data!,
                          
                        };
                    })
                    .Where(x => x.Data != null)
                    .ToList();
            }

            return new List<ExportData<PayableReceiptDto>>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error retrieving payable receipts: {ex.Message}", ex);
        }
    }

    public async Task<List<ExportData<PayableReceiptDto>>> GetAllPayableReceiptsData(string query)
    {
        try
        {
            var payableReceiptQueries = await _connection.QueryAsync<PayableReceiptQueryDto>(query);

            if (payableReceiptQueries?.Any() == true)
            {
                return payableReceiptQueries
                    .GroupBy(x => x.MaterialInvoiceHeadLink)
                    .Select(group => {
                        var data = GetPayableReceiptSync(group.ToList());
                        return new ExportData<PayableReceiptDto>
                        {
                            Data = data!,
                         };
                    })
                    .Where(x => x.Data != null)
                    .ToList();
            }

            return new List<ExportData<PayableReceiptDto>>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error retrieving payable receipts data: {ex.Message}", ex);
        }
    }

   
    /// <summary>
    /// Convert PayableReceiptQueryDto list to PayableReceiptDto
    /// Groups lines by MaterialInvoiceHeadLink and creates BC-compatible structure
    /// </summary>
    private PayableReceiptDto? GetPayableReceiptSync(List<PayableReceiptQueryDto> payableReceiptQueries)
    {
        if (payableReceiptQueries?.Any() != true) return null;

        var headData = payableReceiptQueries.First();
        var batchPrefix = DetermineBatchPrefix(headData);

        // Create Business Central compatible Payable Receipt DTO
        var payableReceiptDto = new PayableReceiptDto
        {
            MaterialInvoiceHeadLink = headData.MaterialInvoiceHeadLink,
            SupplierInvoiceID = headData.SupplierInvoiceID,
            BatchId = headData.BatchId,

            // BC Purchase Invoice Header structure
            ReceiptHead = new PayableReceiptHeadDto
            {
                // BC API required fields
                Number = headData.SupplierInvoiceID,
                VendorInvoiceNumber = headData.SupplierInvoiceID,
                ExternalDocumentNumber = headData.BatchId,
                VendorNumber = headData.SupplierCode,
                VendorName = headData.SupplierName,
                InvoiceDate = headData.InvoiceDate ?? DateTime.Now,
                DueDate = headData.DueDate,
                PostingDate = headData.InvoiceDate ?? DateTime.Now,
                DocumentDate = headData.InvoiceDate ?? DateTime.Now,
                ShipmentDate = headData.ShipDate ?? headData.InvoiceDate,
                YourReference = headData.PONumber_Temp,
                PaymentTermsId = headData.DiscountID ,
                //CurrencyCode = headData.curr,
                ExchangeRate = 1.0M,
                Status = DetermineInvoiceStatus(headData),
                LastModifiedDateTime = DateTime.UtcNow,

                // Populate ExternalID array for payable receipt head
                ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, headData.MaterialInvoiceHeadLink, ExternalCode.ExternalCodeTypes.PAYABLE_RECEIPT_HEAD),

               
                CompanyId = headData.CompanyID ,
                PlantLink = headData.PlantLink,
                LocationCode = headData.PlantID ,

                // Supplier information
                Supplier = new PayableReceiptSupplierDto
                {
                    SupplierLink = headData.SupplierLink ?? 0,
                    SupplierCode = headData.SupplierCode,
                    Name = headData.SupplierName,
                    Address1 = headData.SupplierAddress1,
                    Address2 = headData.SupplierAddress2,
                    City = headData.SupplierCity,
                    State = headData.SupplierState,
                    Zip = headData.SupplierZip,
                    Phone = headData.SupplierPhone,
                    Contact = headData.SupplierContact,
                    ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, headData.SupplierLink, ExternalCode.ExternalCodeTypes.SUPPLIER)
                }
            },

            // BC Purchase Invoice Lines
            ReceiptLines = new List<PayableReceiptLineDto>()
        };

        // Process each line item
        var lineNumber = 1;
        foreach (var lineQuery in payableReceiptQueries)
        {
            var receiptLine = new PayableReceiptLineDto
            {
                // BC API required fields
                Id = $"LINE_{lineQuery.MaterialInvoiceLineLink}",
                LineNumber = lineNumber,
                Sequence = lineNumber * 10000, 
                //ItemId = lineQuery.MaterialLink,
                //ItemReference = lineQuery.MaterialLink,
                //VendorItemNo = lineQuery.MaterialLink,
                Description = GenerateLineDescription(lineQuery),
                Quantity = (decimal)(lineQuery.QtyInCostUOM ?? 1.0),
                UnitOfMeasureId = lineQuery.UOM ?? "EA",
                DirectUnitCost = (decimal)(lineQuery.UnitCost ?? 0.0),
                UnitCost = (decimal)(lineQuery.UnitCost ?? 0.0),

                // Populate ExternalID array for payable receipt line
                ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, lineQuery.MaterialInvoiceLineLink, ExternalCode.ExternalCodeTypes.PAYABLE_RECEIPT_LINE),

                // Calculate line amounts
                LineAmountExcludingTax = (decimal)((lineQuery.UnitCost ?? 0.0) * (lineQuery.QtyInCostUOM ?? 1.0)),
                TaxPercent = 0.0M, // Will be calculated based on charge type
                DiscountAmount = 0.0M,
                DiscountPercent = 0.0M,

                // Integration fields
                MaterialInvoiceLineLink = lineQuery.MaterialInvoiceLineLink,
                MaterialLink = lineQuery.MaterialLink,
                OrderId = lineQuery.OrderID_Temp,
                PONumber = lineQuery.PONumber_Temp,
                GLCode = lineQuery.GLCode_Temp,
                ChargeType = lineQuery.ChargeType ?? 0,
                ItemNotes = lineQuery.ItemNotes,
                PCFlag = lineQuery.PCFlag == 1,

                 Product = new ReceiptProductDto
                 {
                    
                     ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, lineQuery.MaterialLink, ExternalCode.ExternalCodeTypes.PRODUCT)
                 },
               
            };

            // Handle tax calculation based on charge type
            if (receiptLine.IsTax)
            {
                receiptLine.TaxAmount = receiptLine.LineAmountExcludingTax;
                receiptLine.LineAmountIncludingTax = receiptLine.LineAmountExcludingTax;
            }
            else
            {
                receiptLine.TaxAmount = 0.0M;
                receiptLine.LineAmountIncludingTax = receiptLine.LineAmountExcludingTax;
            }

            payableReceiptDto.ReceiptLines.Add(receiptLine);
            lineNumber++;
        }

        // Calculate header totals
        CalculateHeaderTotals(payableReceiptDto);

        return payableReceiptDto;
    }

    /// <summary>
    /// Generate descriptive line description based on charge type and content
    /// </summary>
    private string GenerateLineDescription(PayableReceiptQueryDto lineQuery)
    {
        var description = lineQuery.Description_Temp ?? "Material Invoice Line";

        // Add context based on charge type
        switch (lineQuery.ChargeType)
        {
            case 0: // Tax
                description = $"Tax - {description}";
                break;
            case 1: // Freight
                description = $"Freight - {description}";
                break;
            case 2: // Other charges
                description = $"Other Charges - {description}";
                break;
            default:
                break;
        }

        // Add order information if available
        if (!string.IsNullOrEmpty(lineQuery.OrderID_Temp))
        {
            description += $" (Order: {lineQuery.OrderID_Temp})";
        }

        return description;
    }

    /// <summary>
    /// Calculate header totals from line items
    /// </summary>
    private void CalculateHeaderTotals(PayableReceiptDto payableReceiptDto)
    {
        if (payableReceiptDto.ReceiptLines?.Any() == true)
        {
            payableReceiptDto.ReceiptHead.SubTotal = payableReceiptDto.ReceiptLines
                .Where(l => !l.IsTax)
                .Sum(l => l.LineAmountExcludingTax);

            payableReceiptDto.ReceiptHead.TaxAmount = payableReceiptDto.ReceiptLines
                .Where(l => l.IsTax)
                .Sum(l => l.LineAmountExcludingTax);

            payableReceiptDto.ReceiptHead.TotalAmount = payableReceiptDto.ReceiptHead.SubTotal + 
                                                       payableReceiptDto.ReceiptHead.TaxAmount;
        }
    }

    /// <summary>
    /// Determine batch prefix based on invoice content
    /// </summary>
    private string DetermineBatchPrefix(PayableReceiptQueryDto headData)
    {
        return "PAYRCPT";
    }

    /// <summary>
    /// Determine invoice status for BC
    /// </summary>
    private string DetermineInvoiceStatus(PayableReceiptQueryDto headData)
    {
        return headData.InvoiceStatus switch
        {
            1 => "Open",
            2 => "Paid",
            3 => "Canceled",
            _ => "Draft"
        };
    }

}