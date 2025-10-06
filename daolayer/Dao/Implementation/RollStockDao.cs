using System.Data;
using System.Linq.Expressions;
using System.Text.Json.Nodes;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;


namespace corr.integration.daolayer;


public class RollStockDao : IRollStockDao
{
    private static class RollStockConstants
    {
        public const int ShipmentReceivedStatus = 1;
        public const int ShipmentInTransitStatus = 0;
        public const int ShipmentEdiError = -10;
        public const int ShipmentEdiShipment = -5;
        public const int ShipmentReceived = 1;
        public const int ShipmentUnloading = 2;
        public const int ShipmentQueued = 3;
        public const int DefaultSupplierLink = -100;
        public const string ErrorNoASN = "No ASN data provided.";
        public const string ErrorShipmentIdRequired = "Shipment ID is required.";
        public const string ErrorNoShipmentOrSupplier = "No shipment or supplier data provided.";
        public const string ErrorSupplierCodeRequired = "Supplier code is required.";
        public const string ErrorSupplierNotFound = "Supplier not found.";
        public const string ErrorNoBillToCustomer = "No Bill To Customer data provided.";
        public const string ErrorBillToCustomerIdRequired = "Bill To Customer ID is required.";
        public const string ErrorBillToCustomerNotFound = "Bill To Customer not found.";
        public const string ErrorNoShipToCustomer = "No Ship To Customer data provided.";
        public const string ErrorShipToCustomerIdRequired = "Ship To Customer ID is required.";
        public const string ErrorShipToCustomerNotFound = "Ship To Customer not found.";
        public const string ErrorNoPurchaseOrders = "No Purchase Orders provided.";
        public const string ErrorPurchaseOrderNumberRequired = "Purchase Order number is required.";
        public const string ErrorNoPurchaseOrderLines = "No Purchase Order lines provided.";
        public const string ErrorItemDimensionsRequired = "Item dimensions and weight are required.";
        public const string ErrorShipDateRequired = "Ship Date and Order Date are required.";
        public const string ErrorGrossWeightRequired = "Total Gross Weight and Gross Volume are required.";
    }

    IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private IConfiguration _configuration;

    public RollStockDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration)
    {
        _connection = connection.GetSqlConnection();
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<List<ExportData<ASNRootDto>>> GetAllRollStocks(string query)
    {
        var result = await _connection.QueryAsync<ASNRootDto>(query);
        return result.Select(x =>
        {
            return new ExportData<ASNRootDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                { "Key", "Value" }
            }
            };
        }).ToList();
    }

    public async Task<List<ExportData<ASNRootDto>>> GetAllRollStocksData(string query)
    {
        var result = (await _connection.QueryAsync<ASNRootDto>(query)).ToList();

        return result.Select(x =>
        {
            return new ExportData<ASNRootDto>
            {
                Data = x,
                Extra = new Dictionary<string, string>() {
                    { "RollStockPayload", GetRollStockSync(x) }
            }
            };
        }).ToList();

    }    


    private string GetRollStockSync(ASNRootDto x)
    {
        return "";
    }
}