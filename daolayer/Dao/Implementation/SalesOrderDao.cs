using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.ctidb.model;
using corr.integration.domain;
using CTI.RollStockManagementService.Utilities;
using Dapper;
using EFI.COM.OAGIS.V4;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace corr.integration.daolayer;

public class SalesOrderDao : ISalesOrderDao
{
    private readonly IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly CorrDataDbContext dbContext;
    private string SalesOrderResponse;

    public SalesOrderDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration, CorrDataDbContext ctiDbContext)
    {
        _connection = connection.GetSqlConnection();
        dbContext = ctiDbContext;
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<List<ExportData<SalesOrderDto>>> GetAllSalesOrders(string query)
    {
        UnitConversion.setDefaultCurrency(dbContext, -1);
        var result = await _connection.QueryAsync<SalesOrderQueryDto>(query);
        return result.Select(x =>
        {
            return new ExportData<SalesOrderDto>
            {
                Data = GetSalesOrderSync(x),                            
            };            
        }).ToList();
    }

    public async Task<List<ExportData<SalesOrderDto>>> GetAllSalesOrdersData(string query)
    {
        UnitConversion.setDefaultCurrency(dbContext, -1);
        var result = (await _connection.QueryAsync<SalesOrderQueryDto>(query)).ToList();

        return result.Select((x, i) =>
        {
            return new ExportData<SalesOrderDto>
            {
                Data = GetSalesOrderSync(x),                            
            };
        }).ToList();
    }

    private SalesOrderDto? GetSalesOrderSync(SalesOrderQueryDto salesOrder)
    {
        return GetSalesOrder(salesOrder.SalesLink);
    }

    public SalesOrderDto? GetSalesOrder(int id)
    {
        var salesOrder = dbContext.Sales.AsNoTracking()
            .Include(x => x.Customer)
                .ThenInclude(c => c.Addresses)
            .Include(x => x.SalesLines)
                 .ThenInclude(sl => sl.ProductRevision)
                     .ThenInclude(pr => pr.Product)
            .Include(x => x.SalesLines)
                 .ThenInclude(sl => sl.Orders)
                    .ThenInclude(o => o.TrakStat)
            .Include(x => x.SalesLines)
                 .ThenInclude(sl => sl.Orders)
                     .ThenInclude(o => o.OrderHolds!)
                            .ThenInclude(oh => oh.OrderHoldReason)                    
            .Include(x => x.SalesLines)
                 .ThenInclude(sl => sl.EstimatePrice)                      

            .FirstOrDefault(x => x.SalesLink == id);

        if (salesOrder == null)
        {
            return null;
        }

        try
        {
            return MapSalesOrderToDto(salesOrder);
        }
        catch (Exception ex)
        {
            var errorMessage = $"Error in GetSalesOrder: {ex.Message}";
            return new SalesOrderDto()
            {
                SalesLink = salesOrder.SalesLink,
                OrderID = salesOrder.SalesId,
                ActionCode = "Rejected",
                Errors = new List<ModelError> { new ModelError("", errorMessage) },
            };
        }
    }

    private SalesOrderDto MapSalesOrderToDto(Sale salesOrder)
    {
        return new SalesOrderDto
        {
            SalesLink = salesOrder.SalesLink,
            OrderID = salesOrder.SalesId,
            CustomerPO = salesOrder.CustomerPo,
            OrderDate = salesOrder.CreationDate,
            Customer = MapCustomerToDto(salesOrder.Customer),
            OrderType = new CodeDescriptionDto
            {
                Code = salesOrder.SalesType.ToString(),
                Description = Sale.SalesOrderTypesDictionary.TryGetValue(salesOrder.SalesType, out var desc) ? desc : string.Empty,
            },
            SalesOrderLine = salesOrder.SalesLines
            .Select(salesLine => MapSalesOrderLineToDto(salesOrder, salesLine))
            .Where(x => x != null)
            .Cast<SalesOrderLineDto>()
            .ToList(),
            OrderTotal = new AmountCurrencyDto
            {
                Amount = salesOrder.SalesLines.Sum(x => x.PriceTotal),
                Currency = UnitConversion.getDefaultCurrency()
            }
        };
    }

    private SOCustomerDto MapCustomerToDto(Customer customer)
    {
        return new SOCustomerDto
        {
            CustID = customer.CustId,
            Name = customer.Name,
            CustomerLink = customer.CustomerLink,
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, customer.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER),
            Address = getAddress(customer) ?? new AddressDto(),

        };
    }

    private SalesOrderLineDto? MapSalesOrderLineToDto(Sale salesOrder, SalesLine salesLine)
    {
        if (salesLine == null)
            return null;

        var ShipToCustomer = dbContext.Customers.Include(x=>x.Addresses).Where(x => x.CustomerLink == salesLine.ShipToLink).FirstOrDefault();

        var dto = new SalesOrderLineDto
        {
            LineNum = salesLine.SalesLineNumber,
            SalesLineLink = salesLine.SalesLineLink,
            CustomerLineNum = salesLine.CustomerLineNumber,
            LineStatus = new CodeDescriptionDto
            {
                Code = salesLine.OrderStatus.ToString(),
                Description = ((Order.OrderStatus)salesLine.OrderStatus).ToString()
            },
            OrderManufacturingStatus = getManufacturingStatus(salesLine) ?? new CodeDescriptionDto(),
            LineItem = MapLineItemToDto(salesLine),
            OrderQuantity = new QuantityDto
            {
                UnitOfMeasure = CalculateUnitOfMeasure(getPricingUnit(salesLine)),
                Quantity = salesLine.Quantity,
            },
            LineAmount = new AmountCurrencyDto
            {
                Amount = salesLine.PriceTotal,
                Currency = UnitConversion.getDefaultCurrency()
            },
            DueDate = salesLine.DueDate,
            QuantityMin = salesLine.QuantityMin,
            QuantityMax = salesLine.QuantityMax,
            LineDelivery = GetLineDelivery(salesLine),
            OrderHolds = GetOrderHolds(salesLine) ?? new List<CodeDescriptionDto>(),
            ShipTo =ShipToCustomer != null ? MapCustomerToDto(ShipToCustomer) : new SOCustomerDto(),
        };
        return dto;
    }

    private LineItemDto MapLineItemToDto(SalesLine salesLine)
    {
        return new LineItemDto
        {
            ID = salesLine.ProductRevision.Product.SpecId,
            Spec = new SpecDto
            {
                ID = salesLine.ProductRevision.Product.SpecId,
                Description = salesLine.ProductRevision.Product.SpecId,
                Revision = new RevisionDto
                {
                    ID = salesLine.ProductRevision.RevisionNumber,
                    Description = salesLine.ProductRevision.RevisionId,
                }
            },
            UnitPrice = new UnitPriceDto
            {
                PriceVariable = salesLine.PriceVariable,
                PriceFixed = salesLine.PriceFixed,
                UnitOfMeasure = getPricingUnitName(salesLine.EstimatePrice.PricingUnit),
            },
        };
    }

    private short? getPricingUnit(SalesLine salesLine)
    {
        var ord = salesLine.Orders.FirstOrDefault(x => x.PbsorderType == Order.OrderTypes.Delivery || x.PbsorderType == Order.OrderTypes.ManufacturingAndDelivery || x.PbsorderType == Order.OrderTypes.Consignment);
        return ord?.PricingUnits ?? 1;
    }

    private string CalculateUnitOfMeasure(short? uom)
    {
        return uom switch
        {
            PricingUnits.PerOne => "Each",
            PricingUnits.PerAreaLarge => "MSF",
            PricingUnits.PerOneThousand => "M",
            _ => "M"
        };
    }

    private AddressDto? getAddress(Customer customer)
    {
        var addressLinks = customer.Addresses.Select(a => a.AddressLink);
        var contactLink = dbContext.ContactMaps.Include(x => x.Contact).FirstOrDefault(c => addressLinks.Contains(c.ObjectLink.GetValueOrDefault()))?.ContactLink;
        var objectLink = dbContext.ContactMaps.FirstOrDefault(c => addressLinks.Contains(c.ObjectLink.GetValueOrDefault()))?.ObjectLink ?? addressLinks.FirstOrDefault();
        var address = dbContext.Addresses.First(a => a.AddressLink == objectLink);
        Contact contact = null; 
        if (contactLink != null && contactLink != 0)
        {
            contact = dbContext.Contacts.FirstOrDefault(c => c.ContactLink == contactLink);
        }

        return customer.Addresses?.Select(a => new AddressDto
        {
            Name = a.Name ?? string.Empty,
            Country = ExternalCode.GetExternalISOCodeId(address == null ? a.Country : address.Country, ExternalCode.ExternalCodeDictionaryTypes.COUNTRY, dbContext),
            City = address == null ? a.City : address.City,
            State = ExternalCode.GetExternalISOCodeId(address == null ? a.State : address.State, ExternalCode.ExternalCodeDictionaryTypes.SUBDIVISION, dbContext),
            Address1 = address == null ? a.Address1 : address.Address1 ?? string.Empty,
            Address2 = address == null ? a.Address2 : address.Address2 ?? string.Empty,
            Zip = address == null ? a.Zip : address.Zip ?? string.Empty,
            Phone = contact == null ? a.Phone : contact.PhoneNumber,
            Email = contact == null ? a.Email : contact.Email,
            AddressLink = address == null ? a.AddressLink : address.AddressLink,
            AddressID = address == null ? a.AddressId : address.AddressId,
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, address == null ? a.AddressLink : address.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS),

        }).FirstOrDefault();
    }

    private readonly Func<int, string> getPricingUnitName = (int pricingUnit) =>
        EstimatePrice.PricingUnitsDictionary.TryGetValue(pricingUnit, out var name) ? name : string.Empty;

    private List<LineDeliveryDto> GetLineDelivery(SalesLine salesLine)
    {
        var lineDeliveryDtos = new List<LineDeliveryDto>();
        foreach (var lineDelivery in salesLine.Orders)
        {
            if (lineDelivery.PbsorderType == Order.OrderTypes.Delivery ||
                lineDelivery.PbsorderType == Order.OrderTypes.ManufacturingAndDelivery ||
                lineDelivery.PbsorderType == Order.OrderTypes.Consignment)
            {
                lineDeliveryDtos.Add(new LineDeliveryDto
                {
                    OrderID = lineDelivery.OrderId,
                    DeliveryStatus = new CodeDescriptionDto
                    {
                        Code = lineDelivery.DeliveryStatus != null ? lineDelivery.DeliveryStatus.ToString() : string.Empty,
                        Description = lineDelivery.DeliveryStatus != null ? ((Order.OrderStatus)lineDelivery.DeliveryStatus).ToString() : string.Empty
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

    private CodeDescriptionDto? getManufacturingStatus(SalesLine salesLine)
    {
        var ord = salesLine.Orders.FirstOrDefault(x => x.PbsorderType == Order.OrderTypes.Delivery || x.PbsorderType == Order.OrderTypes.ManufacturingAndDelivery || x.PbsorderType == Order.OrderTypes.Consignment);
        if (ord?.TrakStat != null)
        {
            return new CodeDescriptionDto
            {
                Code = ord.TrakStat.TrackingStatus.ToString(),
                Description = ord.TrakStat.StatusDescription ?? string.Empty
            };
        }
        return null;
    }

    private List<CodeDescriptionDto>? GetOrderHolds(SalesLine salesLine)
    {
        var ord = salesLine.Orders.FirstOrDefault(x => x.PbsorderType == Order.OrderTypes.Delivery || x.PbsorderType == Order.OrderTypes.ManufacturingAndDelivery || x.PbsorderType == Order.OrderTypes.Consignment);
        if (ord?.OrderHolds != null)
        {
            return ord.OrderHolds.Select(x => new CodeDescriptionDto
            {
                Code = x.OrderHoldReasonLink.ToString(),
                Description = x.OrderHoldReason?.HoldDescription ?? string.Empty
            }).ToList();
        }
        return null;
    }

    private List<SOInvoiceDto> getInvoice(Order lineDelivery)
    {
        var invoiceDtos = new List<SOInvoiceDto>();
        foreach (var invoice in lineDelivery.InvoiceItems ?? new List<InvoiceItem>())
        {
            invoiceDtos.Add(new SOInvoiceDto
            {
                InvoiceID = invoice.Invoice?.InvoiceId ?? string.Empty,
                BOLNumber = invoice.BillOfLadingLink,
                InvoiceDate = invoice.Invoice?.InvoiceDate,
                InviceStatus = getInvoiceStatusName(invoice.Invoice?.BilledFlag),
                InvoiceTotal = invoice.Invoice?.GetTotalInvAmtForOrder(lineDelivery) ?? 0
            });
        }
        return invoiceDtos;
    }

    private string getInvoiceStatusName(short? intValue)
    {
        if (intValue == null)
            return string.Empty;
        return Enum.GetValues(typeof(Invoice.BilledFlags))
            .Cast<Invoice.BilledFlags>()
            .FirstOrDefault(i => (int)i == intValue)
            .ToString() ?? string.Empty;
    }

    private List<BolDto> getBol(Order lineDelivery)
    {
        var bolDtos = new List<BolDto>();
        foreach (var bol in lineDelivery.BOLItems != null ? lineDelivery.BOLItems : Enumerable.Empty<Bolitem>())
        {
            bolDtos.Add(new BolDto
            {
                BOLItemLink = bol.BolitemLink,
                BOLNumber = bol.BillOfLadingLink,
                BOLDate = bol.BillOfLading.ShipDate,
                QuantityShipped = bol.ShippedQty ?? 0
            });
        }
        return bolDtos;
    }

    public object ReleaseHold(List<SalesOrderDto> salesOrders)
    {
        foreach (var salesOrder in salesOrders)
        {
            var salesOrderLink = salesOrder.OrderID;
            bool isErpOrderHold = false;
            int orderERPHoldReasonLink = OrderHoldReason.ConfigERPHoldReasonLink(dbContext);
            var holdreason = dbContext.OrderHoldReasons.FirstOrDefault(o => o.OrderHoldReasonLink == orderERPHoldReasonLink);
            if (holdreason != null)
            {
                salesOrder.SalesOrderLine.ForEach(salesOrderLine =>
                {
                    var orders = dbContext.Orders
                        .Where(x => x.SalesLineLink == salesOrderLine.SalesLineLink)
                        .ToList();
                    foreach (var order in orders)
                    {
                        var ordHoldToRemove = order.OrderHolds?.FirstOrDefault(x => x.OrderHoldReasonLink == orderERPHoldReasonLink);
                        if (order.OrderHolds != null && ordHoldToRemove != null)
                        {
                            isErpOrderHold = true;
                            order.OrderHolds.Remove(ordHoldToRemove);
                            dbContext.OrderHolds.Remove(ordHoldToRemove);
                        }
                    }
                });
                if (isErpOrderHold)
                {
                    dbContext.SaveChanges();
                }
            }
        }
        return salesOrders;
    }
}