namespace corr.integration.ctidb.model;

public partial class EstimateRouteMachine
{

    public Machine Machine { get; set; }

    public ICollection<EstimateRouteMaterial> EstimateRouteMaterials { get; set; } = new List<EstimateRouteMaterial>();

    public ICollection<EstimateRouteMachineOperation> EstimateRouteMachineOperations { get; set; } = new List<EstimateRouteMachineOperation>();
    
    
    
        
}