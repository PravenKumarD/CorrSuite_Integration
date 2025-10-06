update event_listener_config set data = 'select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.custID <> '''') and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0)
     order by customer.CustomerLink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Customer'
  AND event_listener.destination = 'Realtime Export';

update event_listener_config set data = 'select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.custID <> '''') and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Customer'
  AND event_listener.destination = 'Bulksync Export';

update event_listener_config set data = 'WITH InventoryBalance AS (select o.OrderID, 
o.PartID, o.ControllerOrderID, o.SpecID, p.PlantId, m.MachineID, dataint1 TagNumber, dataint2 OrderLink, 
dataint3 ProducedByOperationNo, DataInt5 SheetsPerLoad, DataInt8 LocationType, ls.StationName, operation.operationno, t.transactionlink,
ActiveMachines.Setting, (row_number() over (partition by t.transactionlink order by t.transactionlink, operation.OperationNo)) as SeqNumber
from transact t with (nolock) 
left join orders o with (nolock) on o.orderlink = t.dataint2
left join operation with (nolock) on o.orderlink = operation.OrderLink and operation.OPLineupItemID = o.ControllerOrderID and operation.operationNo > IIF (t.dataint3 = 0, 10, t.dataint3)
left join plant p with (nolock) on p.plantlink = o.plantlink
left join loadtag_station ls with (nolock) on ls.stationidx = t.dataint7
left join machine m with (nolock) on m.arealink = ls.machinelink
left join (SELECT CAST(value AS INT) AS Setting
FROM STRING_SPLIT((SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','' )) as ActiveMachines 
on operation.OPMachineLink = ActiveMachines.Setting
where transactiontype in (250, 251) and t.DataInt8 in (10, 15, 35, 75, 77))
SELECT Transactionlink, TagNumber, OrderID, PartID, ControllerOrderID, SpecID, PlantId, MachineID, OrderLink, ProducedByOperationNo, 
SheetsPerLoad, LocationType, StationName, operationno, Setting, SpecID as Description,
IIF ((ProducedByOperationNo < 20) , OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_10_Sheets'', 
OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_'' + CAST(ProducedByOperationNo AS varchar) + ''_'' + MachineID) as ItemPrimaryID
FROM InventoryBalance
WHERE SeqNumber = 1 and Setting is not null
order by transactionlink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Realtime Export';
