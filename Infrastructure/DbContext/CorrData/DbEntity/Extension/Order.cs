

using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

public partial class Order
{

    //public CurrencyExchange? CurrencyExchange { get; set; }
    public Plant? Plant { get; set; }
    public Supplier? Supplier { get; set; }
    public ICollection<InvoiceItem>? InvoiceItems { get; set; } = new List<InvoiceItem>();

    public ICollection<Bolitem>? BOLItems { get; set; } = new List<Bolitem>();
    public ICollection<OrderHold>? OrderHolds { get; set; } = new List<OrderHold>();



    public TrakStat? TrakStat { get; set; }

    
    public enum OrderStatus : short
    {
        NotApproved = -1,
        NA = 0,
        Open = 1,
        Hold = 2,
        Complete = 3,
        Canceled = 4,
        Partial = 5
    }

    [NotMapped]
    public class OrderTypes
    {
        public const short Manufacturing = 1;
        public const short Delivery = 2;
        public const short ManufacturingAndDelivery = 3;
        public const short Consignment = 4;

    }
}