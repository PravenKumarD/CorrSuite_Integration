UPDATE event_listener_query
SET query = 'WITH OperationNoGroup AS (
    SELECT
        OrderID,
        PartID,
        OperationNo,
        MachineID,
        ROW_NUMBER() OVER (ORDER BY OrderID, PartID, OperationNo) AS GroupNo
    FROM (
        SELECT DISTINCT Orders.OrderID, Orders.PartID, Operation.OperationNo, Machine.MachineID
        FROM Orders with (nolock) 
        JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink
        JOIN machine with (nolock) ON operation.OPMachineLink = machine.AreaLink
        WHERE operation.OperationNo > 10 and Orders.OrderID IN (parameterPlaceholders)
    ) v
),
PrevOperationNoGroup AS (
    SELECT
        OrderID,
        PartID,
        OperationNo,
        LAG(OperationNo) OVER (PARTITION BY OrderID, PartID ORDER BY GroupNo) AS PrevOperationNo,
        LAG(MachineID) OVER (PARTITION BY OrderID, PartID ORDER BY GroupNo) AS PrevMachineID
    FROM OperationNoGroup
),
CTE AS (
    SELECT 
        Orders.OrderLink,
        Operation.OperationLink,
        Operation.OperationNo,
        Operation.SplitNumber,
        Orders.OrderID,
        Orders.PartID,
        ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderID, Orders.PartID, Operation.OperationNo, Orders.OrderLink, Operation.SplitNumber) AS SeqNumber,
        (Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(COALESCE(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS opPrimaryID,
        DENSE_RANK() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderID, Orders.PartID, Operation.OperationNo) AS OpSeqNumber,
        ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID, Operation.OperationNo ORDER BY Orders.OrderID, Orders.PartID, Operation.OperationNo, Orders.OrderLink, Operation.SplitNumber) AS OpSplitSeqNumber,
        Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID AS ItemPrimaryID,
        Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(PrevOperationNoGroup.PrevOperationNo AS varchar) + ''_'' + PrevOperationNoGroup.PrevMachineID AS PrevItemPrimaryID,
        PrevOperationNoGroup.PrevOperationNo,
        PrevOperationNoGroup.PrevMachineID
    FROM Orders with (nolock) 
    JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink
    JOIN machine with (nolock) ON operation.OPMachineLink = machine.AreaLink
    JOIN PrevOperationNoGroup ON Orders.OrderID = PrevOperationNoGroup.OrderID
        AND Orders.PartID = PrevOperationNoGroup.PartID
        AND Operation.OperationNo = PrevOperationNoGroup.OperationNo
    WHERE operation.OperationNo > 10 and Orders.OrderID IN (parameterPlaceholders)
)
SELECT 
    Orders.SpecID AS HdrDecription,
    Orders.OrderID AS HdrPrimaryID,
    CustID AS HdrCustomerID,
    Orders.CustPO AS HdrCustPO,
    CASE 
        WHEN Orders.TrackingStatus = 70 THEN ''Complete''
        WHEN Orders.TrackingStatus = 253 THEN ''Cancelled''
        ELSE ''Committed''
    END AS HdrStatus,
    Orders.OrderID AS OrderID,
    plant.PlantID AS PlantId,
    plant.PlantID AS HdrPlantID,
    Orders.OrderID AS HdrJobID,
    Orders.CustPO + ''-'' + Orders.SpecID AS LineDescription,
    Orders.LateProductionDateTime AS LineDueDateTime,
    Orders.TotalItemsRequired AS LineQty,
    (Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'')) AS LinePrimaryID,
    Orders.SpecID AS CompDescription,
    Operation.FItemWidthIn AS CompDimWidth,
    Operation.FItemLengthIn AS CompDimLength,
    Grade.BoardCaliper AS CompDimHeight,
    Orders.WeightPerPiece AS CompDimNetWeight,
    1 AS CompPackDeliveryNumber,
    Operation.NumberOut AS CompPackNumberOut,
    Operation.FNumberUpWidth AS CompPackNumberAcross,
    Operation.FNumberUpLength AS CompPackNumberDown,
    Orders.ItemsPerBundle AS CompPackQtyPerLog,
    Orders.TiersPerUnit AS CompPackLayersPerSkid,
    Orders.BundlesPerTier AS CompPackLogsPerLayer,
    Orders.StackingPatternID AS CompPackStackPatternID,
    ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) + 1 AS CompPackPrimaryID,
    (Operation.FPiecesPlannedIn * Operation.NumberOut) AS CompQuantity,
    Operation.NumberOut AS CompManNumberOut,
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderID, Orders.PartID, Operation.OperationNo, Orders.OrderLink, Operation.SplitNumber))) AS CompRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderID, Orders.PartID, Operation.OperationNo, Orders.OrderLink, Operation.SplitNumber) AS CompTooperation,
    Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(COALESCE(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID AS CompPrimaryID,
    IIF (
        CTE.OpSplitSeqNumber = (MAX(CTE.OpSplitSeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID, CTE.OperationNo ORDER BY CTE.OrderID, CTE.PartID, CTE.OperationNo, CTE.OrderLink, CTE.SplitNumber RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING)),
        ItemPrimaryID,
        IIF (CTE.PrevOperationNo > 0, CTE.PrevItemPrimaryID, Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_10_Sheets'')
    ) AS CompDisplayID,
    CTE.opPrimaryID,
    CTE.opPrimaryID AS CompFromoperation,
    (Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'')) AS CompOrderLine,
    IIF (
        (CTE.OpSeqNumber = (MIN(CTE.OpSeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderID, CTE.PartID, CTE.OperationNo, CTE.OrderLink, CTE.SplitNumber))),
        Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_10_Sheets'',
        NULL
    ) AS OpBOMReference,
    Operation.FItemWidthIn AS OpDimWidth,
    Operation.FItemLengthIn AS OpDimLength,
    Grade.BoardCaliper AS OpDimHeight,
    Orders.WeightPerPiece AS OpDimNetWeight,
    Orders.OrderLink AS OpDistOrderLine,
    Orders.LateProductionDateTime AS OpDueDatetime,
    Orders.EarlyProductionDateTime AS OpEarliestDateTime,
    Operation.NumberOut AS OpPressWorkNumberOut,
    Operation.FPiecesPlannedIn * Operation.NumberOut AS OpQuantity,
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderID, Orders.PartID, Operation.OperationNo, Orders.OrderLink, Operation.SplitNumber))) AS OpRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderID, Orders.PartID, Operation.OperationNo, Orders.OrderLink, Operation.SplitNumber) AS OpRouteTooperation,
    IIF (
        (Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) > 0,
        ''PT'' + CAST(((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) * 60) AS varchar) + ''S'',
        ''PT0S''
    ) AS OpRunTimeDuration,
    ''PT'' + CAST((Operation.FProjectedSetupDuration * 60) AS varchar) + ''S'' AS OpSetupTimeDuration,
    CTE.opPrimaryID AS OpPrimaryID,
    Machine.MachineID AS OpSystemConfigID,
    Machine.MachineID AS OpWorkCenterID,
    Machine.MachineID AS OpCostCenterID,
    Orders.OrderID AS OpJobID,
    (Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'')) AS OpFormID,
    plant.PlantID AS OpFacilityID,
    ''01'' AS OpCostCenterConfig,
    CTE.SeqNumber,
    CTE.OpSeqNumber,
    CTE.OpSplitSeqNumber,
    MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderID, CTE.PartID, CTE.OperationNo, CTE.OrderLink, CTE.SplitNumber) AS MinSeqNumber,
    MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderID, CTE.PartID, CTE.OperationNo, CTE.OrderLink, CTE.SplitNumber RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS MaxSeqNumber,
    PrevOperationNo,
    PrevMachineID,
    PrevItemPrimaryID
FROM Orders with (nolock) 
JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink
JOIN CTE ON Orders.OrderLink = CTE.OrderLink AND operation.OperationLink = CTE.OperationLink
JOIN grade with (nolock) ON Orders.GradeLink = grade.GradeLink
JOIN machine with (nolock) ON operation.OPMachineLink = machine.AreaLink
JOIN plant with (nolock) ON Orders.PlantLink = plant.PlantLink
JOIN spec with (nolock) ON Orders.SpecLink = spec.SpecLink
JOIN Customer with (nolock) ON Orders.ShipCustomerLink = customer.CustomerLink
WHERE operation.OperationNo > 10 and Orders.OrderID IN (parameterPlaceholders)
ORDER BY Orders.OrderID, Orders.PartID, operation.OperationNo, Orders.OrderLink, Operation.SplitNumber'
WHERE name = 'order';