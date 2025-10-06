using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.ctidb.model;
using corr.integration.domain;
using CTI.RollStockManagementService.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using System.Data;
using System.Linq.Expressions;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json.Nodes;
using static corr.integration.infrastructure.Units;

namespace corr.integration.daolayer;

public class SupplierDao : ISupplierDao 
{
    IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private IConfiguration _configuration;

    CorrDataDbContext dbContext;

    public SupplierDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration, CorrDataDbContext ctiDbContext)
    {
        _connection = connection.GetSqlConnection();
        _httpClient = httpClient;
        _configuration = configuration;
        dbContext = ctiDbContext;
    }

    public async Task<List<ExportData<SupplierExportDto>>> GetAllSuppliers(string query)
    {
        var result = await _connection.QueryAsync<SupplierDto>(query);
        return result.Select(x =>
        {
            return new ExportData<SupplierExportDto>
            {
                Data = GetSupplierSync(x),
            };
        }).ToList();
    }

    public async Task<List<ExportData<SupplierExportDto>>> GetAllSuppliersData(string query)
    {
        var result = (await _connection.QueryAsync<SupplierDto>(query)).ToList();

        return result.Select(x =>
        {
            return new ExportData<SupplierExportDto>
            {
                Data = GetSupplierSync(x),
                // Extra = new Dictionary<string, string>() {
                //     { "SupplierPayload", GetSupplierSync(x) }
                // }
            };
        }).ToList();

    }

    public SupplierExportDto GetSupplier(int suppKey)
    {
        try
        {

            Supplier supplier = dbContext.Suppliers.Single(s => s.SupplierLink == suppKey);
            var SuppCurrency = dbContext.Currencies
                .Where(c => c.CurrencyLink == supplier.CurrencyLink)
                .FirstOrDefault();

            var SuppCustomer = dbContext.Customers
            .FirstOrDefault(c => c.CustomerLink == supplier.CustomerLink);

            var supplierPlant = dbContext.Plants
                .Where(p => p.Plantlink == supplier.PlantLink)
                .FirstOrDefault();

            // var supplierShipzone = dbContext.Shipzones
            // .Where(s => s.ShipzoneCode == supplier.Shipzone)

            var SupplierExportDto = new SupplierExportDto
            {
                SupplierLink = supplier.SupplierLink,
                SupplierCode = supplier.SupplierId,
                SecondarySupplierCode = supplier.SecondarySupplierCode,
                Name = supplier.Name,
                SupplierType = GetSupplierTypeName(supplier.SupplierType), // Convert enum to string
                EDIActive = supplier.EnableEdi == "1",
                Currency = SuppCurrency?.CurrType,
                MappedCustomerID = SuppCustomer?.CustId,
                AllowBoardCollection = supplier.DataInt2301 == 1,
                FiscalClassificationCode = supplier.DataStr2301,
                Plant = new IPlantDto
                {
                    ID = supplierPlant?.PlantID,
                    Name = supplierPlant?.PlantName,
                },
                DeliveryTerms = new DeliveryTermsDto
                {
                    MinUnder = supplier.MinUnder,
                    MaxOver = supplier.MaxOver,
                    LeadTime = supplier.LeadTime1,
                },

                Warehouse = new WarehouseDto
                {
                    DrivingDistance = UnitConversion.Save_AsUnit(UnitDataTypes.DISTANCE, (double?)supplier.DataFloat2301),
                    DrivingDuration = (int?)supplier.DataInt2302
                },

                Address = new AddressDto
                {
                    Address1 = supplier.Address1,
                    Address2 = supplier.Address2,
                    City = supplier.City,
                    State = ExternalCode.GetExternalISOCodeId(supplier.State, ExternalCode.ExternalCodeDictionaryTypes.SUBDIVISION, dbContext),
                    Zip = supplier.Zip,
                    Country = ExternalCode.GetExternalISOCodeId(supplier.Country, ExternalCode.ExternalCodeDictionaryTypes.COUNTRY, dbContext),
                    Phone = supplier.Phone
                },

                Contact = new ContactDto
                {
                    EMail = supplier.Email,
                    Phone = supplier.Phone,
                    Fax = supplier.Fax,
                },
            };


            SupplierExportDto.ShippingMethod = new List<ShippingMethodDto>();
            if (supplier.DataStr2302 != null && supplier.DataStr2302.Length > 0)
            {
                var selectedShippingMethods = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Supplier.ShippingMethodInfo>>(supplier.DataStr2302);
                selectedShippingMethods.ForEach(x =>
                {
                    SupplierExportDto.ShippingMethod.Add(new ShippingMethodDto
                    {
                        ShippingMethodID = dbContext.ShippingMethods.Where(s => s.ShippingMethodLink == x.ShippingMethodLink).Select(s => s.ShippingMethodId).FirstOrDefault(),
                        IsDefault = x.IsDefault
                    });
                });

            }


            SupplierExportDto.GradePriceList = new List<GradePriceListDto>();
            var supplierGradePriceLists = dbContext.SupplierGradePriceLists
                .Where(g => g.SupplierLink == supplier.SupplierLink)
                .ToList();

            foreach (var g in supplierGradePriceLists)
            {
                SupplierExportDto.GradePriceList.Add(new GradePriceListDto
                {
                    PriceListID = g.PlgradeLink,
                    StartDate = g.EffectiveEndDate,
                    EndDate = g.EffectiveEndDate
                });
            }
            SupplierExportDto.PriceList = new List<PriceListDto>();

            var SupplierAdderPriceLists = dbContext.SupplierAdderPriceLists
                .Where(p => p.SupplierLink == supplier.SupplierLink)
                .ToList();
            foreach (var p in SupplierAdderPriceLists)
            {
                SupplierExportDto.PriceList.Add(new PriceListDto
                {
                    PriceListID = p.PladderLink,
                    StartDate = p.EffectiveStartDate,
                    EndDate = p.EffectiveEndDate
                });
            }

            SupplierExportDto.ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, supplier.SupplierLink, ExternalCode.ExternalCodeTypes.SUPPLIER);

            return SupplierExportDto;


        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching Supplier data: {ex.Message}", ex);
        }
    }
    private SupplierExportDto GetSupplierSync(SupplierDto x)
    {
        return GetSupplier(x.SupplierLink);            
    }

    public static string GetSupplierTypeName(int? value)
    {
        switch (value)
        {
            case (int)Supplier.SupplierTypes.RollStock:
                return "RollStock";
            case (int)Supplier.SupplierTypes.RollStockMill:
                return "RollStockMill";
            case (int)Supplier.SupplierTypes.RollStockOther:
                return "RollStockOther";
            case (int)Supplier.SupplierTypes.Board:
                return "Board";
            case (int)Supplier.SupplierTypes.Tool:
                return "Tool";
            case (int)Supplier.SupplierTypes.OtherMaterials:
                return "OtherMaterials";
            default:
                return "RollStock";
        }
    }
}