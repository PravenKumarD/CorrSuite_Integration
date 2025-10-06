using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using corr.integration.core.repo;
using PBS.Utilities;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;

namespace corr.integration.daolayer;

public class RollStockReceiptDao : IRollStockReceiptDao, IScopedService
{
    private readonly IDbConnection _connection;
    private readonly int _decimalPlaces;
    private readonly string _uom;
    private readonly ILogger<RollStockReceiptDao> _logger;
    private readonly CorrDataDbContext dbContext;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public RollStockReceiptDao(ICorrBizDBConnection connection, IConfiguration configuration, ILogger<RollStockReceiptDao> logger, CorrDataDbContext ctiDbContext)
    {
        _connection = connection.GetSqlConnection();
        _logger = logger;
        _decimalPlaces = configuration.GetValue<int?>("RollStock:DecimalPlaces") ?? 5;
        _uom = configuration.GetValue<string>("RollStock:UoM") ?? "MSF";
           dbContext = ctiDbContext;
    }

    public async Task<List<ExportData<RollStockReceiptDto>>> GetAllRollStockReceipts(string combinedQuery)
    {
        if (string.IsNullOrWhiteSpace(combinedQuery))
        {
            _logger.LogError("Rollstock export requires an event listener SQL query supplying head and line columns; none provided.");
            return new List<ExportData<RollStockReceiptDto>>();
        }
        _logger.LogDebug("Executing rollstock combined query: {Query}", combinedQuery);
        IEnumerable<RollCombinedRecord> rows;
        try
        {
            rows = await _connection.QueryAsync<RollCombinedRecord>(combinedQuery);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing rollstock combined query");
            return new List<ExportData<RollStockReceiptDto>>();
        }
        var grouped = rows.GroupBy(r => r.RollRcptLink).ToList();
        _logger.LogInformation("Rollstock receipts fetched: {Count}", grouped.Count);
        var result = new List<ExportData<RollStockReceiptDto>>();
        foreach (var grp in grouped)
        {
            var first = grp.First();
            var supplierId = first.SupplierID ?? first.SupplierCode;

            var rollStockReceipt = new RollStockReceiptDto
            {
                RollRcptLink = grp.Key,
                ReceiptHead = new RollStockReceiptHeadDto
                {
                    ReceiptID = grp.Key.ToString(),
                    BatchKey = "ROLLSTOCK",
                    VendorDocNumber = first.ShipmentID,
                    PopType = "ROLLSTOCK",
                    PurchaseTransactionKey = grp.Key.ToString(),
                    VendorKey = supplierId,
                    ShipDate = first.ShipDate,
                    ReceivedDate = first.RcvdDate ?? first.ShipDate,
                    DateTimeEntered = DateTime.UtcNow,
                    PlantLink = first.PlantLink,
                    CompanyId = first.CompanyId ?? "MAIN",
                    
                    // Populate ExternalID array for rollstock receipt head
                    ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, grp.Key, ExternalCode.ExternalCodeTypes.ROLLSTOCK_RECEIPT_HEAD),
                    
                    Supplier = new RollStockSupplierDto
                    {
                        SupplierCode = first.SupplierCode,
                        SupplierID = first.SupplierID,
                        Name = first.SupplierName,
                        SupplierType = 0, 
                        ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, first.SupplierLink, ExternalCode.ExternalCodeTypes.SUPPLIER)
                    }
                }
            };

            rollStockReceipt.ReceiptLines = grp
                .Where(r => !string.IsNullOrWhiteSpace(r.SuppIdent))
                .Select((rl, index) => MapLineToRollStockStructure(rl, index + 1))
                .ToList();

            _logger.LogDebug("Mapped rollstock receipt {RollRcptLink} with {LineCount} lines (new structure)", grp.Key, rollStockReceipt.ReceiptLines.Count);
            result.Add(new ExportData<RollStockReceiptDto> { Data = rollStockReceipt });
        }
        return result;
    }

    public async Task<List<ExportData<RollStockReceiptDto>>> GetAllRollStockReceiptsData(string headQuery)
    {
        return await GetAllRollStockReceipts(headQuery);
    }

    // Legacy two-step (head then per-shipment line query) removed in favor of combined result set provided by event listener query.

    private RollStockReceiptLineDto MapLineToRollStockStructure(RollCombinedRecord rl, int lineNumber)
    {
        double width = rl.MillWidth ?? rl.Width ?? 0;
        double lineal = rl.LinealInit ?? 0;
        double costPerLine = (rl.CostOfRoll1 ?? 0) * lineal * width;
        double msf = width * lineal / 100.0;
        var unitCostRounded = Math.Round(costPerLine, _decimalPlaces);
        var desc = $"<GRD:{rl.PaperGradeID}, W:{FormatNumber(width)}, LF:{FormatNumber(lineal)}, MSF:{FormatNumber(msf)}, PO:{rl.PoIdent}>";

        return new RollStockReceiptLineDto
        {
            LineNumber = lineNumber,
            SuppIdent = rl.SuppIdent,
            LinealInit = rl.LinealInit,
            MillWidth = rl.MillWidth,
            Width = rl.Width,
            CostOfRoll1 = rl.CostOfRoll1,
            PaperGradeID = rl.PaperGradeID,
            PoIdent = rl.PoIdent,
            MSF = msf,
            UnitCost = unitCostRounded,
            Quantity = 1,
            UoM = _uom,
            ItemKey = rl.SuppIdent,
            VendorItemNumber = rl.SuppIdent,
            ItemDescription = desc,
            PCFlag = false,
            
            // Populate ExternalID array for rollstock receipt line
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, rl.RollRcptLink, ExternalCode.ExternalCodeTypes.ROLLSTOCK_RECEIPT_LINE),
            
            // Create product with ExternalID support
            Product = new RollStockProductDto
            {
                HostProductID = rl.SuppIdent,
                ProductDescription = desc,
                ProductGradeCode = rl.PaperGradeID,
                ItemWidth = width,
                ItemLength = lineal,
                PricePerArea = rl.CostOfRoll1,
            }
        };
    }

    private string FormatNumber(double value) => value.ToString("0.###");

    // Pagination now expected to be supplied by the caller (handler builds OFFSET/FETCH on provided query).

    private class RollCombinedRecord
    {
        // Head fields
        public int RollRcptLink { get; set; }
        public string ShipmentID { get; set; }
        public string SupplierID { get; set; }
        public int? SupplierLink { get; set; } // expected alias; fallback properties below
        public string SupplierCode { get; set; } // alternative alias present in config query
        public string SupplierName { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? RcvdDate { get; set; }
        public int PlantLink { get; set; }
        public string CompanyId { get; set; }
        // Line fields
        public string SuppIdent { get; set; }
        public double? LinealInit { get; set; }
        public double? MillWidth { get; set; }
        public double? Width { get; set; }
        public double? CostOfRoll1 { get; set; }
        public string PaperGradeID { get; set; }
        public string PoIdent { get; set; }
    }

    public async Task MarkUploadedAsync(IEnumerable<int> rollRcptLinks)
    {
        var ids = rollRcptLinks?.Distinct().ToList();
        if (ids == null || ids.Count == 0)
        {
            _logger.LogDebug("No rollstock receipt ids supplied for Uploaded update.");
            return;
        }
        // Using IN clause; for large sets consider temp table approach.
        var sql = $"UPDATE RollRcptHead SET Uploaded = 1 WHERE RollRcptLink IN ({string.Join(",", ids)}) AND (Uploaded IS NULL OR Uploaded <> 1)";
        try
        {
            var affected = await _connection.ExecuteAsync(sql);
            _logger.LogInformation("Marked {Count} rollstock receipts as uploaded.", affected);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update Uploaded flag for rollstock receipts {Ids}", string.Join(',', ids));
        }
    }
}