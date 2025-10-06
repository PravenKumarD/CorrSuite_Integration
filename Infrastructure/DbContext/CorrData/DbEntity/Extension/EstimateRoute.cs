using System.ComponentModel.DataAnnotations.Schema;
using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model;

public partial class EstimateRoute
{

    public ICollection<EstimateRouteMachine> EstimateRouteMachines { get; set; } = new List<EstimateRouteMachine>();

    [NotMapped]
    private CorrDataDbContext _corrDataDbContext = null;

    [NotMapped]
    public ProductRevision? ProductRevision
    {
        get
        {
            if (_corrDataDbContext == null)
                return null;

            if (this.PartProductRevisionLink.HasValue)
            {
                return _corrDataDbContext.ProductRevisions
                    .FirstOrDefault(pr => pr.ProductRevisionLink == this.PartProductRevisionLink.Value);
            }
            else
            {
                return null;
            }
        }
    }

    [NotMapped]
    public Estimate? Estimate
    {
        get
        {
            if (_corrDataDbContext == null)
                return null;

            if (this.EstimateLink > 0)
            {
                var est = _corrDataDbContext.Estimates
                    .FirstOrDefault(e => e.EstimateLink == this.EstimateLink);
                return est;

            }

            return null;
        }
    }

    public double Cost
    {
        get
        {
            return this.CostFixed.GetValueOrDefault() +
                this.CostVariable.GetValueOrDefault();
        }
    }

    public double CostPerThousand(Estimate Estimate, ProductRevision ProductRevision)
    {

        if (Estimate == null)
            return 0;
        return Estimate.PricedQuantity.HasValue
            ? Cost * 1000 / this.GetActualQuantity(Estimate, ProductRevision)
            : 0;
    }

    public ProductRevision? ActiveProductRevision
    {
        get
        {
            if (this.ProductRevision != null)
                return this.ProductRevision;
            else
                return this.Estimate?.GetDeliverySpec(_corrDataDbContext)?.getProductRevision(_corrDataDbContext);
        }
    }

    public int GetActualQuantity(Estimate Estimate, ProductRevision ProductRevision)
    {
        return Estimate.GetPartActualQuantity(ProductRevision);
    }

    public double? CostPerArea(CorrDataDbContext corrDataDbContext)
    {
        _corrDataDbContext = corrDataDbContext;
        var totalArea = GetTotalNetArea();
        if (totalArea == 0)
            return null;
        return Cost / totalArea;
    }

    public int GetPricedQuantity()
    {
        if (this.Estimate != null && this.Estimate.PriceQtyDifferentThenEstimateQuantity())
            return this.Estimate.PricedQuantity.GetValueOrDefault();
        else
            return GetActualQuantity();
    }

    public int GetActualQuantity()
    {
        return this.Estimate != null
            ? this.Estimate.GetPartActualQuantity(this.ProductRevision!)
            : 0;
    }

    public double GetTotalNetArea()
    {
        double areaOfOnePiece = this.ActiveProductRevision?.GetNetAreaPerPiece(_corrDataDbContext) ?? 0;
        double result = areaOfOnePiece * this.GetPricedQuantity();
        return result;
    }
}
