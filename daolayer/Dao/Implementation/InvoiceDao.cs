using System.Data;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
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
using Newtonsoft.Json;

namespace corr.integration.daolayer;

public class InvoiceDao : IInvoiceDao
{
    IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private IConfiguration _configuration;
    private string InvoiceResponse;
    private CorrDataDbContext dbContext;

    public InvoiceDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration, CorrDataDbContext dbContext)
    {
        _connection = connection.GetSqlConnection();
        _httpClient = httpClient;
        _configuration = configuration;
        this.dbContext = dbContext;
    }

    public async Task<List<ExportData<InvoiceDto>>> GetAllInvoices(string query)
    {
        UnitConversion.setDefaultCurrency(dbContext, -1);
        var result = await _connection.QueryAsync<InvoiceQueryDto>(query);
        return result.Select((x, i) =>
        {
            return new ExportData<InvoiceDto>
            {
                Data = GetInvoiceSync(x),
            };
        }).ToList();
    }

    public async Task<List<ExportData<InvoiceDto>>> GetAllInvoicesData(string query)
    {
        UnitConversion.setDefaultCurrency(dbContext, -1);
        var result = (await _connection.QueryAsync<InvoiceQueryDto>(query)).ToList();

        return result.Select((x, i) =>
        {
            return new ExportData<InvoiceDto>
            {
                Data = GetInvoiceSync(x),
            };
        }).ToList();

    }

    // public async Task<List<ExportData<InvoiceDto>>> GetAllInvoicesData(string query)
    // {
    //     var result = (await _connection.QueryAsync<InvoiceDto>(query)).ToList();

    //     if (result != null && result.Count > 0)
    //     {
    //         dynamic InvoiceResponse = GetInvoiceSync(result).GetAwaiter().GetResult();
    //         return result.Select(x =>
    //         {
    //             return new ExportData<InvoiceDto>
    //             {
    //                 Data = x,
    //                 Extra = GetData(InvoiceResponse, x)
    //                 //Extra = new Dictionary<string, string>() {                    { "InvoicePayload", GetInvoiceSync(x) }}
    //             };
    //         }).ToList();
    //     }
    //     return null;
    // }

    private Dictionary<string, string> GetData(dynamic invoiceResponse, InvoiceDto x)
    {
        Dictionary<string, string> extra = new Dictionary<string, string>();
        if (invoiceResponse != null && invoiceResponse.Count > 0)
        {
            foreach (var item in invoiceResponse)
            {
                if (item.InvoiceLink == x.InvoiceLink)
                {
                    extra.Add("InvoicePayload", JsonConvert.SerializeObject(item, Formatting.Indented));
                    break;
                }
            }
        }
        return extra;

    }

    private InvoiceDto GetInvoiceSync(InvoiceQueryDto x)
    {
        return GetInvoice(x.InvoiceLink);
    }



    private InvoiceDto GetInvoice(int invoiceLink)
    {
        var dbinvoice = dbContext.Invoices.AsNoTracking().
            Include(inv => inv.InvoiceItems)
                .ThenInclude(item => item.Order)                    
            .Include(inv => inv.InvoiceItems)
                .ThenInclude(item => item.Order)
                    .ThenInclude(order => order.Plant)
            .Include(inv => inv.Customer)
                .ThenInclude(customer => customer.Currency)
            .FirstOrDefault(inv => inv.InvoiceLink == invoiceLink);
        if (dbinvoice == null)
        {
            return null;
        }

        //RevisionHistoryInfo historyInfo = dbinvoice.GetRevisionHistoryInfo(dbContext);

        var order = dbinvoice.InvoiceItems.First().Order;
        int currLink = 0;
        if (order.CurrencyExchangeLink != null)
        {
            var currencyExchange = dbContext.CurrencyExchanges
                .FirstOrDefault(x => x.CurrencyExchangeLink == order.CurrencyExchangeLink);
            if (currencyExchange != null)
            {
                currLink = currencyExchange.FromCurrencyLink.HasValue ?
                     (int)currencyExchange.FromCurrencyLink : 0;
            }
        }

        var sourceCurrency = dbContext.Currencies.FirstOrDefault(x => x.CurrencyLink == order.Plant.FunctionalCurrencyLink);
        var targetCurrency = dbContext.Currencies.FirstOrDefault(x => x.CurrencyLink == currLink);

        var discount = dbContext.CustomerDiscounts.Include(d => d.Discount).Where(disc => disc.CustomerLink == dbinvoice.CustomerLink).FirstOrDefault();
        var address1 = dbContext.Addresses.FirstOrDefault(x => x.AddressLink == order.BillAddressLink);

        var retInvoice = new InvoiceDto();

        retInvoice.InvoiceLink = dbinvoice.InvoiceLink;
        retInvoice.InvoiceID = dbinvoice.InvoiceId;
        //retInvoice.InvoiceType = dbinvoice.InvoiceType;
        retInvoice.InvoiceType = Enum.GetName(typeof(Invoice.InvoiceTypes), dbinvoice.InvoiceType) ?? "BOL";

        retInvoice.ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(
            dbContext, dbinvoice.InvoiceLink, ExternalCode.ExternalCodeTypes.INVOICEITEM);

        retInvoice.OrigInvoiceId = getOriginalInvoiceId(dbinvoice);
        retInvoice.SalesRepId = GetSalesPersonCode(dbinvoice, order);
        retInvoice.ShippingMethodId = GetShippingMethodId(dbinvoice);
        retInvoice.PaymentTermID = discount?.Discount?.DiscountId;
        retInvoice.BOLId = dbinvoice.BillOfLadingLink.ToString();
        //retInvoice.BatchId = dbinvoice.ExternalCode;

        var customer = new InvoiceCustomerDto();
        customer.CustID = dbinvoice.Customer.CustId;
        customer.Name = dbinvoice.Customer.Name;
        customer.CustomerLink = dbinvoice.Customer.CustomerLink;
        customer.ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(
            dbContext, dbinvoice.Customer.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER);

        retInvoice.Customer = customer;

        retInvoice.Address = getAdddress(dbinvoice, order, address1);
        retInvoice.Currency = dbinvoice.Customer?.Currency?.CurrType;

        retInvoice.InvoiceDateTime = dbinvoice.InvoiceDate.GetValueOrDefault();
        //retInvoice.EntryCreatorUser = historyInfo.CreatredUser;
        //retInvoice.CreationDateTime = historyInfo.CreatedDateTime.ToString();
        //retInvoice.LastModificationUser = historyInfo.ModifiedUser;
        //retInvoice.LastModDateTime = historyInfo.ModifiedDateTime;
        //retInvoice.ExchangeRate = dbinvoice.ExchangeRate;

        retInvoice.SourceCurrencyCode = sourceCurrency?.CurrType;
        retInvoice.TargetCurrencyCode = targetCurrency?.CurrType;
        //retInvoice.SetDateTime = targetCurrency?.CurrencyExchanges.FirstOrDefault(x => x.FromCurrencyLink == targetCurrency.CurrencyLink)?.EffectiveDate;

        retInvoice.PartyPersonName = address1?.Name;
        retInvoice.PartyContactType = "ShipTo";

        retInvoice.InvoiceLine = getInvoiceLines(dbinvoice, order,address1);
        retInvoice.TaxId = dbinvoice.Customer.Siccode;

        retInvoice.Amount = retInvoice.InvoiceLine.Sum(x => x.LineAmount);
        retInvoice.TotalAmount = retInvoice.InvoiceLine.Sum(x => x.TotalAmount);

        return retInvoice;
    }

    private List<InvoiceLineDto> getInvoiceLines(Invoice dbInvoice, Order order, Address address1)
    {
        List<InvoiceLineDto> invoiceLines = new List<InvoiceLineDto>();
        foreach (var item in dbInvoice.InvoiceItems)
        {
            string itemDesc = dbInvoice.InvoiceType == (int)Invoice.InvoiceTypes.Misc ? item.MiscInvoiceDescription : item.Description;
             corr.integration.ctidb.model.TaxType taxType = dbContext.TaxTypes
                 .FirstOrDefault(t => t.TaxTypeLink == item.DataInt2301);

            var taxRate = item != null ? (taxType != null ? taxType.TaxRate : 0) : 0;

            var lineAmount = item.PricePerUnit.GetValueOrDefault() * item.UnitCount.GetValueOrDefault();

            var line = new InvoiceLineDto();

            line.InvoiceLineLink = item.InvoiceItemLink;

            line.PlantId = item.Order?.Plant?.PlantID;

            line.Note = string.IsNullOrEmpty(item.Note)
                ? item.Order?.InvoiceInstructions
                : item.Note;

            line.Description = itemDesc;

            //line.UOM = CalculateUnitOfMeasure(item.Order.PricingUnits.GetValueOrDefault());
            //line.GLAccount = item.ExternalCode;

            line.SalesOrderNumber = item.Order?.OrderId;

            line.PurchaseOrderNumber = item.Order?.CustPo;

            line.Reason = ChangeReason(item);
            line.ReasonCode = ChangeReason(item); // placeholder - code not available
            
            //line.ProductRevisionID = item.Order?.Spec?.InternalItemID;
            //line.SpecNumber = item.Order?.Spec?.ProductRevision?.Product.ProductLink.ToString();

            line.InvoiceCharge = CreateInvoiceCharge(item);

            line.Quantity = item.UnitCount.GetValueOrDefault();

            line.Currency = dbInvoice.Customer?.Currency?.CurrType;

            line.OrderQuantity = item.Order.TotalItemsRequired;

            line.RemainingQuantity = item.Order.TotalItemsRequired - item.UnitCount.GetValueOrDefault();

            line.LineAmount = lineAmount;

            line.TotalAmount = lineAmount + CalculateTax(lineAmount, (double)taxRate) + (double)item.Freight.GetValueOrDefault();
            line.TaxCode = item != null ? taxType?.TaxTypeId : getCustomerTax(address1?.Customer);
            line.TaxAmount = CalculateTax(lineAmount, (double)taxRate);
            line.TaxRate = taxRate;

            invoiceLines.Add(line);
        }
        return invoiceLines;

    }

    private string? getCustomerTax(Customer? customer)
    {
        corr.integration.ctidb.model.TaxType taxType = dbContext.TaxTypes
                 .FirstOrDefault(t => t.TaxTypeLink == customer.TaxTypeLink);

        if (taxType != null)
            return taxType.TaxTypeId;
        return "";        
    }

    protected double CalculateTax(double extAmount, double taxRate)
    {
        return extAmount * taxRate / 100;
    }

    private InvoiceChargeDto CreateInvoiceCharge(InvoiceItem invoiceItem)
    {
        InvoiceChargeDto charge = new InvoiceChargeDto();
        charge.PricePerUnit = invoiceItem.PricePerUnit.GetValueOrDefault();
        charge.CostPerUnit = invoiceItem.CostPerUnit.GetValueOrDefault();
        charge.FreightCost = invoiceItem.Freight;
        charge.UnitName = invoiceItem.UnitName;

        return charge;
    }

    private string ChangeReason(InvoiceItem invoiceItem)
    {
        string reason = string.Empty;
        //If the state is in Modify existing invoice then use ExternalCodeForPriceChange reason Or else specific to the InvoiceType reason
        // if (invoiceItem.Invoice.InvoiceType == (int)Invoice.InvoiceTypes.Misc ||
        //     invoiceItem.Invoice.InvoiceType == (int)Invoice.InvoiceTypes.Credit)
        // {
        //     reason = invoiceItem.ExternalCodeForPriceChange ?? invoiceItem.ExternalCodeForReasonsForCredit;
        // }
        // else if (invoiceItem.Invoice.InvoiceType == (int)Invoice.InvoiceTypes.AddQty)
        // {
        //     reason = invoiceItem.ExternalCodeForPriceChange ?? invoiceItem.ExternalCodeForReasonsForAddQty;
        // }
        // else if (invoiceItem.IsVoid())
        // {
        //     reason = invoiceItem.ExternalCodeForPriceChange ?? invoiceItem.ExternalCodeForReasonsForVoid;
        // }
        // else
        //     reason = invoiceItem.ExternalCodeForPriceChange;
        return reason;
    }

    private AddressDto getAdddress(Invoice i, Order order, Address address1)
    {
        if (order == null)
            return null;
        if (address1 == null)
            return null;
        return new AddressDto
        {
            Name = address1.Name,
            AddressLink = address1.AddressLink,
            Address1 = address1.Address1,
            Address2 = address1.Address2,
            City = address1.City,
            State = address1.State,
            Zip = address1.Zip,
            Country = address1.Country,
            Phone = address1.Phone,
            Fax = address1.Fax,
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, address1.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS)

        };

    }

    private string GetShippingMethodId(Invoice fromInvoice)
    {
        string shippingMethod = string.Empty;
        if ((fromInvoice.InvoiceType == (int)Invoice.InvoiceTypes.Misc) || (fromInvoice.InvoiceType == (int)Invoice.InvoiceTypes.DropShip))
        {
            ShippingMethod sMethod = dbContext.ShippingMethods.Where(s => s.ShippingMethodLink == fromInvoice.ShippingMethodLink).FirstOrDefault();
            if (sMethod != null)
                shippingMethod = sMethod.ShippingMethodId;
        }
        else
        {
            BillOfLading billOfLading = dbContext.BillOfLadings
                .FirstOrDefault(b => b.BillOfLadingLink == fromInvoice.BillOfLadingLink);

            Trailer trailer = dbContext.Trailers.Where(t => t.TrailerLink == billOfLading.BolgroupLink).FirstOrDefault();
            if (trailer != null)
            {
                ShippingMethod sMethod = dbContext.ShippingMethods.Where(s => s.ShippingMethodLink == trailer.ShippingMethodLink).FirstOrDefault();
                if (sMethod != null)
                    shippingMethod = sMethod.ShippingMethodId;
            }
            else
            {
                string errMsg = String.Format(@"Trailer or Shippingmethod is null for {0}", fromInvoice.InvoiceId);

            }
        }
        return shippingMethod;
    }

    private string getOriginalInvoiceId(Invoice fromInvoice)
    {
        string origInvoiceID = fromInvoice.InvoiceId;
        if (fromInvoice.InvoiceType == (int)Invoice.InvoiceTypes.Credit)
        {
            if (fromInvoice.OriginalInvoiceLink != null) //if the original link not store then pass the actual invoiceID
            {
                int origInvcLink = int.Parse(fromInvoice.OriginalInvoiceLink.ToString());
                Invoice origInvc = dbContext.Invoices.Where(org => org.InvoiceLink == origInvcLink).FirstOrDefault();
                if (origInvc != null)
                    origInvoiceID = origInvc.InvoiceId;
            }
        }
        return origInvoiceID;
    }

    private string GetSalesPersonCode(Invoice fromInvoice, Order order)
    {

        var customer = dbContext.Customers
            .FirstOrDefault(c => c.CustomerLink == fromInvoice.CustomerLink);
        string salesPerson = String.Empty;
        if (String.IsNullOrEmpty(order.SalesPersonCode))
        {
            if (customer != null && String.IsNullOrEmpty(customer.DefSalesPersonCode))
            {
                if (customer.PrimaryRepLink.HasValue)
                    salesPerson = reps.Where(r => r.RepresentativeLink == customer.PrimaryRepLink.Value)
                                  .Select(r => r.RepId).First();
                else if (customer.CustomerServiceRepLink.HasValue)
                    salesPerson = reps.Where(r => r.RepresentativeLink == customer.CustomerServiceRepLink.Value)
                                  .Select(r => r.RepId).First();
            }
            else
                salesPerson = customer.DefSalesPersonCode;
        }
        else
            salesPerson = order.SalesPersonCode;
        return salesPerson;
    }

    List<Representative> _reps = null;
    List<Representative> reps
    {
        get
        {
            if (_reps == null)
            {
                _reps = dbContext.Representatives.ToList();
            }
            return _reps;
        }
    }
}