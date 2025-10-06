using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;

public class SalesOrderImportDto
{
    public List<SalesOrderDto> SalesOrders { get; set; }
}

public class SalesOrderQueryDto : IPlantEntity
{
    [Key]
    public int SalesLink { get; set; }

}
public class SalesOrderDto : SyncEntityDto
{
    public int SalesLink { get; set; }
    public string OrderID { get; set; }
    public string CustomerPO { get; set; }
    public SOCustomerDto Customer { get; set; }
    public DateTime? OrderDate { get; set; }

    public CodeDescriptionDto OrderType { get; set; }
    public List<SalesOrderLineDto> SalesOrderLine { get; set; }
    public AmountCurrencyDto OrderTotal { get; set; }
    public List<OrderCommentDto> OrderComments { get; set; }
}


public class CodeDescriptionDto
{
    public string Code { get; set; }
    public string Description { get; set; }
}
public class SalesOrderLineDto
{
    public DateTime DueDate;

    public int LineNum { get; set; }
    public string CustomerLineNum { get; set; }
    public CodeDescriptionDto LineStatus { get; set; }
    public CodeDescriptionDto OrderManufacturingStatus { get;  set; }
    public LineItemDto LineItem { get; set; }
    public QuantityDto OrderQuantity { get; set; }
    public AmountCurrencyDto LineAmount { get; set; }

    public List<LineDeliveryDto> LineDelivery { get; set; }
    public int SalesLineLink { get; set; }
    public int? QuantityMin { get; set; }
    public int? QuantityMax { get; set; }

    public SOCustomerDto ShipTo { get; set; }
    public List<CodeDescriptionDto> OrderHolds { get;  set; }

}

public class LineItemDto
{
    public string ID { get; set; }
    public SpecDto Spec { get; set; }
    public UnitPriceDto UnitPrice { get; set; }
}

public class SpecDto
{
    public string ID { get; set; }
    public string Description { get; set; }
    public RevisionDto Revision { get; set; }
}

public class RevisionDto
{
    public int ID { get; set; }
    public string Description { get; set; }
}

public class UnitPriceDto
{
    public string UnitOfMeasure { get; set; }
    public double PriceVariable { get; set; }
    public double PriceFixed { get; set; }
}

public class QuantityDto
{
    public double Quantity { get; set; }
    public string UserDispQuantity { get; set; }
    public string UnitOfMeasure { get; set; }
}

public class AmountCurrencyDto
{
    public double Amount { get; set; }
    public string Currency { get; set; }
}

public class DiscountTaxDto
{
    public decimal Amount { get; set; }
    public decimal Percentage { get; set; }
}

public class LineDeliveryDto
{
    public decimal Quantity { get; set; }
    public DateTime? DueDate { get; set; }

    public CodeDescriptionDto DeliveryStatus { get; set; }
    public List<BolDto> BOL { get; set; }
    public List<SOInvoiceDto> Invoice { get; set; }
    public string PartID { get; set; }
    public string OrderID { get; set; }
}

public class BolDto
{
    public int BOLItemLink { get; set; }
    public int BOLNumber { get; set; }
    public DateTime? BOLDate { get; set; }
    public object TruckID { get; set; }
    public object QuantityShipped { get; set; }
}

public class SOInvoiceDto
{
    public string InvoiceID { get; set; }
    public int? BOLNumber { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public string InviceStatus { get; set; }
    public double InvoiceTotal { get; set; }
}

public class OrderCommentDto
{
    public string Comment { get; set; }
    public CodeDescriptionDto Type { get; set; }
}

public class PersonDto
{
    public string ID { get; set; }
    public string Name { get; set; }
}


public class SOCustomerDto : SyncEntityDto
{
    public int? CustomerLink { get; set; }
    public string CustID { get; set; }
    public string Name { get; set; }

    public AddressDto Address { get; set; }
}