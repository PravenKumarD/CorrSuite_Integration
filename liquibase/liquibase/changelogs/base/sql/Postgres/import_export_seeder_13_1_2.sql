update event_listener_query set query = 'with 
OperationNoGroup AS (
  SELECT
    OrderID,
	PartID,
    OperationNo,
	MachineID,
    ROW_NUMBER() OVER (ORDER BY OrderID, PartID, OperationNo) AS GroupNo
  FROM (
    SELECT DISTINCT Orders.OrderID, Orders.PartID, Operation.OperationNo, Machine.MachineID FROM Orders with (nolock) 
    join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
    join machine with (nolock) on operation.OPMachineLink = machine.AreaLink 
    where operation.OperationNo > 10 and Orders.OrderID in (parameterPlaceholders)
  ) v
),
PrevOperationNoGroup AS (
  SELECT
    OrderID,
	PartID,
    OperationNo,
    LAG(OperationNo) OVER (partition by OrderID, PartID ORDER BY GroupNo) AS PrevOperationNo,
    LAG(MachineID) OVER (partition by OrderID, PartID ORDER BY GroupNo) AS PrevMachineID
  FROM OperationNoGroup
),
CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Operation.SplitNumber, Orders.OrderID, Orders.PartID,
 (row_number() over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderID, Orders.PartID, Operation.OperationNo, Orders.OrderLink, Operation.SplitNumber)) as SeqNumber, 
 (Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID, 
 (DENSE_RANK() over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderID, Orders.PartID, Operation.OperationNo)) as OpSeqNumber,
 (row_number() over (partition by Orders.OrderID, Orders.PartID, Operation.OperationNo order by Orders.OrderID, Orders.PartID, Operation.OperationNo, Orders.OrderLink, Operation.SplitNumber)) as OpSplitSeqNumber,
 Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID as ItemPrimaryID,
 Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(PrevOperationNoGroup.PrevOperationNo AS varchar) + ''_'' + PrevOperationNoGroup.PrevMachineID as PrevItemPrimaryID,
 PrevOperationNoGroup.PrevOperationNo,
 PrevOperationNoGroup.PrevMachineID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
 join PrevOperationNoGroup on orders.OrderID = PrevOperationNoGroup.orderID and orders.PartID = PrevOperationNoGroup.PartID and Operation.OperationNo = PrevOperationNoGroup.operationNo
 where operation.OperationNo > 10 and Orders.OrderID in (parameterPlaceholders))
select 
Orders.SpecID as HdrDecription,
Orders.OrderID as HdrPrimaryID,
CustID as HdrCustomerID,
Orders.CustPO as HdrCustPO,
(case 
   when Orders.TrackingStatus = 70 then ''Complete''
   when Orders.TrackingStatus = 253 then ''Cancelled''	 
   else ''Committed''  
 end 
) HdrStatus,
Orders.OrderID as OrderID,
plant.PlantID as PlantId,
plant.PlantID as HdrPlantID,
Orders.OrderID as HdrJobID,
Orders.CustPO + ''-'' + Orders.SpecID as LineDescription,
Orders.LateProductionDateTime as LineDueDateTime,
Orders.TotalItemsRequired as LineQty,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as LinePrimaryID,
Orders.SpecID as CompDescription,
Operation.FItemWidthIn as CompDimWidth,
Operation.FItemLengthIn as CompDimLength,
Grade.BoardCaliper as CompDimHeight,
Orders.WeightPerPiece as CompDimNetWeight,
1 as CompPackDeliveryNumber,
Operation.NumberOut as CompPackNumberOut,
Operation.FNumberUpWidth as CompPackNumberAcross,
Operation.FNumberUpLength as CompPackNumberDown,
Orders.ItemsPerBundle as CompPackQtyPerLog,
Orders.TiersPerUnit as CompPackLayersPerSkid,
Orders.BundlesPerTier as CompPackLogsPerLayer,
Orders.StackingPatternID as CompPackStackPatternID,
(row_number() over (partition by Orders.OrderID, Orders.PartID order by Operation.OperationNo) + 1) as CompPackPrimaryID,
(Operation.FPiecesPlannedIn * Operation.NumberOut) as CompQuantity,
Operation.NumberOut as CompManNumberOut,
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderID, Orders.PartID, operation.OperationNo, Orders.OrderLink, Operation.SplitNumber))) as CompRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderID, Orders.PartID, operation.OperationNo, Orders.OrderLink, Operation.SplitNumber) as CompTooperation,
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID  as CompPrimaryID,
IIF (CTE.OpSplitSeqNumber = (Max(CTE.OpSplitSeqNumber) over (partition by CTE.OrderID, CTE.PartID, CTE.OperationNo  order by CTE.OrderID, CTE.PartID, CTE.OperationNo, CTE.OrderLink , CTE.SplitNumber RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING)), ItemPrimaryID, 
IIF (CTE.PrevOperationNo > 0, CTE.PrevItemPrimaryID, Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_10_Sheets'')) as CompDisplayID,
CTE.opPrimaryID,
CTE.opPrimaryID as CompFromoperation,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as CompOrderLine,
IIF ((CTE.OpSeqNumber  = (Min(CTE.OpSeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderID, CTE.PartID, CTE.OperationNo, CTE.OrderLink, CTE.SplitNumber))) , 
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_10_Sheets'', 
null) as OpBOMReference,
Operation.FItemWidthIn as OpDimWidth,
Operation.FItemLengthIn as OpDimLength,
Grade.BoardCaliper as OpDimHeight,
Orders.WeightPerPiece as OpDimNetWeight,
Orders.OrderLink as OpDistOrderLine,
Orders.LateProductionDateTime as OpDueDatetime,
Orders.EarlyProductionDateTime as OpEarliestDateTime,
Operation.NumberOut as OpPressWorkNumberOut,
Operation.FPiecesPlannedIn * Operation.NumberOut as OpQuantity,
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderID, Orders.PartID, operation.OperationNo, Orders.OrderLink, Operation.SplitNumber))) as OpRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderID, Orders.PartID, operation.OperationNo, Orders.OrderLink, Operation.SplitNumber) as OpRouteTooperation,
IIF ((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) > 0, ''PT''+CAST(((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) * 60) AS VarChar)+''S'', ''PT0S'') as OpRunTimeDuration,
''PT''+CAST((Operation.FProjectedSetupDuration * 60) AS VarChar)+''S'' as OpSetupTimeDuration,
CTE.opPrimaryID as OpPrimaryID,
Machine.MachineID as OpSystemConfigID,
Machine.MachineID as OpWorkCenterID,
Machine.MachineID as OpCostCenterID,
Orders.OrderID as OpJobID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as OpFormID,
plant.PlantID as OpFacilityID,
''01'' as OpCostCenterConfig,
CTE.SeqNumber,
CTE.OpSeqNumber,
CTE.OpSplitSeqNumber,
Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderID, CTE.PartID, CTE.OperationNo, CTE.OrderLink, CTE.SplitNumber) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderID, CTE.PartID, CTE.OperationNo, CTE.OrderLink, CTE.SplitNumber RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber,
PrevOperationNo,
PrevMachineID,
PrevItemPrimaryID
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where operation.OperationNo > 10 and Orders.OrderID in (parameterPlaceholders)
order by Orders.OrderID, Orders.PartID, operation.OperationNo, Orders.OrderLink, Operation.SplitNumber' where name = 'order';