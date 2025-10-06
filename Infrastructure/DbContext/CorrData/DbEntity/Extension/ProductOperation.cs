using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

public partial class ProductOperation 
{
    [NotMapped]
    public Pbsoperation Pbsoperation { get; set; }

    [NotMapped]
    public ICollection<ProductTooling> ProductToolings { get; set; } = new List<ProductTooling>();

    public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();

    [NotMapped]
    public int? ToolLink
    {
        get
        {
            loadTool();
            return _toolLink;
        }
        set
        {
            _toolLoaded = true;
            _toolLink = value;
        }
    }

    protected bool _toolLoaded = false;
    protected int? _toolLink;
    protected void loadTool()
    {
        if (!_toolLoaded)
        {
            // Ignore BMC Tool
            //var currentTool = this.ProductToolings.FirstOrDefault(x => x.Tool.ToolType != (int)Limit.ToolTypeUsed.BMC);
            var currentTool = this.ProductToolings != null
           ? this.ProductToolings.FirstOrDefault(x => x.Tool != null && x.Tool.ToolType > 0)
           : null;
            if (currentTool == null)
                _toolLink = null;
            else
                _toolLink = currentTool.ToolLink;
            _toolLoaded = true;
        }
    }
}
