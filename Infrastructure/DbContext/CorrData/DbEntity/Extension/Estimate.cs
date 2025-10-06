using System.ComponentModel.DataAnnotations.Schema;
using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model;

public partial class Estimate
{

    public ICollection<EstimatePrice> EstimatePrices { get; set; } = new List<EstimatePrice>();

    public ICollection<EstimateRoute> EstimateRoutes { get; set; } = new List<EstimateRoute>();




    [NotMapped]
    public int? PricedQuantity
    {
        get { return QuantityToPrice ?? this.Quantity; }
        set { QuantityToPrice = value; }
    }

    public DeliverySpec? GetDeliverySpec(CorrDataDbContext corrDataDbContext)
    {
        if (corrDataDbContext == null)
            return null;

        if (this.DeliverySpecLink > 0)
        {
            return corrDataDbContext.DeliverySpecs
                .FirstOrDefault(ds => ds.DeliverySpecLink == this.DeliverySpecLink);
        }
        else
        {
            return null;
        }
    }

    public bool PriceQtyDifferentThenEstimateQuantity()
    {
        return this.Quantity != this.PricedQuantity;
    }

    public int GetPartActualQuantity(ProductRevision partProductRevision = null)
    {
        int nActualQty = this.PricedQuantity.GetValueOrDefault();

        // If it is a part.

        return (int)((double)nActualQty * GetTotalPartMultiplier(partProductRevision, partProductRevision));
    }

    public double GetTotalPartMultiplier(ProductRevision partProductRevision, ProductRevision ProductRevision)
    {
        double result = 1;
        GetPartMultiplierRecursively(partProductRevision, ProductRevision, 0, ref result);
        return result;
    }

    private double GetPartMultiplierRecursively(ProductRevision ProductRevision, ProductRevision partProductRevision, int level, ref double result)
    {
        ProductRevision parentProductRevision = null;

        if (partProductRevision != null)
        {
            parentProductRevision = partProductRevision.GetParentProductRevision(ProductRevision);

            if (parentProductRevision != null)
            {
                ///TODO
                // foreach (var part in parentProductRevision.ProductParts)
                // {
                //     if (partProductRevision.ProductRevisionLink == part.ChildProductRevisionLink)
                //     {
                //         result = result * part.NumberIn / part.NumberOut;
                //         break;
                //     }
                // }
            }
            else
                return result;
        }
        else
            return result;

        if (level == 1)
            return result;

        return 0;
        return GetPartMultiplierRecursively(ProductRevision, parentProductRevision, 0, ref result);
    }

    public CostModel CostModel { get; set; }

    public EstimatePrice EstimatePrice
    {
        get
        {
            return EstimatePrices.FirstOrDefault();
        }
    }

    public enum EstimateStatus
    {
        Phantom = -2,
        EdiStub = -1,
        Created = 0,
        RoutesGenerated = 1,
        PriceCalculated = 2,
        PriceApproved = 3
    }
}