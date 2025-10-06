using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using Moq;

namespace corr.integration.core.tests.handler
{
    public class OrderExportDataHandlerTests
    {
        private readonly Mock<IOrderDao> _orderDaoMock;
        private readonly Mock<IItemDao> _itemDaoMock;
        private readonly Mock<ILogger<OrderExportDataHandler>> _loggerMock;
        private readonly OrderExportDataHandler _handler;

        public OrderExportDataHandlerTests()
        {
            _orderDaoMock = new Mock<IOrderDao>();
            _itemDaoMock = new Mock<IItemDao>();
            _loggerMock = new Mock<ILogger<OrderExportDataHandler>>();
            _handler = new OrderExportDataHandler(_orderDaoMock.Object, _itemDaoMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetBulkDataForExport_ShouldReturnOrders_WhenDataExists()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Orders" },
                EventListenerQueries = new List<EventListenerQueryDto>
                {
                    new EventListenerQueryDto { Name = "order", Query = "SELECT * FROM Orders WHERE OrderID IN (parameterPlaceholders)" },
                    new EventListenerQueryDto { Name = "item", Query = "SELECT * FROM Items WHERE OrderID IN (parameterPlaceholders)" }
                }
            };

            var status = new EventListenerStatusDto { Pointer = 0, lastreadindex = 0 };
            var transaction = new ExportTransactionDto();

            _orderDaoMock
                .Setup(d => d.GetAllOrders(It.IsAny<string>()))
                .ReturnsAsync(new List<ExportData<OrderWrapperDto>>
                {
                    new ExportData<OrderWrapperDto>
                {
                    Data = new OrderWrapperDto
                    {
                        OrderID = "ORD001",
                        PlantId = "PLANT1",
                        TransactionLink = 1,
                        HdrDecription = "Sample Production Order",
                        HdrPrimaryID = "HDR001",
                        HdrCustomerID = "CUST001",
                        HdrCustPO = "PO12345",
                        HdrStatus = "Released",
                        HdrPlantID = "PLANT1",
                        HdrJobID = "JOB001",
                        LineDescription = "Line Item 1",
                        LineDueDateTime = new DateTime(2025, 9, 2, 8, 30, 0),
                        LineQty = 100,
                        LinePrimaryID = "LINE001",
                        CompDescription = "Component A",
                        CompDimWidth = 12.5m,
                        CompDimLength = 25.0m,
                        CompDimHeight = 5.0m,
                        CompDimNetWeight = 10.2m,
                        CompPackDeliveryNumber = 101,
                        CompPackNumberOut = 2,
                        CompPackNumberAcross = 3,
                        CompPackNumberDown = 4,
                        CompPackQtyPerLog = 50,
                        CompPackLayersPerSkid = 5,
                        CompPackLogsPerLayer = 2,
                        CompPackStackPatternID = "PATTERN001",
                        CompPackPrimaryID = 1001,
                        CompQuantity = 200.0m,
                        CompManNumberOut = 1,
                        CompRouteRefQty = 10.5m,
                        CompTooperation = "OP200",
                        CompPrimaryID = "COMP001",
                        CompDisplayID = "COMP-DIS-01",
                        CompFromoperation = "OP100",
                        CompOrderLine = "LINE001",
                        OpBOMReference = "BOM001",
                        OpDimWidth = 30.0m,
                        OpDimLength = 40.0m,
                        OpDimHeight = 10.0m,
                        OpDimNetWeight = 20.5m,
                        OpDistOrderLine = "DIST001",
                        OpDueDatetime = DateTime.UtcNow.AddDays(5),
                        OpEarliestDateTime = DateTime.UtcNow,
                        OpPressWorkNumberOut = 10,
                        OpQuantity = 500.0m,
                        OpRouteRefQty = 15.0m,
                        OpRouteTooperation = "OP300",
                        OpRunTimeDuration = "2h",
                        OpSetupTimeDuration = "30m",
                        OpPrimaryID = "OP001",
                        OpSystemConfigID = "SYS001",
                        OpWorkCenterID = "WC001",
                        OpCostCenterID = "CC001",
                        OpJobID = "JOB001",
                        OpFormID = "FORM001",
                        OpFacilityID = "FAC001",
                        OpCostCenterConfig = "COSTCFG001",
                        SeqNumber = 1,
                        MinSeqNumber = 1,
                        MaxSeqNumber = 5
                    }
                    }
                });

            _itemDaoMock
                .Setup(d => d.GetAllItems(It.IsAny<string>()))
                .ReturnsAsync(new List<ExportData<ItemDto>>
                {
                    new ExportData<ItemDto>
                    {
                        Data = new ItemDto
                        {
                            OrderID = "ORD001",
                            ItemPrimaryID = "ITEM001",
                            PlantId = "PLANT1",
                            OpBOMReference = "BOM001",
                            ItemDimWidth = 15.5m,
                            ItemDimLength = 25.0m,
                            ItemDimHeight = 10.0m,
                            ItemDimNetWeight = 5.25m,
                            ItemBaseUOMCode = "PCS",
                            SeqNumber = 1,
                            MinSeqNumber = 1,
                            MaxSeqNumber = 10
                        }
                    }
                });

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, status, transaction);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Count);
            var order = result.First().Data;
            Assert.Equal("ORD001", order.OrderID);
            Assert.Equal("PLANT1", order.PlantId);
           // ProductionOrderDto (mapped from OrderWrapperDto)
            var productionOrder = order.Order;
            Assert.NotNull(productionOrder);
            Assert.NotNull(productionOrder.Lines);
            Assert.Equal(1, productionOrder.Lines.Count);
            Assert.Equal("ORD001", productionOrder.OrderID);
            Assert.Equal("PLANT1", productionOrder.PlantId);
            Assert.Equal("HDR001", productionOrder.Header.HdrPrimaryID);
            Assert.Equal("Sample Production Order", productionOrder.Header.HdrDecription);
            Assert.Equal("CUST001", productionOrder.Header.HdrCustomerID);
            Assert.Equal("PO12345", productionOrder.Header.HdrCustPO);
            Assert.Equal("Released", productionOrder.Header.HdrStatus);
            Assert.Equal("PLANT1", productionOrder.Header.HdrPlantID);
            Assert.Equal("JOB001", productionOrder.Header.HdrJobID);

            // Line
            
            Assert.Equal("Line Item 1", productionOrder.Lines.First().LineDescription);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), productionOrder.Lines.First().LineDueDateTime);
            Assert.Equal(100, productionOrder.Lines.First().LineQty);
            Assert.Equal("LINE001", productionOrder.Lines.First().LinePrimaryID);

            // Component
            Assert.Single(productionOrder.Components);
            Assert.NotNull(productionOrder.Components);
            Assert.Equal(1, productionOrder.Components.Count);
            var comp = productionOrder.Components.First();
            Assert.Equal("Component A", comp.CompDescription);
            Assert.Equal(12.5m, comp.CompDimWidth);
            Assert.Equal(25.0m, comp.CompDimLength);
            Assert.Equal(5.0m, comp.CompDimHeight);
            Assert.Equal(10.2m, comp.CompDimNetWeight);
            Assert.Equal(101, comp.CompPackDeliveryNumber);
            Assert.Equal(1, comp.CompManNumberOut);
            Assert.Equal("COMP001", comp.CompPrimaryID);
            Assert.Equal("COMP-DIS-01", comp.CompDisplayID);
            Assert.Equal("LINE001", comp.CompOrderLine);

            // Operation
            Assert.NotNull(productionOrder.Operations);
            Assert.Equal(1, productionOrder.Operations.Count);
            var op = productionOrder.Operations.First();
            Assert.Equal("BOM001", op.OpBOMReference);
            Assert.Equal(30.0m, op.OpDimWidth);
            Assert.Equal(40.0m, op.OpDimLength);
            Assert.Equal(10.0m, op.OpDimHeight);
            Assert.Equal(20.5m, op.OpDimNetWeight);
            Assert.Equal("DIST001", op.OpDistOrderLine);
            Assert.Equal(10, op.OpPressWorkNumberOut);
            Assert.Equal(500.0m, op.OpQuantity);
            Assert.Equal(15.0m, op.OpRouteRefQty);
            Assert.Equal("OP300", op.OpRouteTooperation);
            Assert.Equal("2h", op.OpRunTimeDuration);
            Assert.Equal("30m", op.OpSetupTimeDuration);
            Assert.Equal("OP001", op.OpPrimaryID);
            Assert.Equal("SYS001", op.OpSystemConfigID);
            Assert.Equal("WC001", op.OpWorkCenterID);
            Assert.Equal("CC001", op.OpCostCenterID);
            Assert.Equal("JOB001", op.OpJobID);
            Assert.Equal("FORM001", op.OpFormID);
            Assert.Equal("FAC001", op.OpFacilityID);
            Assert.Equal("COSTCFG001", op.OpCostCenterConfig);
            
            var item = order.Items.First(i => i.ItemPrimaryID == "ITEM001");
            Assert.Equal("ORD001", item.OrderID);
            Assert.Equal("ITEM001", item.ItemPrimaryID);
            Assert.Equal("PLANT1", item.PlantId);
            Assert.Equal("BOM001", item.OpBOMReference);
            Assert.Equal(15.5m, item.ItemDimWidth);
            Assert.Equal(25.0m, item.ItemDimLength);
            Assert.Equal(10.0m, item.ItemDimHeight);
            Assert.Equal(5.25m, item.ItemDimNetWeight);
            Assert.Equal("PCS", item.ItemBaseUOMCode);
            Assert.Equal(1, item.SeqNumber);
            Assert.Equal(1, item.MinSeqNumber);
            Assert.Equal(1, item.MaxSeqNumber);

            
            var bomItem = order.Items.First(i => i.ItemPrimaryID == "BOM001");
            Assert.Equal("ORD001", bomItem.OrderID);
            Assert.Equal("BOM001", bomItem.ItemPrimaryID);
            Assert.Equal("PLANT1", bomItem.PlantId);
            Assert.Equal("PCS", bomItem.ItemBaseUOMCode);
            Assert.Equal(0, bomItem.ItemDimWidth);
            Assert.Equal(0, bomItem.ItemDimLength);
            Assert.Equal(0, bomItem.ItemDimHeight);
            Assert.Equal(0, bomItem.ItemDimNetWeight);
        }

        [Fact]
        public async Task GetBulkDataForExport_ShouldReturnEmpty_WhenNoOrdersFound()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Orders" }
            };
            var status = new EventListenerStatusDto { Pointer = 0 };
            var transaction = new ExportTransactionDto();

            _orderDaoMock
                .Setup(d => d.GetAllOrders(It.IsAny<string>()))
                .ReturnsAsync(new List<ExportData<OrderWrapperDto>>());

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, status, transaction);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetDataForExport_ShouldCallProcessDataForExport_WithPointerZero()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Orders" }
            };
            var status = new EventListenerStatusDto { Pointer = 10 };
            var transaction = new ExportTransactionDto();

            _orderDaoMock
                .Setup(d => d.GetAllOrders(It.IsAny<string>()))
                .ReturnsAsync(new List<ExportData<OrderWrapperDto>>());

            // Act
            var result = await _handler.GetDataForExport(eventListener, status, transaction);

            // Assert
            Assert.Empty(result);
            _orderDaoMock.Verify(d => d.GetAllOrders(It.Is<string>(s => s.Contains("OFFSET 0 ROWS"))), Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ShouldReturnTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var status = new EventListenerStatusDto();
            var data = new List<ExportData<OrderItemDto>>();

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, status, data);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ProcessPostExport_ShouldReturnTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var status = new EventListenerStatusDto();
            var data = new List<ExportData<OrderItemDto>>();

            // Act
            var result = await _handler.ProcessPostExport(eventListener, status, data);

            // Assert
            Assert.True(result);
        }
    }
}
