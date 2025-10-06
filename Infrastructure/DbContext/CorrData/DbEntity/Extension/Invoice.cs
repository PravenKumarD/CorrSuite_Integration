
namespace corr.integration.ctidb.model;

public partial class Invoice
{

    public Customer Customer { get; set; }
    public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    public enum BilledFlags : short
    {
        New = 0,
        UnPosted = 1,
        Posted = 2
    }

    public enum InvoiceTypes : short
    {
        BOL = 0,
        AddQty = 1,
        Credit = 2,
        Misc = 3,
        DropShip = 4,

    }

    public double GetTotalInvAmtForOrder(Order order)
    {
        var invoicedFreightAmount = this.InvoiceItems.Where(o => o.OrderLink == order.OrderLink).Select(x => x.Freight).Sum();
        var invoicedItemsTotal = this.InvoiceItems.Where(o => o.OrderLink == order.OrderLink).Select(i => i.PricePerUnit.GetValueOrDefault() * i.UnitCount.GetValueOrDefault()).Sum();
        return (double)(invoicedFreightAmount + invoicedItemsTotal);
    }

}