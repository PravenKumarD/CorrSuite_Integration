namespace corr.integration.ctidb.model;

public partial class SalesLine
{
    public ICollection<Order> Orders { get; set; } = new List<Order>();


    /// <summary>
    /// public Customer Customer { get; set; }
    /// </summary>
    public ProductRevision ProductRevision { get; set; }

    public EstimatePrice EstimatePrice { get; set; }

    public short OrderStatus
    {
        get
        {
            var statuses = this.Orders.Select(o => new { o.ManufacturingStatus, o.DeliveryStatus });
            if (!statuses.Any())//No result then get status as open and is special case to handle in multiplant
                return (short)Order.OrderStatus.Open;

            if (statuses.Any(s => s.ManufacturingStatus == (short)Order.OrderStatus.Hold ||
                s.DeliveryStatus == (short)Order.OrderStatus.Hold))
                return (short)Order.OrderStatus.Hold;
            if (statuses.Any(s =>
                (s.DeliveryStatus == (short)Order.OrderStatus.Partial)
                ))
                return (short)Order.OrderStatus.Partial;
            if (statuses.Any(s =>
                (s.ManufacturingStatus == (short)Order.OrderStatus.Open) ||
                (s.DeliveryStatus == (short)Order.OrderStatus.Open)
                ))
                return (short)Order.OrderStatus.Open;
            if (statuses.Any(s =>
                (s.ManufacturingStatus == (short)Order.OrderStatus.Canceled || s.DeliveryStatus == (short)Order.OrderStatus.Canceled)
                ))
            {
                if (statuses.All(s =>
                 (s.ManufacturingStatus == (short)Order.OrderStatus.Canceled || s.ManufacturingStatus == (short)Order.OrderStatus.NA) &&
                 (s.DeliveryStatus == (short)Order.OrderStatus.Canceled || s.DeliveryStatus == (short)Order.OrderStatus.NA)
                  ))
                    return (short)Order.OrderStatus.Canceled;
            }
            return (short)Order.OrderStatus.Complete;
        }
    }

    public double PriceTotal
    {
        get
        {
            // HACK: consider UOM?  
            return this.PriceVariable * this.Quantity / GetPriceMultiplier() + this.PriceFixed;
        }


    }
    private double? savedPriceMultiplier = null;
    public double GetPriceMultiplier()
    {
        if (savedPriceMultiplier == null)
        {
            var order = this.Orders.FirstOrDefault();
            if (order != null && order.PricingUnits == (short)EstimatePrice.PricingUnits.PerOne)
                savedPriceMultiplier = 1;
            else
                savedPriceMultiplier = (this.EstimatePrice != null && this.EstimatePrice.PricingUnit == (short)EstimatePrice.PricingUnits.PerOne) ? 1 : 1000;
        }
        return savedPriceMultiplier.Value;
    }

    
}