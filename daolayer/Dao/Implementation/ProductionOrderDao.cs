using System.Data;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.ctidb.model;
using corr.integration.domain;
using CTI.RollStockManagementService.Utilities;
using Dapper;
using EFI.COM.OAGIS.V4;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using corr.integration.infrastructure.ctidbrepo;
using System.Runtime.Serialization.DataContracts;
using System.Runtime.Serialization;
using corr.integration.core.repo;

namespace corr.integration.daolayer;

public class ProductionOrderDao : IProductionOrderDao
{
    IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private IConfiguration _configuration;
    private string ProductionOrderResponse;
    private CorrDataDbContext dbContext;
    private IProductSpecDao ProductSpecDao;


    public ProductionOrderDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration, CorrDataDbContext dbContext, IProductSpecDao _ProductSpecDao)
    {
        _connection = connection.GetSqlConnection();
        _httpClient = httpClient;
        _configuration = configuration;
        this.dbContext = dbContext;
        ProductSpecDao = _ProductSpecDao;
    }

    public async Task<List<ExportData<ProductionOrderExportDto>>> GetAllProductionOrders(string query)
    {
        var result = await _connection.QueryAsync<ProductionOrderQueryDto>(query);
        return result.Select((x, i) =>
        {
            return new ExportData<ProductionOrderExportDto>
            {
                Data = GetProductionOrderSync(x)             
            };
        }).ToList();

    }

    public async Task<List<ExportData<ProductionOrderExportDto>>> GetAllProductionOrdersData(string query)
    {
        //UnitConversion.setDefaultCurrency(dbContext, -1);
        var result = (await _connection.QueryAsync<ProductionOrderQueryDto>(query)).ToList();

        return result.Select((x, i) =>
        {
            return new ExportData<ProductionOrderExportDto>
            {
                Data = GetProductionOrderSync(x)             
            };
        }).ToList();

    }

    // public async Task<List<ExportData<ProductionOrderExportDto>>> GetAllProductionOrdersData(string query)
    // {
    //     var result = (await _connection.QueryAsync<ProductionOrderExportDto>(query)).ToList();

    //     if (result != null && result.Count > 0)
    //     {
    //         dynamic ProductionOrderResponse = GetProductionOrderSync(result).GetAwaiter().GetResult();
    //         return result.Select(x =>
    //         {
    //             return new ExportData<ProductionOrderExportDto>
    //             {
    //                 Data = x,
    //                 Extra = GetData(ProductionOrderResponse, x)
    //                 //Extra = new Dictionary<string, string>() {                    { "ProductionOrderPayload", GetProductionOrderSync(x) }}
    //             };
    //         }).ToList();
    //     }
    //     return null;
    // }

    private Dictionary<string, string> GetData(dynamic ProductionOrderResponse, ProductionOrderQueryDto x)
    {
        Dictionary<string, string> extra = new Dictionary<string, string>();
        if (ProductionOrderResponse != null && ProductionOrderResponse.Count > 0)
        {
            foreach (var item in ProductionOrderResponse)
            {
                if (item.ProductionOrderLink == x.OrderLink)
                {
                    extra.Add("ProductionOrderPayload", JsonConvert.SerializeObject(item, Formatting.Indented));
                    break;
                }
            }
        }
        return extra;

    }

    private ProductionOrderExportDto GetProductionOrderSync(ProductionOrderQueryDto x)
    {
        try
        {
            UnitConversion.setDefaultCurrency(dbContext, -1);
            return GetProductionOrder(x);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching customer data: {ex.Message}", ex);
        }
    }
    public ProductionOrderExportDto GetProductionOrder(int orderLink)
    {
        var x = new ProductionOrderQueryDto { OrderLink = orderLink };
        return GetProductionOrder(x);
    }

    public ProductionOrderExportDto GetProductionOrder(ProductionOrderQueryDto x)
    {
        Order order = null;
        try
        {
            order = dbContext.Orders
            .Include(o => o.TrakStat)
                .FirstOrDefault(o => o.OrderLink == x.OrderLink);

            if (order == null)
            {
                return null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex); // or log it
        }

        try
        {
            // Refactored: Extracted mapping logic to private methods for clarity and maintainability
            var orderDto = MapOrderToDto(order, x);
            return orderDto;
        }
        catch (Exception ex)
        {
            // Log the error
            var errorMessage = $"Error in GetOrder: {ex.Message}";
            var orderDto = new ProductionOrderExportDto()
            {
                OrderLink = order.OrderLink,
                OrderID = order.OrderId,
                ActionCode = "Rejected",
                Errors = new List<ModelError> { new ModelError("", errorMessage) },
            };
            return orderDto;
        }
    }

    // --- Refactored mapping methods ---
    private ProductionOrderExportDto MapOrderToDto(Order order, ProductionOrderQueryDto x)
    {
        Customer orderCustomer = dbContext.Customers
            .FirstOrDefault(c => c.CustomerLink == order.CustomerLink);

        SalesLine ordersalesLine = dbContext.SalesLines
            .Include(sl => sl.ProductRevision)
                .ThenInclude(pr => pr.Product)
            .Include(sl => sl.EstimatePrice)

            .FirstOrDefault(sl => sl.SalesLineLink == order.SalesLineLink);

        Sale sale = dbContext.Sales
            .FirstOrDefault(s => s.SalesLink == ordersalesLine.SalesLink);

        var dto = new ProductionOrderExportDto();

        dto.TransactionLink = x.TransactionLink;

        dto.OrderLink = order.OrderLink;
        dto.OrderID = order.OrderId;
        dto.CustomerPO = order.CustPo;
        dto.OrderDate = order.DateTimeEntered;
        dto.SalesLink = order.SalesLineLink;
        dto.Customer = MapCustomerToDto(orderCustomer);
        dto.OrderType = new CodeDescriptionDto
        {
            Code = sale.SalesType.ToString(),
            Description = Sale.SalesOrderTypesDictionary.ContainsKey((int)sale.SalesType) ? Sale.SalesOrderTypesDictionary[(int)sale.SalesType] : string.Empty
        };
        dto.Status = new CodeDescriptionDto()
        {
            Code = order.TrakStat.TrackingStatus.ToString(),
            Description = order.TrakStat.StatusDescription
        };
        dto.SalesOrderLine = MapSalesOrderLineToDto(ordersalesLine, orderCustomer);
        dto.OrderTotal = new AmountCurrencyDto
        {
            Amount = ordersalesLine.PriceTotal,
            Currency = UnitConversion.getDefaultCurrency()
        };
        dto.Quantity = order.TotalItemsRequired;
        dto.UnitOfMeasure = "EACH"; //CalculateUnitOfMeasure(getPricingUnit(ordersalesLine));
        dto.StartDate = order.PrefProductionDateTime;
        dto.EndDate = order.CompletedDateTime;
        dto.Priority = order.OrderPriority == 1 ? "High" :
                   order.OrderPriority == 0 ? "Low" : "Normal";
        dto.CreatedBy = order.SalesCode;
        dto.CreatedAt = order.DateTimeEntered;
        dto.Notes = order.SpecialInstructions;
        dto.Product = new POProductDto
        {
            ProductID = order.SpecId,
            SpecLink = order.SpecLink,
            Description = order.ProductDescription,
            CustItemID = order.CustItemId,
            ItemSpec = getItemSpec(order, ordersalesLine)
        };

        dto.Warehouse = null;



        // Only fetch and assign Warehouse if WarehouseLink is not null
        if (order.WarehouseLink != null)
        {
            var warehouseEntity = dbContext.Warehouses.FirstOrDefault(w => w.WarehouseLink == order.WarehouseLink);
            if (warehouseEntity != null)
            {
                dto.Warehouse = new POWarehouseDto
                {
                    WarehouseID = warehouseEntity.WarehouseId,
                    Name = warehouseEntity.Description ?? string.Empty,
                    Zone = order.Shipzone,
                    //StorageType = order.StorageType,

                };

                return dto;
            }
        }
        return dto;
    }

    private ProductSpecDto getItemSpec(Order order, SalesLine salesLine)
    {
        return ProductSpecDao.GetProductSpec(salesLine.ProductRevision.ProductLink, salesLine.ProductRevisionLink, order.EstimateLink);
    }

    private SOCustomerDto MapCustomerToDto(Customer customer)
    {
        if (customer == null)
            return null;
        return new SOCustomerDto
        {
            CustID = customer.CustId,
            Name = customer.Name,
            CustomerLink = customer.CustomerLink,
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, customer.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER),
            Address = getAddress(customer)
        };
    }

    private SalesOrderLineDto MapSalesOrderLineToDto(SalesLine salesLine, Customer customer)
    {
        if (salesLine == null)
            return null;

        var dto = new SalesOrderLineDto();
        dto.LineNum = salesLine.SalesLineNumber;
        dto.SalesLineLink = salesLine.SalesLineLink;
        dto.CustomerLineNum = salesLine.CustomerLineNumber;

        // Defensive: handle missing status dictionary entry
        string statusDesc = string.Empty;
        statusDesc = ((Order.OrderStatus)salesLine.OrderStatus).ToString();
        dto.LineStatus = new CodeDescriptionDto
        {
            Code = salesLine.OrderStatus.ToString(),
            Description = statusDesc
        };

        dto.OrderManufacturingStatus = getManufacturingStatus(salesLine);
        dto.LineItem = MapLineItemToDto(salesLine);
        dto.OrderQuantity = new QuantityDto
        {
            UnitOfMeasure = "EACH", //CalculateUnitOfMeasure(getPricingUnit(salesLine)),
            Quantity = salesLine.Quantity,
        };
        dto.LineAmount = new AmountCurrencyDto
        {
            Amount = salesLine.PriceTotal,
            Currency = UnitConversion.getDefaultCurrency()
        };
        dto.DueDate = salesLine.DueDate;
        dto.QuantityMin = salesLine.QuantityMin;
        dto.QuantityMax = salesLine.QuantityMax;
        dto.LineDelivery = GetLineDelivery(salesLine);
        dto.OrderHolds = GetOrderHolds(salesLine);
        dto.ShipTo = customer != null ? MapCustomerToDto(customer) : null;
        return dto;
    }

    private LineItemDto MapLineItemToDto(SalesLine salesLines)
    {
        return new LineItemDto
        {
            ID = salesLines.ProductRevision.Product.SpecId,
            Spec = new SpecDto
            {
                ID = salesLines.ProductRevision.Product.SpecId,
                Description = salesLines.ProductRevision.Product.SpecId,
                Revision = new RevisionDto
                {
                    ID = salesLines.ProductRevision.RevisionNumber,
                    Description = salesLines.ProductRevision.RevisionId,
                }
            },
            UnitPrice = new UnitPriceDto
            {
                PriceVariable = salesLines.PriceVariable,
                PriceFixed = salesLines.PriceFixed,
                UnitOfMeasure = getPricingUnitName(salesLines.EstimatePrice.PricingUnit),
            },
        };
    }

    private short? getPricingUnit(SalesLine salesLines)
    {
        var ord = salesLines.Orders.FirstOrDefault(x => x.PbsorderType == Order.OrderTypes.Delivery || x.PbsorderType == Order.OrderTypes.ManufacturingAndDelivery || x.PbsorderType == Order.OrderTypes.Consignment);
        if (ord != null)
        {
            return ord.PricingUnits;
        }
        return 1;
    }

    private string CalculateUnitOfMeasure(short? uom)
    {
        switch (uom)
        {
            case PricingUnits.PerOne:
                return "Each";
            case PricingUnits.PerAreaLarge:
                return "MSF";
            case PricingUnits.PerOneThousand:
            default:
                return "M";
        }
    }

    private AddressDto getAddress(Customer customer)
    {
        var address = customer.Addresses?.Select(a => new AddressDto
        {
            Name = a.Name ?? string.Empty,
            Country = ExternalCode.GetExternalISOCodeId(a.Country, ExternalCode.ExternalCodeDictionaryTypes.COUNTRY, dbContext),
            City = a.City ?? string.Empty,
            State = ExternalCode.GetExternalISOCodeId(a.State, ExternalCode.ExternalCodeDictionaryTypes.SUBDIVISION, dbContext),
            Address1 = a.Address1 ?? string.Empty,
            Address2 = a.Address2 ?? string.Empty,
            Zip = a.Zip ?? string.Empty,
            Phone = a.Phone ?? string.Empty,
            AddressLink = a.AddressLink,
            AddressID = a.AddressId,
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, a.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS)
        }).FirstOrDefault();

        return address;
    }

    Func<int, string> getPricingUnitName = (int pricingUnit) =>
                       EstimatePrice.PricingUnitsDictionary.ContainsKey(pricingUnit) ?
                       EstimatePrice.PricingUnitsDictionary[pricingUnit] : string.Empty;

    private List<LineDeliveryDto> GetLineDelivery(SalesLine salesLines)
    {
        List<LineDeliveryDto> lineDeliveryDtos = new List<LineDeliveryDto>();
        foreach (var lineDelivery in salesLines.Orders)
        {
            if (lineDelivery.PbsorderType == Order.OrderTypes.Delivery || lineDelivery.PbsorderType == Order.OrderTypes.ManufacturingAndDelivery || lineDelivery.PbsorderType == Order.OrderTypes.Consignment)
            {
                lineDeliveryDtos.Add(new LineDeliveryDto()
                {
                    OrderID = lineDelivery.OrderId,
                    DeliveryStatus = new CodeDescriptionDto()
                    {
                        Code = lineDelivery.DeliveryStatus.ToString(),
                        Description = lineDelivery?.DeliveryStatus != null ? ((Order.OrderStatus)lineDelivery.DeliveryStatus).ToString() : ""
                    },
                    PartID = lineDelivery.PartId,
                    Quantity = lineDelivery.TotalItemsRequired,
                    DueDate = lineDelivery.DueDateTime,

                    BOL = getBol(lineDelivery),
                    Invoice = getInvoice(lineDelivery),

                });

            }
        }
        return lineDeliveryDtos;
    }

    private CodeDescriptionDto getManufacturingStatus(SalesLine salesLines)
    {
        var ord = salesLines.Orders.FirstOrDefault(x => x.PbsorderType == Order.OrderTypes.Delivery || x.PbsorderType == Order.OrderTypes.ManufacturingAndDelivery || x.PbsorderType == Order.OrderTypes.Consignment);
        if (ord != null)
        {
            return new CodeDescriptionDto()
            {
                Code = ord.TrakStat.TrackingStatus.ToString(),
                Description = ord.TrakStat.StatusDescription
            };
        }
        return null;

    }

    private List<CodeDescriptionDto> GetOrderHolds(SalesLine salesLines)
    {
        var ord = salesLines.Orders.FirstOrDefault(x => x.PbsorderType == Order.OrderTypes.Delivery || x.PbsorderType == Order.OrderTypes.ManufacturingAndDelivery || x.PbsorderType == Order.OrderTypes.Consignment);
        if (ord != null)
        {
            return ord.OrderHolds.Select(x => new CodeDescriptionDto
            {
                Code = x.OrderHoldReasonLink.ToString(),
                Description = x.OrderHoldReason.HoldDescription
            }).ToList();
        }
        return null;

    }
    private List<SOInvoiceDto> getInvoice(Order lineDelivery)
    {
        List<SOInvoiceDto> invoiceDtos = new List<SOInvoiceDto>();
        var lineDeliveryInvoiceItems = dbContext.InvoiceItems
            .Include(ii => ii.Invoice)
            .Where(ii => ii.OrderLink == lineDelivery.OrderLink)
            .ToList();
        foreach (var invoice in lineDeliveryInvoiceItems)
        {
            var BillOfLading = dbContext.BillOfLadings
                .FirstOrDefault(b => b.BillOfLadingLink == invoice.BillOfLadingLink);
            invoiceDtos.Add(new SOInvoiceDto()
            {
                InvoiceID = invoice.Invoice?.InvoiceId,
                BOLNumber = BillOfLading?.BillOfLadingLink,
                InvoiceDate = invoice.Invoice.InvoiceDate,
                InviceStatus = getInvoiceStatusName(invoice.Invoice.BilledFlag),
                InvoiceTotal = invoice.Invoice.GetTotalInvAmtForOrder(lineDelivery)


            });
        }
        return invoiceDtos;

    }

    string getInvoiceStatusName(short? intValue)
    {
        if (intValue == null)
            return string.Empty;
        return Enum.GetValues(typeof(Invoice.BilledFlags))
           .Cast<Invoice.BilledFlags>()
           .Where(i => (int)i == intValue).Select(i => i.ToString()).FirstOrDefault();
    }


    private List<BolDto> getBol(Order lineDelivery)
    {

        List<BolDto> bolDtos = new List<BolDto>();
        foreach (var bol in lineDelivery.BOLItems)
        {
            var BillOfLading = dbContext.BillOfLadings
                .FirstOrDefault(b => b.BillOfLadingLink == bol.BillOfLadingLink);
            bolDtos.Add(new BolDto()
            {
                BOLItemLink = bol.BolitemLink,
                BOLNumber = bol.BillOfLadingLink,
                BOLDate = BillOfLading.ShipDate,
                //TruckID = BillOfLading.Trailer.TrailerID,
                QuantityShipped = bol.ShippedQty

            });
        }
        return bolDtos;
    }
}