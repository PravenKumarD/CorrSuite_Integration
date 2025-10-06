using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model;

public partial class Tool
{
    public ToolType ToolType1 { get; set; }

    public enum ToolStatuses
    {
        New = 0,
        Ordered = 1,
        Received = 2,
        Approved = 3,
        Closed = 4,
        Repairing = 5,
        Uninvoiced = 6
    }
}
