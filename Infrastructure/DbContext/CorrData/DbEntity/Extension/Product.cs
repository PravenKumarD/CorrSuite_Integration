namespace corr.integration.ctidb.model;

public partial class Product
{
    public ICollection<ProductRevision> ProductRevisions { get; set; } = new List<ProductRevision>();
    
    public ProductStyle ProductStyle { get; set; }

    public Customer Customer { get; set; }

    public ProductRevision CurrentRevision
    {
        get
        {
            
            int maxRevisionNumber = int.MinValue;
            ProductRevision pr = null;
            foreach (var r in this.ProductRevisions)
                if (r.RevisionNumber > maxRevisionNumber)
                {
                    maxRevisionNumber = r.RevisionNumber;
                    pr = r;
                }
            return pr;
        }
    }
}
