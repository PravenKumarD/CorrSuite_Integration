using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

public partial class ProductComposite
{
    [NotMapped]
    public ProductRevision? ChildProductRevision { get; set; }

    public double NumberInNumberOutRatio()
        {
            var numIn = (this.NumberIn == 0) ? 1 : this.NumberIn;
            var numOut = (this.NumberOut == 0) ? 1 : this.NumberOut;
            return (double)numIn / (double)numOut;
        }
}
