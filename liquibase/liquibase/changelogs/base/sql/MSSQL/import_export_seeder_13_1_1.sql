 UPDATE event_listener_config SET data='select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink' WHERE id=( SELECT TOP 1 id FROM event_listener WHERE entity_name='customer' AND destination='Bulksync Export')
UPDATE event_listener_config SET data='select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink' where id=( SELECT TOP 1 id FROM event_listener WHERE entity_name='customer' AND destination='Realtime Export')
UPDATE event_listener_config
SET data = '
WITH InventoryBalance AS (
    SELECT 
        o.OrderID, 
        o.PartID, 
        o.ControllerOrderID, 
        o.SpecID, 
        p.PlantId, 
        m.MachineID, 
        t.dataint1 AS TagNumber, 
        t.dataint2 AS OrderLink, 
        t.dataint3 AS ProducedByOperationNo, 
        t.DataInt5 AS SheetsPerLoad, 
        t.DataInt8 AS LocationType, 
        ls.StationName, 
        operation.operationno, 
        t.transactionlink,
        ActiveMachines.Setting, 
        ROW_NUMBER() OVER (PARTITION BY t.transactionlink ORDER BY t.transactionlink, operation.OperationNo) AS SeqNumber
    FROM transact t with (nolock) 
    LEFT JOIN orders o with (nolock) ON o.orderlink = t.dataint2
    LEFT JOIN operation with (nolock) ON o.orderlink = operation.OrderLink 
        AND operation.OPLineupItemID = o.ControllerOrderID 
        AND operation.operationNo > IIF (t.dataint3 = 0, 10, t.dataint3) 
    LEFT JOIN plant p with (nolock) ON p.plantlink = o.plantlink
    LEFT JOIN loadtag_station ls with (nolock) ON ls.stationidx = t.dataint7
    LEFT JOIN machine m with (nolock) ON m.arealink = ls.machinelink
    LEFT JOIN (
        SELECT CAST([value] AS INT) AS Setting
        FROM STRING_SPLIT(
            (SELECT TOP 1 Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '',''
        )
    ) AS ActiveMachines ON operation.OPMachineLink = ActiveMachines.Setting
    WHERE t.transactiontype IN (250, 251) 
      AND t.DataInt8 IN (10, 15, 35, 75, 77)
)
SELECT 
    Transactionlink, 
    TagNumber, 
    OrderID, 
    PartID, 
    ControllerOrderID, 
    SpecID, 
    PlantId, 
    MachineID, 
    OrderLink, 
    ProducedByOperationNo, 
    SheetsPerLoad, 
    LocationType, 
    StationName, 
    operationno, 
    Setting, 
    SpecID AS Description,
    IIF(
        ProducedByOperationNo < 20, 
        OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_10_Sheets'', 
        OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_'' + CAST(ProducedByOperationNo AS varchar) + ''_'' + MachineID
    ) AS ItemPrimaryID
FROM InventoryBalance
WHERE SeqNumber = 1 
  AND Setting IS NOT NULL
ORDER BY transactionlink
'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Realtime Export';