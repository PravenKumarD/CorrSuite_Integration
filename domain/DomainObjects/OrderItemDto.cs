using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class OrderItemDto: IPlantEntity 
{
    public string? OrderID { get; set; }
    public ProductionOrderDto Order { get; set; }
    public List<ItemDto> Items { get; set; }  = new List<ItemDto>();
}

public class ProductionOrderDto: IPlantEntity
{    
    public string? OrderID { get; set; }
    public ProductionOrderHeaderDto Header { get; set; } = new ProductionOrderHeaderDto();
    public List<ProductionOrderLineDto> Lines { get; set; } = new List<ProductionOrderLineDto>();
    public List<ProductionOrderComponentDto> Components { get; set; } = new List<ProductionOrderComponentDto>();
    public List<ProductionOrderOperationDto> Operations { get; set; } = new List<ProductionOrderOperationDto>();
}

public class ProductionOrderHeaderDto
{
    public string? HdrDecription { get; set; }
    public string? HdrPrimaryID { get; set; }
    public string? HdrCustomerID { get; set; }
    public string? HdrCustPO { get; set; }
    public string? HdrStatus { get; set; }
    public string? HdrPlantID { get; set; }
    public string? HdrJobID { get; set; }

}

public class ProductionOrderLineDto
{
    public string? LineDescription { get; set; }
    public DateTime? LineDueDateTime { get; set; }
    public int? LineQty { get; set; }
    public string? LinePrimaryID { get; set; }
}

public class ProductionOrderComponentDto
{
    public string? CompDescription { get; set; }
    public decimal? CompDimWidth { get; set; }
    public decimal? CompDimLength { get; set; }
    public decimal? CompDimHeight { get; set; }
    public decimal? CompDimNetWeight { get; set; }
    public int? CompPackDeliveryNumber { get; set; }
    public int? CompPackNumberOut { get; set; }
    public int? CompPackNumberAcross { get; set; }
    public int? CompPackNumberDown { get; set; }
    public int? CompPackQtyPerLog { get; set; }
    public int? CompPackLayersPerSkid { get; set; }
    public int? CompPackLogsPerLayer { get; set; }
    public string? CompPackStackPatternID { get; set; }
    public int? CompPackPrimaryID { get; set; }
    public decimal? CompQuantity { get; set; }
    public int? CompManNumberOut { get; set; }
    public decimal? CompRouteRefQty { get; set; }
    public string? CompTooperation { get; set; }
    public string? CompPrimaryID { get; set; }
    public string? CompDisplayID { get; set; }
    public string? CompFromoperation { get; set; }
    public string? CompOrderLine { get; set; }
}

public class ProductionOrderOperationDto
{
    public string? OpBOMReference { get; set; }
    public decimal? OpDimWidth { get; set; }
    public decimal? OpDimLength { get; set; }
    public decimal? OpDimHeight { get; set; }
    public decimal? OpDimNetWeight { get; set; }
    public string? OpDistOrderLine { get; set; }
    public DateTime? OpDueDatetime { get; set; }
    public DateTime? OpEarliestDateTime { get; set; }
    public int? OpPressWorkNumberOut { get; set; }
    public decimal? OpQuantity { get; set; }
    public decimal? OpRouteRefQty { get; set; }
    public string? OpRouteTooperation { get; set; }
    public string? OpRunTimeDuration { get; set; }
    public string? OpSetupTimeDuration { get; set; }
    public string? OpPrimaryID { get; set; }
    public string? OpSystemConfigID { get; set; }
    public string? OpWorkCenterID { get; set; }
    public string? OpCostCenterID { get; set; }
    public string? OpJobID { get; set; }
    public string? OpFormID { get; set; }
    public string? OpFacilityID { get; set; }
    public string? OpCostCenterConfig { get; set; }
}

public class OrderWrapperDto : IPlantEntity
{
    public string? OrderID { get; set; }
    public string? HdrDecription { get; set; }
    public string? HdrPrimaryID { get; set; }
    public string? HdrCustomerID { get; set; }
    public string? HdrCustPO { get; set; }
    public string? HdrStatus { get; set; }
    public string? HdrPlantID { get; set; }
    public string? HdrJobID { get; set; }
    public string? LineDescription { get; set; }
    public DateTime? LineDueDateTime { get; set; }
    public int? LineQty { get; set; }
    public string? LinePrimaryID { get; set; }
    public string? CompDescription { get; set; }
    public decimal? CompDimWidth { get; set; }
    public decimal? CompDimLength { get; set; }
    public decimal? CompDimHeight { get; set; }
    public decimal? CompDimNetWeight { get; set; }
    public int? CompPackDeliveryNumber { get; set; }
    public int? CompPackNumberOut { get; set; }
    public int? CompPackNumberAcross { get; set; }
    public int? CompPackNumberDown { get; set; }
    public int? CompPackQtyPerLog { get; set; }
    public int? CompPackLayersPerSkid { get; set; }
    public int? CompPackLogsPerLayer { get; set; }
    public string? CompPackStackPatternID { get; set; }
    public int? CompPackPrimaryID { get; set; }
    public decimal? CompQuantity { get; set; }
    public int? CompManNumberOut { get; set; }
    public decimal? CompRouteRefQty { get; set; }
    public string? CompTooperation { get; set; }
    public string? CompPrimaryID { get; set; }
    public string? CompDisplayID { get; set; }
    public string? CompFromoperation { get; set; }
    public string? CompOrderLine { get; set; }
    public string? OpBOMReference { get; set; }
    public decimal? OpDimWidth { get; set; }
    public decimal? OpDimLength { get; set; }
    public decimal? OpDimHeight { get; set; }
    public decimal? OpDimNetWeight { get; set; }
    public string? OpDistOrderLine { get; set; }
    public DateTime? OpDueDatetime { get; set; }
    public DateTime? OpEarliestDateTime { get; set; }
    public int? OpPressWorkNumberOut { get; set; }
    public decimal? OpQuantity { get; set; }
    public decimal? OpRouteRefQty { get; set; }
    public string? OpRouteTooperation { get; set; }
    public string? OpRunTimeDuration { get; set; }
    public string? OpSetupTimeDuration { get; set; }
    public string? OpPrimaryID { get; set; }
    public string? OpSystemConfigID { get; set; }
    public string? OpWorkCenterID { get; set; }
    public string? OpCostCenterID { get; set; }
    public string? OpJobID { get; set; }
    public string? OpFormID { get; set; }
    public string? OpFacilityID { get; set; }
    public string? OpCostCenterConfig { get; set; }
    public int? SeqNumber { get; set; }
    public int? MinSeqNumber { get; set; }
    public int? MaxSeqNumber { get; set; }        
    public int? TransactionLink { get; set; } // This is used to track the last read index for export transactions
}

