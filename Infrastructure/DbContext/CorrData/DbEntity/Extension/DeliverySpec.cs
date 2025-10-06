using corr.ctidb.dbcontext;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.ctidb.model;

public partial class DeliverySpec
{
    public Customer Customer { get; set; }

    public ICollection<Estimate> Estimates { get; set; } = new List<Estimate>();
    
    public ProductRevision? getProductRevision(CorrDataDbContext corrDataDbContext)
    {
        if (corrDataDbContext == null)
            return null;

        if (this.ProductRevisionLink > 0)
        {
            return corrDataDbContext.ProductRevisions
                .Include(pr => pr.ProductDimensions)
                .FirstOrDefault(pr => pr.ProductRevisionLink == this.ProductRevisionLink);
        }
        else
        {
            return null;
        }
    }
}