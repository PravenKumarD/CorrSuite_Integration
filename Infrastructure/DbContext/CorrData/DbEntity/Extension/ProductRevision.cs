using System.ComponentModel.DataAnnotations.Schema;
using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model;

public partial class ProductRevision
{
    public ICollection<ProductOperation> ProductOperations { get; set; } = new List<ProductOperation>();

    public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();

    public ICollection<ProductDimension> ProductDimensions { get; set; } = new List<ProductDimension>();

    public ICollection<DeliverySpec> DeliverySpecs { get; set; } = new List<DeliverySpec>();

    [NotMapped]
    public ICollection<ProductComposite> ProductParts { get; set; } = new List<ProductComposite>();

    public Product Product { get; set; }


    // private List<ProductComposite> allProductParts;
    // public List<ProductComposite> AllProductParts
    // {
    //     get
    //     {
    //         if (allProductParts.IsNullOrEmpty())
    //         {
    //             allProductParts = new List<ProductComposite>();
    //             GetProductCompositeRecursively(this, ref allProductParts);
    //         }
    //         return allProductParts;
    //     }
    // }

    public Material Material { get; set; }


    private ProductRevision parentProductRevision;
    public ProductRevision GetParentProductRevision(ProductRevision root)
    {
        if (parentProductRevision == null)
        {
            // foreach (var child in root.AllProductParts)
            //     if (child.ChildProductRevisionLink == this.ProductRevisionLink)
            //     {
            //         parentProductRevision = child.ParentProductRevision;
            //         break;
            //     }
        }
        return parentProductRevision;
    }

    public void SetCustomDimensions(IEnumerable<ProductDimension> dimensions)
    {
        this.customDimensions = dimensions.ToArray();
    }


    public IQueryable<ProductDimension> GetProductDimensions()
    {
        if (customDimensions != null)
            return customDimensions.AsQueryable();

        return this.ProductDimensions != null
            ? this.ProductDimensions.AsQueryable()
            : Enumerable.Empty<ProductDimension>().AsQueryable();
    }
    private ProductDimension[] customDimensions { get; set; }

    [NotMapped]
    public int? NumberOut
    {
        get
        {
            //get number out from all operations of the primary routing
            return 0;
        }
    }

    public double? NetWidth
    {
        get
        {
            double dResult = 0.0;
            foreach (var dimension in this.GetProductDimensions())
            {
                switch ((ProductDimension.DimensionParameter)dimension.DimensionId)
                {
                    case ProductDimension.DimensionParameter.IW: dResult = dimension.Value; break;
                    case ProductDimension.DimensionParameter.SW:
                        if (dResult == 0)
                            dResult = dimension.Value;
                        break;
                }
            }

            return dResult;
        }
    }

    public double? NetLength
    {
        get
        {
            double dResult = 0.0;
            foreach (var dimension in this.GetProductDimensions())
            {
                switch ((ProductDimension.DimensionParameter)dimension.DimensionId)
                {
                    case ProductDimension.DimensionParameter.IL: dResult = dimension.Value; break;
                    case ProductDimension.DimensionParameter.SL:
                        if (dResult == 0)
                            dResult = dimension.Value;
                        break;
                }
            }

            return dResult;
        }
    }

    public double GetNetAreaPerPieceIgnoreParts()
    {
        var sheetAreaDimension = GetSpecifiedAreaOfOneSheet();
        if (sheetAreaDimension != null)
            return sheetAreaDimension.Value;

        return (NetWidth ?? 0) * (NetLength ?? 0);

    }

    public ProductDimension? GetSpecifiedAreaOfOneSheet()
    {
        return this.GetProductDimensions().Where(d => d.DimensionId == (int)ProductDimension.DimensionParameter.SA)
                .FirstOrDefault();
    }

    public double GetNetAreaPerPiece(CorrDataDbContext corrDataDbContext)
    {
        double dAreaPerPiece = GetNetAreaPerPieceIgnoreParts();        

        this.ProductParts = corrDataDbContext.ProductComposites
            .Where(pc => pc.ParentProductRevisionLink == this.ProductRevisionLink)
            .Select(pc => new ProductComposite
            {
                ChildProductRevision = corrDataDbContext.ProductRevisions
                    .FirstOrDefault(pr => pr.ProductRevisionLink == pc.ChildProductRevisionLink),                    
                NumberIn = pc.NumberIn,
                NumberOut = pc.NumberOut                
            }).ToList();


        if (this.ProductParts.Any())
        {
            dAreaPerPiece = this.ProductParts.Sum(p =>
                    ((p.ChildProductRevision?.GetNetAreaPerPiece(corrDataDbContext)) ?? 0) *
                    p.NumberInNumberOutRatio());                    
        }

        return dAreaPerPiece;
    }
}