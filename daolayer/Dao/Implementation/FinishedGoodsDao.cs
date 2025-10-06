using System.Data;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using CTI.RollStockManagementService.Utilities;
using Dapper;
using EFI.COM.OAGIS.V4;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Newtonsoft.Json;

namespace corr.integration.daolayer;

public class FinishedGoodsDao : IFinishedGoodsDao
{
    public enum TransactionType
    {
        ADDED = 1, MODIFIED, MOVED, CONFIRMED, REASSIGN, DELETE
    }
    private readonly IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly CorrDataDbContext dbContext;

    static class DataCache
    {
        // public static Dictionary<int, Plant> Plant_ByLink = new();
        // public static Dictionary<string, Machine> Machine_ByID = new();
         public static Dictionary<int, LoadTag_Station> Loadtag_Station_ByLink = new();
         public static Dictionary<int, PalletType> PalletType_ByLink = new();
    }

    public FinishedGoodsDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration, CorrDataDbContext cdbContext)
    {
        _connection = connection.GetSqlConnection();
        _httpClient = httpClient;
        _configuration = configuration;
        dbContext = cdbContext;
    }

    // Interface compatibility: legacy method names
    public Task<List<ExportData<UnitDto>>> GetAllFinishedGoodss(string query)
        => GetAllFinishedGoodsAsync(query);
    public Task<List<ExportData<UnitDto>>> GetAllFinishedGoodssData(string query)
        => GetAllFinishedGoodsDataAsync(query);

    /// <summary>
    /// Returns all finished goods as ExportData<DataTransactionDto>.
    /// </summary>
    public async Task<List<ExportData<UnitDto>>> GetAllFinishedGoodsAsync(string query)
    {
        var result = (await _connection.QueryAsync<DataTransactionDto>(query)).ToList();
        if (result != null && result.Any())
        {
            UnitConversion.setDefaultCurrency(dbContext, -1);
            
            InitializeCacheData();
        }
        return result.Select(x =>
        {
            return new ExportData<UnitDto>
            {
                Data = GetFinishedGoodsSync(x)                
            };
        }).ToList();
    }

    /// <summary>
    /// Returns all finished goods with payload as ExportData<DataTransactionDto>.
    /// </summary>
    public async Task<List<ExportData<UnitDto>>> GetAllFinishedGoodsDataAsync(string query)
    {
        
        var result = (await _connection.QueryAsync<DataTransactionDto>(query)).ToList();
        if (result != null && result.Any())
        {
            UnitConversion.setDefaultCurrency(dbContext, -1);
            
            InitializeCacheData();
        }
        return result.Select(x =>
        {
            return new ExportData<UnitDto>
            {
                Data = GetFinishedGoodsSync(x)                
            };
        }).ToList();
    }

    private void InitializeCacheData()
    {
        var context = dbContext;
        // DataCache.Plant_ByLink = context
        //     .Plants
        //     .ToArray()
        //     .ToDictionary(x => x.Plantlink, y => y);

        DataCache.Loadtag_Station_ByLink = context
            .LoadTagStation
            .ToArray()
            .ToDictionary(x => x.StationIdx, y => y);

        // DataCache.Machine_ByID = context
        //     .Machines
        //     .Where(x => x.MachineID != null)
        //     .ToArray()
        //     .ToDictionary(x => x.MachineID!, y => y);

        DataCache.PalletType_ByLink = context
            .PalletTypes
            .ToArray()
            .ToDictionary(x => x.PalletTypeLink, y => y);
    }

    private UnitDto GetFinishedGoodsSync(DataTransactionDto finishedGood)
    {
        try
        {
            return CheckLoadUpdates(finishedGood);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching customer data: {ex.Message}", ex);
        }
    }

    private UnitDto? CheckLoadUpdates(DataTransactionDto t)
    {
        try
        {
            return t.TransactionType switch
            {
                CTIDBConstants.TRX_LoadAdded => ProcessLoad(t, TransactionType.ADDED),
                CTIDBConstants.TRX_LoadConfirmed or CTIDBConstants.TRX_PlantFloorLoadTagPrinted => ProcessLoad(t, TransactionType.CONFIRMED),
                CTIDBConstants.TRX_LoadModified => ProcessLoad(t, TransactionType.MODIFIED),
                CTIDBConstants.TRX_LoadMoved => ProcessLoad(t, TransactionType.MOVED),
                CTIDBConstants.TRX_LoadReassigned => ProcessLoad(t, TransactionType.REASSIGN),
                _ => null
            };
        }
        catch(Exception ex)
        {
            Debug.WriteLine(ex);
            return null;
        }
    }

    private UnitDto? ProcessLoad(DataTransactionDto dataTransaction, TransactionType action)
    {
        int loadID = dataTransaction.TransactionType == CTIDBConstants.TRX_PlantFloorLoadTagPrinted
            ? dataTransaction.DataInt9
            : dataTransaction.DataInt1;

        var load = dbContext.LoadtagData.FirstOrDefault(x => x.TagNumber == loadID);
        if (load == null || load.OpsigalCount == 0)
        {
            var unitDto = new UnitDto();
            unitDto.TransactionLink = dataTransaction.TransactionLink;
            return unitDto;
        }
            

        int locationFrom = load.StationIdx ?? 0;
        var order = dbContext.Orders.Include(x => x.Plant).FirstOrDefault(x => x.OrderLink == load.LoadtagIdx);
        if (order == null)
        {
            var unitDto = new UnitDto();
            unitDto.TransactionLink = dataTransaction.TransactionLink;
            return unitDto;
        }
        ;

        Operation[] operations;
        if ((load.CombinationLink ?? 0) > 0)
        {
            operations = dbContext.Operations
                .Where(x => x.CombinationLink == load.CombinationLink && x.CLevelIndex == (load.Knife ?? 0))
                .ToArray();
        }
        else
        {
            operations = dbContext.Operations
                .Where(x => x.OrderLink == load.LoadtagIdx &&
                    (x.OperationNo == load.OperationNo || (x.OperationNo <= 10 && load.OperationNo <= 10)))
                .ToArray();
        }
        var operation1 = operations.FirstOrDefault();
        var location = DataCache.Loadtag_Station_ByLink.TryGetValue(locationFrom, out var loc) ? loc : null;
        int palletTypeLink;
        var result = int.TryParse(order.PalletType, out palletTypeLink);
        var orderCustomer = dbContext.Customers.FirstOrDefault(x => x.CustomerLink == order.CustomerLink);
        int? key = result ? palletTypeLink : orderCustomer?.DefPalletTypeLink;
        var pallet = key.HasValue && DataCache.PalletType_ByLink.TryGetValue(key.Value, out var pal) ? pal : null;
        var plant = order.Plant;
        return CreateObject(dataTransaction, load, operation1, order, location, plant, pallet, action, orderCustomer);
    }

    private UnitDto CreateObject(DataTransactionDto dataTransaction,
        LoadTag_Data load, Operation? operation1, Order order,
        LoadTag_Station? location, Plant? plant, PalletType? pallet, TransactionType action, Customer? OrderCustomer)
    {
        string locationID = location?.StationName ?? string.Empty;
        int sheetsPerLoad = 0; int stacksPerLoad = 0;
        string loadNumber = load.LoadNumber ?? string.Empty;
        DateTime eventDateTime = dataTransaction.EventDateTime ?? DateTime.MinValue;

        Machine? opMachine = null;
        if (operation1 != null)
        {
            opMachine = dbContext
                .Machines
                .Where(x => x.Arealink == operation1.OPMachineLink)
                .FirstOrDefault();
        }

        Estimate? estimate = dbContext
            .Estimates
            .Where(x => x.EstimateLink == order.EstimateLink)
            .FirstOrDefault();

        Areashft? areashft = null;
        if (opMachine != null && operation1 != null)
            areashft = dbContext.Areashfts.Where(x => x.AreaLink == operation1.OPMachineLink).FirstOrDefault();

        var orderSpec = dbContext.Specs
            .Where(x => x.SpecLink == order.SpecLink)
            .FirstOrDefault();

        int numberout = (orderSpec?.NumberUpWidth ?? 0) * (orderSpec?.NumberUpLength ?? 0);
        double sheetDimension = (order.BlankWidth) * (order.BlankLength);
        int itemsPerBundle = order.ItemsPerBundle.GetValueOrDefault(1);

        if (dataTransaction.TransactionType == CTIDBConstants.TRX_PlantFloorLoadTagPrinted)
        {
            locationID = dataTransaction.DataStr4 ?? string.Empty;
            sheetsPerLoad = dataTransaction.DataInt7;
        }
        else if (dataTransaction.TransactionType == CTIDBConstants.TRX_LoadAdded)
        {
            sheetsPerLoad = load.SheetsPerload.GetValueOrDefault(0);
            stacksPerLoad = dataTransaction.DataInt6;
        }
        else
        {
            locationID = location?.StationName ?? string.Empty;
            sheetsPerLoad = load.SheetsPerload.GetValueOrDefault(0);
        }

        return new UnitDto()
        {
            TransactionLink = dataTransaction.TransactionLink,
            SpecID = order.SpecId ?? string.Empty,
            SpecDescription = order.SpecId ?? string.Empty,
            Cost = estimate != null ? GetCost(estimate) : 0, //Shouldn't this be actual cost here ?
            Header = new HeaderDto()
            {
                FGStatus = isLoadFG(load, order) ? "FG" : "WIP",
                PlantID = plant?.PlantID ?? string.Empty,
                TransactionType = action.ToString(),
                SendDate = eventDateTime,
                LocationID = locationID,
                WarehouseID = location?.WarehouseLink?.ToString() ?? string.Empty,
                WorkstationID = locationID,
            },
            OrderInfo = new FGOrderInfoDto()
            {
                CustomerBillToID = OrderCustomer?.CustId ?? string.Empty,
                CustomerName = OrderCustomer?.Name ?? string.Empty,
                OrderID = order.OrderId ?? string.Empty,
                PartID = order.PartId ?? string.Empty,
                SplitNumber = operation1 != null ? operation1.SplitNumber.ToString() : string.Empty,
                CustomerShipToID = OrderCustomer?.CustId ?? string.Empty
            },
            DefaultSchemeAgencyID = "PBS",
            PalletInfo = new PalletInfoDto()
            {
                PalletID = pallet?.PalletId ?? string.Empty,
                PalletName = pallet?.PalletDescription ?? string.Empty,
                PalletType = order.PalletType ?? string.Empty,
                PalletCreatedDate = eventDateTime,
                PalletLength = pallet?.PalletLength ?? 0,
                PalletWidth = pallet?.PalletWidth ?? 0,
                PalletQuantity = sheetsPerLoad,
                PalletOverallHeight = pallet?.PalletHeight ?? 0,
                PalletOverallLength = 0,
                PalletOverallWidth = 0,
            },
            Quantities = new QuantitiesDto()
            {
                TotalQuantity = sheetsPerLoad,
                AreaPerPiece = numberout == 0 ? 0 : sheetDimension / numberout,
                Sheets = sheetsPerLoad,
                WeightPerPiece = order.WeightPerPiece.GetValueOrDefault(0),
            },
            UnitInfo = new UnitInfoDto()
            {
                Barcode = load.TagNumber?.ToString() ?? string.Empty,
                CreatedDate = eventDateTime,
                UniqueUnitID = load.TagNumber?.ToString() ?? string.Empty,
                LoadNumber = loadNumber,
                BundlesOnUnit = order.ItemsPerUnit.GetValueOrDefault(0) / (itemsPerBundle == 0 ? 1 : itemsPerBundle),
                BatchAttribute = load.TagNumber?.ToString() ?? string.Empty,
                BatchExpiryDate = order.DueDateTime,
                ItemsPerBundle = order.ItemsPerBundle.GetValueOrDefault(0),
                StacksPerUnit = (load.StacksPerload.GetValueOrDefault(0) > 0)
                                ? (load.SheetsPerload.GetValueOrDefault(0) / load.StacksPerload.GetValueOrDefault(1))
                                : load.SheetsPerload.GetValueOrDefault(0),
                PricePerThousand = order.PriceVariable.GetValueOrDefault(0),
                UnitOfMeasure = "Each",
                IsReprinteded = 0,
            },
            ManufacturingInfo = new ManufacturingInfoDto()
            {
                ConvertingStepNumber = operation1?.OperationNo ?? 0,
                MachineID = operation1 != null ? opMachine?.MachineID ?? string.Empty : string.Empty,
                ShiftID = operation1 != null ? areashft?.ShiftID ?? string.Empty : string.Empty,
                CrewLeaderID = operation1 != null ? areashft?.CrewID ?? string.Empty : string.Empty,
            },
            UnitDessingInfo = new UnitDressingInfoDto()
            {
                Pattern = order.StackingPatternId ?? string.Empty,
                StrappingID = order.StrappingCode ?? string.Empty,
                StrappingPressure = string.Empty,
            },
        };
    }

    private bool isLoadFG(LoadTag_Data load, Order order)
    {
        if (load.OpsigalCount != null && load.OpsigalCount > 0)
            return true;

        var isFG = false;

        if (load.CombinationLink.HasValue)
        {
            isFG = (order.SheetOrder.HasValue && (int)order.SheetOrder.Value == 1);
        }
        else
        {
            var operationNext = dbContext
                .Operations
                .Include(x => x.Machine)
                .Where(x => x.OrderLink == order.OrderLink)
                .Where(x => x.OperationNo > load.OperationNo)
                .OrderBy(x => x.OperationNo)
                .Select(x => new { x.OperationLink, ShippingFlag = x.Machine != null ? (short?)x.Machine.ShippingFlag : null })
                .FirstOrDefault();

            if (operationNext == null)
            {
                isFG = true;
            }
            else
            {
                int shippingFlagValue =
                    operationNext.ShippingFlag.HasValue
                    ? (int)operationNext.ShippingFlag
                    : 0;

                isFG = shippingFlagValue == 1;
            }
        }

        return isFG;
    }

    private double GetCost(Estimate estimate)
    {
        double cost = 0;

        if (estimate.CostFixed.HasValue)
            cost += estimate.CostFixed.Value;

        if (estimate.CostVariable.HasValue)
            cost += estimate.CostVariable.Value;

        return cost;
    }
}