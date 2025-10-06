using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;

public class InvoiceQueryDto : IPlantEntity
{
    [Key]
    public int InvoiceLink { get; set; }

    public int HostTransferFlag { get; set; }

    public int MarkAsVoid { get; set; }

}

public class InvoiceImportDto 
{
    public List<InvoiceDto> Invoices { get; set; } 
}

public class InvoiceDto : SyncEntityDto
{
    public int InvoiceLink { get; set; }
    public string InvoiceID { get; set; }
    public string InvoiceType { get; set; }
    public string OrigInvoiceId { get; set; }
    public string SalesRepId { get; set; }
    public string ShippingMethodId { get; set; }
    public string PaymentTermID { get; set; }
    public string BOLId { get; set; }
    public string BatchId { get; set; }
    public InvoiceCustomerDto Customer { get; set; }
    public AddressDto Address { get; set; }
    public string Currency { get; set; }
    public string CreationDateTime { get; set; }
    public DateTime InvoiceDateTime { get; set; }
    public string EntryCreatorUser { get; set; }
    public string LastModificationUser { get; set; }
    public DateTime LastModDateTime { get; set; }
    public double ExchangeRate { get; set; }
    public string SourceCurrencyCode { get; set; }
    public string TargetCurrencyCode { get; set; }
    public DateTime? SetDateTime { get; set; }
    public string PartyPersonName { get; set; }
    public string PartyContactType { get; set; }

    //public List<InvoiceLineDto> InvoiceLine { get; set; }
    public double Amount { get; set; }
    public double TotalAmount { get; set; }
    public string TaxId { get; set; }
    public string DefaultSchemeAgencyID { get; set; }
    public List<InvoiceLineDto> InvoiceLine { get; set; }
}

public class InvoiceLineDto : SyncEntityDto
{
    public int InvoiceLineLink { get; set; }
    public string PlantId { get; set; }
    public string Note { get; set; }
    public string Description { get; set; }
    public string UOM { get; set; }
    public string GLAccount { get; set; }
    public string SalesOrderNumber { get; set; }
    public string PurchaseOrderNumber { get; set; }
    public string Reason { get; set; }
    public string ReasonCode { get; set; }
    public string ProductRevisionID { get; set; }
    public string SpecNumber { get; set; }
    public InvoiceChargeDto InvoiceCharge { get; set; }
    public double Quantity { get; set; }
    public string Currency { get; set; }
    public int OrderQuantity { get; set; }
    public double RemainingQuantity { get; set; }
    public double LineAmount { get; set; }
    public double TotalAmount { get; set; }
    public string TaxCode { get; set; }
    public double TaxAmount { get; set; }
    public decimal TaxRate { get; set; }
}

public class InvoiceChargeDto
{
    public double PricePerUnit { get; set; }
    public double CostPerUnit { get; set; }
    public double? FreightCost { get; set; }
    public string UnitName { get; set; }
}

public class InvoiceCustomerDto : SyncEntityDto
{
    public int? CustomerLink { get; set; }
    public string CustID { get; set; }
    public string Name { get; set; }

}