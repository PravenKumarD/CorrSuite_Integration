using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;


public interface IOrderExportDataHandler : IExportDataHandler<OrderItemDto> { }

public class OrderExportDataHandler : IOrderExportDataHandler
{
    private readonly IOrderDao _orderDao;
    private readonly IItemDao _itemDao;
    private readonly ILogger<OrderExportDataHandler> _logger;

    public OrderExportDataHandler(IOrderDao OrderDao, IItemDao ItemDao, ILogger<OrderExportDataHandler> logger)
    {
        _orderDao = OrderDao;
        _itemDao = ItemDao;
        _logger = logger;
    }

    public async Task<List<ExportData<OrderItemDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {        
        _logger.LogInformation("Getting the bulk data export for orders with offset {eventListenerStatus.Pointer} for Next {eventListener.BatchSize} Rows", eventListenerStatus.Pointer, eventListener.BatchSize);
        return await ProcessDataForExport(eventListener, eventListenerStatus, exportTransaction, eventListenerStatus.Pointer);
    }

    public async Task<List<ExportData<OrderItemDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        _logger.LogInformation("Getting the real time data export for orders with offset {eventListenerStatus.Pointer} for Next {eventListener.BatchSize} Rows", eventListenerStatus.Pointer, eventListener.BatchSize);
        return await ProcessDataForExport(eventListener, eventListenerStatus, exportTransaction, 0);
    }

    internal async Task<List<ExportData<OrderItemDto>>> ProcessDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction, int _pointer)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {_pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        string txnQuery = _query.Replace("parameterPlaceholders", $"{eventListenerStatus.lastreadindex.ToString()}");  


        List<ExportData<OrderWrapperDto>> _ordersId = await _orderDao.GetAllOrders(txnQuery);
        exportTransaction.TransactionCount = _ordersId.Count();

        // Extract OrderID values and form an IN clause
        var orderIds = _ordersId.Select(o => new { o.Data.OrderID, o.Data.PlantId }).Distinct().ToList();

        if (orderIds.Count == 0)
        {            
            _logger.LogInformation("No Orders found in the query result.");
            return new List<ExportData<OrderItemDto>>(); // Return empty list if no order IDs found
        }
        string inClause = string.Join(", ", orderIds.Select(o => $"'{o.OrderID}'")); // Ensure each ID is quoted
     
        EventListenerQueryDto _EventListenerOrderQueryDto = eventListener.EventListenerQueries?.FirstOrDefault(query => query.Name == "order");
        string cOrderQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;
        EventListenerQueryDto _EventListenerItemQueryDto = eventListener.EventListenerQueries?.FirstOrDefault(query => query.Name == "item");
        string cItemQuery = _EventListenerItemQueryDto?.Query ?? string.Empty;

        if ((string.IsNullOrEmpty(cOrderQuery)) || (string.IsNullOrEmpty(cItemQuery)))
        {
            _logger.LogWarning("Order/Item query is not defined in the event listener configuration.");
        }

        string OrderQuery = cOrderQuery.Replace("parameterPlaceholders", $"{inClause}");  
        List<ProductionOrderDto> _Orderlist = await GetOrders(OrderQuery);
        string ItemQuery = cItemQuery.Replace("parameterPlaceholders", $"{inClause}");  
        List<ItemDto> _Itemlist = await GetItems(ItemQuery);

        List<ExportData<OrderItemDto>> orders = new List<ExportData<OrderItemDto>>();
        foreach (var orderId in orderIds)
        {
            var _order = new OrderItemDto
            {
                PlantId = orderId.PlantId,
                OrderID = orderId.OrderID,
                Order = _Orderlist?.FirstOrDefault(o => o.OrderID == orderId.OrderID),
                Items = _Itemlist?.Where(i => i.OrderID == orderId.OrderID).ToList()                
            };          
            orders.Add(new ExportData<OrderItemDto>
            {
                Data = _order,
                Extra = new Dictionary<string, string>
                {
                    { "Key", "Value" } // Example placeholder for extra data
                }
            });
        }

        _logger.LogInformation("processed {number} number of orders", orders.Count);
        var _readtransactions = _ordersId.Select(o => new { o.Data.TransactionLink}).Distinct().ToList();
        eventListenerStatus.lastreadindex = _readtransactions?.Max(x => x.TransactionLink) ?? eventListenerStatus.lastreadindex;
        return orders;
    }
    internal async Task<List<ProductionOrderDto>> GetOrders(string pOrderQuery)
    {
        List<ExportData<OrderWrapperDto>> _orders = await _orderDao.GetAllOrders(pOrderQuery);

        List<ProductionOrderDto> result = _orders.Select(m => m.Data).GroupBy(h => h.HdrPrimaryID)
                            .Select(g => new ProductionOrderDto
                            {
                                PlantId = g.First().PlantId,
                                OrderID = g.First().OrderID,
                                Header = new ProductionOrderHeaderDto
                                {
                                    HdrDecription = g.First().HdrDecription,
                                    HdrPrimaryID = g.Key,
                                    HdrCustomerID = g.First().HdrCustomerID,
                                    HdrCustPO = g.First().HdrCustPO,
                                    HdrStatus = g.First().HdrStatus,
                                    HdrPlantID = g.First().HdrPlantID,
                                    HdrJobID = g.First().HdrJobID
                                },
                                Lines = g.GroupBy(l => l.LinePrimaryID)
                                         .Select(lg => new ProductionOrderLineDto
                                         {
                                             LineDescription = lg.First().LineDescription,
                                             LineDueDateTime = lg.First().LineDueDateTime,
                                             LineQty = lg.First().LineQty,
                                             LinePrimaryID = lg.Key
                                         }).ToList(),
                                Components = g.GroupBy(c => c.CompPrimaryID)
                                              .Select(cg => new ProductionOrderComponentDto
                                              {
                                                  CompDescription = cg.First().CompDescription,
                                                  CompDimWidth = cg.First().CompDimWidth,
                                                  CompDimLength = cg.First().CompDimLength,
                                                  CompDimHeight = cg.First().CompDimHeight,
                                                  CompDimNetWeight = cg.First().CompDimNetWeight,
                                                  CompPackDeliveryNumber = cg.First().CompPackDeliveryNumber,
                                                  CompPackNumberOut = cg.First().CompPackNumberOut,
                                                  CompPackNumberAcross = cg.First().CompPackNumberAcross,
                                                  CompPackNumberDown = cg.First().CompPackNumberDown,
                                                  CompPackQtyPerLog = cg.First().CompPackQtyPerLog,
                                                  CompPackLayersPerSkid = cg.First().CompPackLayersPerSkid,
                                                  CompPackLogsPerLayer = cg.First().CompPackLogsPerLayer,
                                                  CompPackStackPatternID = cg.First().CompPackStackPatternID,
                                                  CompPackPrimaryID = cg.First().CompPackPrimaryID,
                                                  CompQuantity = cg.First().CompQuantity,
                                                  CompManNumberOut = cg.First().CompManNumberOut,
                                                  CompRouteRefQty = cg.First().CompRouteRefQty,
                                                  CompTooperation = cg.First().CompTooperation,
                                                  CompPrimaryID = cg.Key,
                                                  CompDisplayID = cg.First().CompDisplayID,
                                                  CompFromoperation = cg.First().CompFromoperation,
                                                  CompOrderLine = cg.First().CompOrderLine
                                              }).ToList(),
                                Operations = g.GroupBy(o => o.OpPrimaryID)
                                              .Select(og => new ProductionOrderOperationDto
                                              {
                                                  OpBOMReference = og.First().OpBOMReference,
                                                  OpDimWidth = og.First().OpDimWidth,
                                                  OpDimLength = og.First().OpDimLength,
                                                  OpDimHeight = og.First().OpDimHeight,
                                                  OpDimNetWeight = og.First().OpDimNetWeight,
                                                  OpDistOrderLine = og.First().OpDistOrderLine,
                                                  OpDueDatetime = og.First().OpDueDatetime,
                                                  OpEarliestDateTime = og.First().OpEarliestDateTime,
                                                  OpPressWorkNumberOut = og.First().OpPressWorkNumberOut,
                                                  OpQuantity = og.First().OpQuantity,
                                                  OpRouteRefQty = og.First().OpRouteRefQty,
                                                  OpRouteTooperation = og.First().OpRouteTooperation,
                                                  OpRunTimeDuration = og.First().OpRunTimeDuration,
                                                  OpSetupTimeDuration = og.First().OpSetupTimeDuration,
                                                  OpPrimaryID = og.Key,
                                                  OpSystemConfigID = og.First().OpSystemConfigID,
                                                  OpWorkCenterID = og.First().OpWorkCenterID,
                                                  OpCostCenterID = og.First().OpCostCenterID,
                                                  OpJobID = og.First().OpJobID,
                                                  OpFormID = og.First().OpFormID,
                                                  OpFacilityID = og.First().OpFacilityID,
                                                  OpCostCenterConfig = og.First().OpCostCenterConfig
                                              }).ToList()
                            }).ToList();
        return result; 
    }

    internal async Task<List<ItemDto>> GetItems(string pItemQuery)
    {
        List<ExportData<ItemDto>> _Items = await _itemDao.GetAllItems(pItemQuery);

        List<ItemDto> result = _Items.Select(m => m.Data).GroupBy(h => h.ItemPrimaryID)
                            .Select(g => new ItemDto
                            {
                                PlantId = g.First().PlantId,
                                OrderID = g.First().OrderID,
                                ItemPrimaryID = g.Key,
                                ItemDimWidth = g.First().ItemDimWidth,
                                ItemDimLength = g.First().ItemDimLength,
                                ItemDimHeight = g.First().ItemDimHeight,
                                ItemDimNetWeight = g.First().ItemDimNetWeight,
                                ItemBaseUOMCode = g.First().ItemBaseUOMCode,
                                SeqNumber = g.First().SeqNumber,
                                MinSeqNumber = g.First().SeqNumber,
                                MaxSeqNumber = g.First().SeqNumber,
                                OpBOMReference = g.First().OpBOMReference
                            }).ToList();

        foreach (var item in _Items)
        {
            if (!string.IsNullOrEmpty(item.Data.OpBOMReference))
            {
                result.Add(new ItemDto
                {
                    PlantId = item.Data.PlantId,
                    OrderID = item.Data.OrderID,
                    ItemPrimaryID = item.Data.OpBOMReference,
                    ItemDimWidth = 0,
                    ItemDimLength = 0,
                    ItemDimHeight = 0,
                    ItemDimNetWeight = 0,
                    ItemBaseUOMCode = item.Data.ItemBaseUOMCode
                });
            }
        }
        return result; 
    }
    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<OrderItemDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<OrderItemDto>> data)
    {
        return true;
    }
}