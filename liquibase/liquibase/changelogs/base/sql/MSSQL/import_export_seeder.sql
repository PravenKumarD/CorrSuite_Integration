-- -------------------------------------------------------------
-- Export Seeder (MSSQL Version)
-- -------------------------------------------------------------

-- 1. Table variable to capture inserted event_listener IDs with row numbers for mapping
DECLARE @temp_new_listener TABLE (
    rownum INT IDENTITY(1,1) PRIMARY KEY,
    id INT
);

-- 2. Insert into event_listener and capture IDs
INSERT INTO event_listener
    (event_name, entity_name, destination, description, frequency, batch_size, lastscantime, status, is_active, cdate, mdate, groupname, sequence, run_status, nap_time, bulksync)
OUTPUT INSERTED.id INTO @temp_new_listener(id)
VALUES
    ('plants', 'plants', 'bulksync', 'Bulk Sync Export for plants', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 1, 0, 10, 1),
    ('plants', 'plants', 'realtimesync', 'Real time Export for plants', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('machines', 'machines', 'bulksync', 'Bulk Sync Export for machines', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 2, 0, 10, 1),
    ('machines', 'machines', 'realtimesync', 'Real time Export for machines', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('users', 'users', 'bulksync', 'Bulk Sync Export for users', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 3, 0, 10, 1),
    ('users', 'users', 'realtimesync', 'Real time Export for users', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('process', 'downidlereasoncode', 'bulksync', 'Bulk Sync Export for opcodereason', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 5, 0, 10, 1),
    ('process', 'downidlereasoncode', 'realtimesync', 'Real time Export for opcodereason', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('process', 'setuprunwastecode', 'bulksync', 'Bulk Sync Export for SetupRunWasteCode', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 6, 0, 10, 1),
    ('process', 'setuprunwastecode', 'realtimesync', 'Real time Export for SetupRunWasteCode', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('process', 'damagecode', 'bulksync', 'Bulk Sync Export for DamageCode', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 7, 0, 10, 1),
    ('process', 'damagecode', 'realtimesync', 'Real time Export for DamageCode', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('process', 'order', 'bulksync', 'Bulk Sync Export for Order', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 14, 0, 10, 1),
    ('process', 'order', 'realtimesync', 'Real time Export for Order', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('process', 'opcode', 'bulksync', 'Bulk Sync Export for OpCode', '0/20 * * * * ?', 50, 0, 0, 0, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'Group1', 4, 0, 10, 1),
    ('process', 'opcode', 'realtimesync', 'Real time Export for OpCode', '0/20 * * * * ?', 1, 0, 0, 0, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'none', 0, 0, 0, 0),
    ('process', 'customer', 'bulksync', 'Bulk Sync Export for Customer', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 13, 0, 10, 1),
    ('process', 'customer', 'realtimesync', 'Real time Export for Customer', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('process', 'schedule', 'bulksync', 'Bulk Sync Export for Schedules', '0/20 * * * * ?', 100, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 15, 0, 10, 1),
    ('process', 'schedule', 'realtimesync', 'Real time Export for Schedules', '0 0/15 * * * ?', 100, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('process', 'plantshift', 'bulksync', 'Bulk Sync Export for PlantShift', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 8, 0, 10, 1),
    ('process', 'plantshift', 'realtimesync', 'Real time Export for PlantShift', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'MachineShiftGroup', 1, 0, 0, 0),
    ('process', 'crewusers', 'bulksync', 'Bulk Sync Export for CrewUsers', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 9, 0, 10, 1),
    ('process', 'crewusers', 'realtimesync', 'Real time Export for CrewUsers', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'MachineShiftGroup', 2, 0, 0, 0),
    ('process', 'machineshift', 'bulksync', 'Bulk Sync Export for MachineShift', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 10, 0, 10, 1),
    ('process', 'machineshift', 'realtimesync', 'Real time Export for MachineShift', '0 0 0 * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('adjustment', 'machineshift', 'realtimesync', 'Real time Export for MachineShift Adjustment', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'MachineShiftGroup', 3, 0, 0, 0),
    ('CreateOrUpdate', 'InventoryBalance', 'Bulksync Export', 'Bulk Sync Export for Inventory Balance', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 15, 0, 2000, 1),
    ('CreateOrUpdate', 'InventoryBalance', 'Realtime Export', 'Real time Export for Inventory Balance', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'Downshift', 'Bulksync Export', 'Bulk Sync Export for DownShift', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'BulkSync Group', 11, 0, 2000, 1),
    ('CreateOrUpdate', 'Downshift', 'Realtime Export', 'Real time Export for DownShift', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'Downtime', 'Bulksync Export', 'Bulk Sync Export for DownTime', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'BulkSync Group', 12, 0, 2000, 1),
    ('CreateOrUpdate', 'Downtime', 'Realtime Export', 'Real time Export for DownTime', '0 0 0 * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('Changes', 'Schedule', 'Realtime Export', 'Real time Export for Schedule changes', '0/20 * * * * ?', 1000, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'Supplier', 'Bulksync Export', 'Bulk Sync Export for Supplier', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 13, 0, 10, 1),
    ('CreateOrUpdate', 'Supplier', 'Realtime Export', 'Real time Export for Supplier', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('NewInvoice', 'Invoice', 'New Invoice', 'Export of New Invoices', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('FailedInvoice', 'Invoice', 'Failed Invoice', 'Export of Failed Invoices', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'FinishedGoods', 'Bulksync Export', 'Bulk Sync Export for FinishedGoods', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 13, 0, 10, 1),
    ('CreateOrUpdate', 'FinishedGoods', 'Realtime Export', 'Real time Export for FinishedGoods', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'SalesOrder', 'Bulksync Export', 'Bulk Sync Export for SalesOrder', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 13, 0, 10, 1),
    ('CreateOrUpdate', 'SalesOrder', 'Realtime Export', 'Real time Export for SalesOrder', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'ItemSpec', 'Bulk Export', 'Bulk Sync Export for ItemSpec', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'ItemSpec', 'Real time Export', 'Real time Export for ItemSpec', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'ProductionOrder', 'Bulk Export', 'Bulk Export Production Order', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
    ('CreateOrUpdate', 'ProductionOrder', 'Real time Export', 'Real time Export for Production Order', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0)
;

-- 3. Insert into event_listener_config using the captured IDs
INSERT INTO event_listener_config
    (event_listener_id, event_type, data, api_url, api_key, api_secret, other_attributes, cdate, mdate)
VALUES
    ((SELECT id FROM @temp_new_listener WHERE rownum = 1), 'query', 'Select Plantlink, PlantID, PlantName, (select case when setting is not null then IIF(setting = ''Metric'', ''true'', ''false'') else IIF(defaultvalue = ''Metric'', ''true'', ''false'') end UnitSetting from configsettingsrecdict rd with (nolock) left join configsettings cs with (nolock) on cs.item = rd.item where rd.item like ''%Units of Measure%'') MetricIndicator from Plant with (nolock) where (plantlink > 0) order by Plant.Plantlink',
        NULL, NULL, NULL, NULL, '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 2), 'query', 'Select Plantlink, PlantID, PlantName, (select case when setting is not null then IIF(setting = ''Metric'', ''true'', ''false'') else IIF(defaultvalue = ''Metric'', ''true'', ''false'') end UnitSetting from configsettingsrecdict rd with (nolock) left join configsettings cs with (nolock) on cs.item = rd.item where rd.item like ''%Units of Measure%'') MetricIndicator from Plant with (nolock) where (isnull(DataInt2302,0) = 0)  and (plantlink > 0) order by Plant.Plantlink',
        NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 3), 'query', 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription, (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) and (m.PlantLink > 0) and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1) order by m.AreaLink',
         NULL, NULL, NULL, NULL, '2025-03-11 14:12:08.230907', '2025-03-11 14:12:08.230907'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 4), 'query', 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription, (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) and (isnull(m.DataInt2302, 0) = 0) and (m.PlantLink > 0) and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1) order by m.AreaLink',
         NULL, NULL, NULL, NULL, '2025-03-11 14:13:29.23529', '2025-03-11 14:13:29.23529'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 5), 'query', 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag, u.UserID, p.PlantID, u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (isnull(u.DeletedFlag, 0) = 0) and (u.PlantLink > 0) and (u.UserLink > 0) order by u.UserLink',
        NULL, NULL, NULL, NULL, '2025-03-17 10:55:27.249576', '2025-03-17 10:55:27.249576'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 6), 'query', 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag , u.UserID, p.PlantID, u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (isnull(u.DataInt2305, 0) = 0) and (isnull(u.DeletedFlag, 0) = 0) and (u.PlantLink > 0) and (u.UserLink > 0) order by u.UserLink',
        NULL, NULL, NULL, NULL, '2025-03-17 10:55:27.249576', '2025-03-17 10:55:27.249576'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 7), 'query', 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.* , case 	when ISNULL(s.deletedflag,0) = 0 then 1 	else 0 	end as isActive from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (s.PlantLink > 0) and (s.StopReasonLink > 0) and (isnull(s.deletedflag,0) = 0) order by s.StopReasonLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 8), 'query', 
        'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*, case 	when ISNULL(s.deletedflag,0) = 0 then 1 	else 0 	end as isActive from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (isnull(s.dataint2301,0) = 0) and (s.PlantLink > 0) and (s.StopReasonLink > 0) and (isnull(s.deletedflag,0) = 0) order by s.StopReasonLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 9), 'query', 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.* , case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3) and (isnull(WastReas.deletedflag,0) = 0) and (WastReas.WasteReasonLink > 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 10), 'query', 
        'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*, case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3) and (isnull(WastReas.deletedflag,0) = 0) and (isnull(WastReas.DataStr2301,0) = 0) and (WastReas.WasteReasonLink > 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 11), 'query', 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*, case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (1) and (isnull(WastReas.deletedflag,0) = 0) and (WastReas.WasteReasonLink > 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 12), 'query', 
        'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*, case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (1) and (isnull(WastReas.deletedflag,0) = 0) and (isnull(WastReas.DataStr2301,0) = 0) and (WastReas.WasteReasonLink > 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 13), 'query', 'select Distinct OrderID, Plant.PlantID from Orders with (nolock) 
        join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
        join plant with (nolock) on orders.PlantLink = plant.PlantLink
        where Orders.trackingstatus < 70 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (4, 5, 6)  
        and (operation.CombinationLink = -1) 
        order by Orders.OrderID', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'query', 'select distinct transactionlink, dataint2, Orders.OrderLink, Orders.OrderID, Plant.PlantID from transact with (nolock)  
        join orders with (nolock) on transact.DataInt2 = Orders.OrderLink
        join operation with (nolock) on Orders.Orderlink = Operation.OrderLink
        join plant with (nolock) on orders.PlantLink = plant.PlantLink
        where transact.transactiontype = 300 and Orders.trackingstatus < 70 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (4, 5, 6)  
        and (operation.CombinationLink = -1) order by Orders.OrderID', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 15), 'query', 'select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId, opcode.ReportCategoryID, opcode.* from opcode  with (nolock) join plant with (nolock) on opcode.PlantLink = plant.PlantLink where (OpcodeLink > 0) order by Opcode.OpcodeLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 16), 'query', 
        'select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId, opcode.ReportCategoryID, opcode.* from opcode with (nolock) join plant with (nolock) on opcode.PlantLink = plant.PlantLink where (isnull(opcode.DataInt2301,0) = 0) and (OpcodeLink > 0) order by Opcode.OpcodeLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 17), 'query',
        'select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
        Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
        cross join Plant with (nolock) 
        where (customer.CustomerLink > 0) and (customer.BillToLink is null) and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
        order by customer.CustomerLink',
        NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 18), 'query', 
        'select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
        Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock) 
        cross join Plant with (nolock) 
        where (customer.CustomerLink > 0) and (customer.BillToLink is null) and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
        order by customer.CustomerLink',
        NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 19), 'query', 
        'select Orders.LateProductionDateTime as DueDateTime,
        Operation.DataDT2301 as StartSetupDateTime,
        Operation.DataDT2302 as StartRunDateTime,
        Operation.DataDT2303 as EndRunDateTime,
        (Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + 
        CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
        ''01'' as SchSystemConfig,
        Machine.MachineID as SchWorkCenter,
        Machine.MachineID as SchCostCenter,
        Orders.OrderID as SchJobID,
        Orders.OrderLink as SchFormID,
        (Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + 
        CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID,
        Operation.*
        from machine with (nolock) 
        join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
        join orders with (nolock) on Orders.OrderLink = Operation.orderlink
        join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
        where machine.AreaLink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and
        Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
        order by opmachinelink, oplineupindex',
        NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 20), 'query', 
        'select Orders.LateProductionDateTime as DueDateTime,
        Operation.DataDT2301 as StartSetupDateTime,
        Operation.DataDT2302 as StartRunDateTime,
        Operation.DataDT2303 as EndRunDateTime,
        (Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + 
        CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
        ''01'' as SchSystemConfig,
        Machine.MachineID as SchWorkCenter,
        Machine.MachineID as SchCostCenter,
        Orders.OrderID as SchJobID,
        Orders.OrderLink as SchFormID,
        (Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + 
        CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID,
        Operation.*
        from machine with (nolock) 
        join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
        join orders with (nolock) on Orders.OrderLink = Operation.orderlink
        join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
        where machine.AreaLink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and
        Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
        order by opmachinelink, oplineupindex',
        NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 21), 'query', 'SELECT ShiftID, case when ISNULL(AreaShft.DeletedFlag,0) = 0 then 1 else 0 end as isActive, plant.PlantID, CAST(Min(AreaShft.StartDateTime) as time) as StartDate, CAST(Min(AreaShft.EndDateTime) as time) as EndDate FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') Group By AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID order by Areashft.ShiftID',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 22), 'query', 
        'SELECT ShiftID, case when ISNULL(AreaShft.DeletedFlag,0) = 0 then 1 else 0 end as isActive, plant.PlantID, CAST(Min(AreaShft.StartDateTime) as time) as StartDate, CAST(Min(AreaShft.EndDateTime) as time) as EndDate FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') Group By AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID order by Areashft.ShiftID',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 23), 'query', 'SELECT CrewID, case when ISNULL(Areashft.Deletedflag,0) = 0 then 1 else 0 end as isActive , plant.PlantID FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') Group By AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID order by Areashft.CrewID',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 24), 'query', 
        'SELECT CrewID, case when ISNULL(Areashft.Deletedflag,0) = 0 then 1 else 0 end as isActive , plant.PlantID FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') Group By AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID order by Areashft.CrewID',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 25), 'query', 'select Areashft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc, Areashft.ShiftID, Areashft.CrewID, ''Shift Cycle Detail'' as ShiftDetailDesc, Areashft.StartDateTime, Areashft.EndDateTime, CrewSize, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive, Areashft.* from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join Plant with (nolock) on Plant.PlantLink = Machine.PlantLink where Machine.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and (Areashft.EndDateTime > SYSDATETIME()) order by Areashft.ShiftLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 26), 'query', 
        'select AreaShft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc, Areashft.ShiftID, Areashft.CrewID, ''Shift Cycle Detail'' as ShiftDetailDesc, Areashft.StartDateTime, Areashft.EndDateTime, CrewSize, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive, Areashft.* from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join Plant with (nolock) on Plant.PlantLink = Machine.PlantLink where Machine.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and (AreaShft.StartDateTime >= CAST(CAST(SYSDATETIME() AS date) AS datetime)) and (AreaShft.StartDateTime <= CONVERT(datetime, DATEDIFF(DAY, -3, SYSDATETIME()))) order by Areashft.ShiftLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 27), 'query', 
        'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock) where TransactionType = 206 order by TransactionLink',
        NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 28), 'query', 'WITH OperationCTE AS (
        select 
            operation.operationlink CommittedOperationLink, 
            operation.operationno CommittedOperationNo, 
            operation.orderlink, 
            operation.opmachinelink, 
            operation.OPState,
            (
                select top 1 PrevOp.operationno 
                from operation PrevOp with (nolock) 
                where PrevOp.orderlink = operation.orderlink 
                and PrevOp.operationno < operation.operationno 
                order by PrevOp.operationno desc
            ) as PreviousOperationNo,
            (
                select top 1 PrevOp.operationlink 
                from operation PrevOp with (nolock) 
                where PrevOp.orderlink = operation.orderlink 
                and PrevOp.operationno < operation.operationno 
                order by PrevOp.operationno desc
            ) as PreviousOperationLink
        from operation with (nolock) 
        where operation.opstate between 20 and 50 
        and operation.opmachinelink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%''))
SELECT 
	ld.LoadtagIdx,ld.TagNumber, o.OrderID, o.PartID, o.ControllerOrderID, o.SpecID, p.PlantId,
    ld.OperationNo, o.SpecID as Description,
    CASE 
        WHEN m1.machineid IS NOT NULL THEN m1.machineid 
        ELSE m2.machineid 
    END AS MachineId,
    ld.SheetsPerLoad,
	IIF ((cte.PreviousOperationNo < 20 or cte.PreviousOperationNo is null) , ControllerOrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_10_Sheets'', 
	ControllerOrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_'' + CAST(cte.PreviousOperationNo AS varchar) + ''_'' + CASE 
        WHEN m1.machineid IS NOT NULL THEN m1.machineid 
        ELSE m2.machineid END) as ItemPrimaryID,	
    cte.CommittedOperationLink, 
    cte.CommittedOperationNo, 
    cte.orderlink, 
    cte.opmachinelink, 
    cte.OPState, 
    cte.PreviousOperationNo, 
    cte.PreviousOperationLink,
	ls.stationidx,
	ls.Status
FROM OperationCTE cte
JOIN loadtag_data ld with (nolock) ON ld.loadtagidx = cte.orderlink
JOIN orders o with (nolock) ON o.orderlink = ld.loadtagidx
JOIN loadtag_station ls with (nolock) ON ls.stationidx = ld.stationidx
left join plant p with (nolock) on p.plantlink = o.plantlink
LEFT JOIN machine m1 with (nolock) ON m1.arealink = ls.MachineLink
LEFT JOIN machine m2 with (nolock) ON m2.arealink = cte.opmachinelink
WHERE 
    (
        ((cte.PreviousOperationNo >= 20 AND ld.operationno = cte.PreviousOperationNo)
        OR 
        (cte.PreviousOperationNo < 20 OR cte.PreviousOperationNo IS NULL AND ld.operationno < 20))
		and (ls.Status in (10, 15, 35, 75))
    )
order by ld.LoadtagIdx', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 29), 'query', 'WITH InventoryBalance AS (select o.OrderID, 
o.PartID, o.ControllerOrderID, o.SpecID, p.PlantId, m.MachineID, dataint1 TagNumber, dataint2 OrderLink, 
dataint3 ProducedByOperationNo, DataInt5 SheetsPerLoad, DataInt8 LocationType, ls.StationName, operation.operationno, t.transactionlink,
ActiveMachines.Setting, (row_number() over (partition by t.transactionlink order by t.transactionlink)) as SeqNumber
from transact t with (nolock) 
left join orders o with (nolock) on o.orderlink = t.dataint2
left join operation with (nolock) on o.orderlink = operation.OrderLink and operation.OPLineupItemID = o.ControllerOrderID and operation.operationNo > t.dataint3
left join plant p with (nolock) on p.plantlink = o.plantlink
left join loadtag_station ls with (nolock) on ls.stationidx = t.dataint7
left join machine m with (nolock) on m.arealink = ls.machinelink
left join (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') as ActiveMachines 
on operation.OPMachineLink = ActiveMachines.Setting
where transactiontype in (250, 251) and t.DataInt8 in (10, 15, 35, 75))
SELECT Transactionlink, TagNumber, OrderID, PartID, ControllerOrderID, SpecID, PlantId, MachineID, OrderLink, ProducedByOperationNo, 
SheetsPerLoad, LocationType, StationName, operationno, Setting, SpecID as Description,
IIF ((ProducedByOperationNo < 20) , ControllerOrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_10_Sheets'', 
ControllerOrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_'' + CAST(ProducedByOperationNo AS varchar) + ''_'' + MachineID) as ItemPrimaryID
FROM InventoryBalance
WHERE SeqNumber = 1 and Setting is not null
order by transactionlink', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 30), 'query', 
'select ''S'' + cast(areashft.ShiftLink as varchar) as PrimaryID, ''Down Shift'' as Description, Areashft.StartDateTime, Areashft.EndDateTime, 
Machine.MachineID, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive , Areashft.* 
from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink where Areashft.EndDateTime > SYSDATETIME() and Areashft.ActiveShift = 0 
Order by Areashft.ShiftLink',
                NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 31), 'query', 
    'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock) where TransactionType = 206 order by TransactionLink',
                NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 32), 'query', 
'select ''D'' + cast(machdown.StopPeriodLink as varchar) as PrimaryID, stopreas.codedesc as Description, 
 machdown.PeriodStartDateTime as StartDateTime, machdown.PeriodEndDateTime as EndDateTime, machine.MachineID, 
 machdown.*, case when ISNULL(machdown.deletedflag,0) = 0 then 1 else 0 end as isActive from machdown with (nolock) 
 join machine with (nolock) on machine.arealink = machdown.arealink join stopreas with (nolock) on stopreas.stopreasonlink = machdown.stopreasonlink 
 where machdown.arealink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') 
 and periodenddatetime > SYSDATETIME() and scheduleddown = 1 Order by machdown.StopPeriodLink',
                NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 33), 'query', 
    'select ''D'' + cast(machdown.StopPeriodLink as varchar) as PrimaryID, stopreas.codedesc as Description, 
    machdown.PeriodStartDateTime as StartDateTime, machdown.PeriodEndDateTime as EndDateTime, machine.MachineID, machdown.*, 
    case when ISNULL(machdown.deletedflag,0) = 0 then 1 else 0 end as isActive 
    from machdown with (nolock) join machine with (nolock) on machine.arealink = machdown.arealink join stopreas with (nolock) on stopreas.stopreasonlink = machdown.stopreasonlink 
    where machdown.arealink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') 
    and (machdown.periodstartdatetime >= CAST(CAST(SYSDATETIME() AS date) AS datetime)) 
    and (machdown.periodstartdatetime <= CONVERT(datetime, DATEDIFF(DAY, -3, SYSDATETIME()))) and scheduleddown = 1 Order by machdown.StopPeriodLink',
                NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 34), 'query', 
    'select Transactionlink, Dataint1 from transact with (nolock) where transactiontype in (200, 201, 203, 204, 205, 209) order by transactionlink', 
    NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 35), 'query', 
    'select * from supplier with (nolock)      
     where (supplierLink > 0) and (isnull(deletedflag,0) = 0) 
     order by SupplierLink',
                NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 36), 'query', 
    'select * from supplier with (nolock)      
     where (supplierLink > 0) and (isnull(DataInt2305, 0) = 0) 
     order by supplierLink',
                NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 37), 
     'query', 
     'select * from Invoice with (nolock) where HostTransferFlag = 0 and (MarkAsVoid = 0 OR MarkAsVoid IS NULL) AND BilledFlag = 1 order by InvoiceLink ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

    ((SELECT id FROM @temp_new_listener WHERE rownum = 38), 
     'query', 
     'select * from Invoice with (nolock) where HostTransferFlag = 128 and (MarkAsVoid = 0 OR MarkAsVoid IS NULL) AND BilledFlag = 1 order by InvoiceLink ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 39), 
     'query', 
     'SELECT 
    t.TransactionLink,
    t.TransactionType,
    t.EventDateTime,
    t.DataInt1,
    t.DataInt9,
    t.DataInt7,
    t.DataInt6,
    t.DataStr4
FROM transact t with (nolock)
WHERE 
    t.TransactionType IN (250, 251, 252, 253, 255) ORDER BY t.TransactionLink ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

    ((SELECT id FROM @temp_new_listener WHERE rownum = 40), 
     'query', 
     'SELECT 
    t.TransactionLink,
    t.TransactionType,
    t.EventDateTime,
    t.DataInt1,
    t.DataInt9,
    t.DataInt7,
    t.DataInt6,
    t.DataStr4
FROM transact t with (nolock)
WHERE 
    t.TransactionType IN (250, 251, 252, 253, 255)
    AND t.TransactionLink > {CorrSuiteIntg;ExportFinishedGoods} 
ORDER BY t.TransactionLink  ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 41), 
     'query', 
     'SELECT * FROM sales with (nolock) order by SalesLink ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

((SELECT id FROM @temp_new_listener WHERE rownum = 42), 
     'query', 
     'SELECT * FROM sales with (nolock) WHERE DataInt2305 = 0 order by SalesLink',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

((SELECT id FROM @temp_new_listener WHERE rownum = 43), 
     'query', 
     'SELECT DISTINCT pr.ProductLink
FROM ProductRevision pr WITH (NOLOCK)
JOIN DeliverySpec ds WITH (NOLOCK) ON ds.ProductRevisionLink = pr.ProductRevisionLink
JOIN Estimate es WITH (NOLOCK) ON es.DeliverySpecLink = ds.DeliverySpecLink
AND es.Status = 3 order by pr.ProductLink ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),     


((SELECT id FROM @temp_new_listener WHERE rownum = 44), 
     'query', 
     'SELECT DISTINCT pr.ProductLink
FROM ProductRevision pr WITH (NOLOCK)
JOIN DeliverySpec ds WITH (NOLOCK) ON ds.ProductRevisionLink = pr.ProductRevisionLink
JOIN Estimate es WITH (NOLOCK) ON es.DeliverySpecLink = ds.DeliverySpecLink
AND es.Status = 3 and (isnull(es.DataInt2303, 0) = 0) order by pr.ProductLink ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

((SELECT id FROM @temp_new_listener WHERE rownum = 45), 
     'query', 
     'SELECT DISTINCT o.OrderLink, tr.DataInt2, tr.TransactionLink
FROM transact tr WITH (NOLOCK)
JOIN Orders o WITH (NOLOCK) ON o.OrderLink = tr.DataInt2 where o.pbsordertype in (1, 3)  order by tr.TransactionLink ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),     

((SELECT id FROM @temp_new_listener WHERE rownum = 46), 
     'query', 
     'SELECT DISTINCT o.OrderLink, tr.DataInt2, tr.TransactionLink
FROM transact tr WITH (NOLOCK)
JOIN Orders o WITH (NOLOCK) ON o.OrderLink = tr.DataInt2 where o.pbsordertype in (1, 3) AND tr.TransactionLink > {CorrSuiteIntg;ExportProductionOrder}  order by tr.TransactionLink ',
     NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME());     

-- 4. Insert into event_targets using the captured IDs
INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
VALUES
    ((SELECT id FROM @temp_new_listener WHERE rownum = 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'BOD', 'corr.export.plants'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 2), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'BOD', 'corr.export.plants'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 3), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-11 14:30:11.411595', '2025-03-11 14:30:11.411595', 'BOD', 'corr.export.machines'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 4), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-11 14:31:05.014097', '2025-03-11 14:31:05.014097', 'BOD', 'corr.export.machines'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 5), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-17 11:05:06.968902', '2025-03-17 11:05:06.968902', 'BOD', 'corr.export.users'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 6), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-17 11:05:06.968902', '2025-03-17 11:05:06.968902', 'BOD', 'corr.export.users'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 7), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.downidlereason'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 8), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.downidlereason'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 9), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.setuprunwastecode'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 10), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.setuprunwastecode'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 11), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.damagecode'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 12), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.damagecode'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 13), 'AC4D', 'eflow', '{"topic": "BOD.DMI", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.orders'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'AC4D', 'eflow', '{"topic": "BOD.DMI", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.orders'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 15), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.opcode'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 16), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.opcode'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 17), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessCustomerPartyMaster.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.customer'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 17), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.customer'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 18), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessCustomerPartyMaster.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.customer'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 18), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.customer'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 19), 'AC4D', 'eflow', '{"topic": "BOD.DMI.NotifySchedule.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.schedule'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 20), 'AC4D', 'eflow', '{"topic": "BOD.DMI.NotifySchedule.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.schedule'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 21), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.plantshift'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 22), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.plantshift'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 23), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.crewusers'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 24), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.crewusers'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 25), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.machineshift'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 26), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.machineshift'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 27), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.machineshift'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 28), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessInventoryBalance.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.invbal'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 29), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessInventoryBalance.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.invbal'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 30), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessMaintenanceOrder.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.downshift'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 31), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessMaintenanceOrder.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.downshift'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 32), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessMaintenanceOrder.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.downtime'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 33), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessMaintenanceOrder.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.downtime'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 34), 'AC4D', 'eflow', '{"topic": "BOD.DMI.NotifySchedule.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.schedulechange'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 35), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.supplier'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 36), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.supplier'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 37), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.create.invoice'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 38), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.create.invoice'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 39), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.create.finishedgoods'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 40), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.create.finishedgoods'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 41), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.create.salesorder'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 42), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.create.salesorder'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 43), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.itemspec'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 44), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.itemspec'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 45), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.productionorder'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 46), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.productionorder')
    
;

INSERT INTO event_listener_query
    (event_listener_id, name, query, description, cdate, mdate)
VALUES
    ((SELECT id FROM @temp_new_listener WHERE rownum = 13),
     'order',
     'WITH CTE AS (
         SELECT 
             Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID,
             ROW_NUMBER() OVER (PARTITION BY Orders.OrderID ORDER BY Operation.OperationNo) AS SeqNumber,
             (Orders.OrderID + ''_'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''-'' + CAST(Operation.OperationNo AS VARCHAR) + ''-'' + CAST(Operation.SplitNumber AS VARCHAR)) AS opPrimaryID
         FROM Orders with (nolock) 
         JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
         WHERE Orders.OrderID IN (parameterPlaceholders)
     )
     SELECT 
         Orders.OrderID AS HdrPrimaryID,
         Orders.OrderLink AS LinePrimaryID,
         Orders.OrderID + ''_'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + Machine.MachineID + ''-'' + CAST(Operation.SplitNumber AS VARCHAR) AS CompPrimaryID,
         CTE.opPrimaryID AS OpPrimaryID,
         Orders.SpecID AS HdrDecription,
         Orders.OrderID AS HdrPrimaryID,
         CustID AS HdrCustomerID,
         Orders.CustPO AS HdrCustPO,
         ''Committed'' AS HdrStatus,
         Orders.OrderID AS OrderID,
         plant.PlantID AS PlantId,
         plant.PlantID AS HdrPlantID,
         Orders.OrderID AS HdrJobID,
         Orders.CustPO + ''-'' + Orders.SpecID AS LineDescription,
         Orders.LateProductionDateTime AS LineDueDateTime,
         Orders.TotalItemsRequired AS LineQty,
         Orders.OrderLink AS LinePrimaryID,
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
         (ROW_NUMBER() OVER (PARTITION BY Orders.OrderID ORDER BY Operation.OperationNo) + 1) AS CompPackPrimaryID,
         (Operation.FPiecesPlannedIn * Operation.NumberOut) AS CompQuantity,
         Operation.NumberOut AS CompManNumberOut,
         FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID ORDER BY Orders.OrderLink, operation.OperationNo))) AS CompRouteRefQty,
         LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID ORDER BY Orders.OrderLink, operation.OperationNo) AS CompTooperation,
         Orders.OrderID + ''_'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + Machine.MachineID + ''-'' + CAST(Operation.SplitNumber AS VARCHAR) AS CompPrimaryID,
         CTE.opPrimaryID AS CompFromoperation,
         IIF((CTE.SeqNumber = (MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID ORDER BY CTE.OrderLink, CTE.OperationNo ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))), Orders.OrderLink, NULL) AS CompOrderLine,
         IIF((CTE.SeqNumber = (MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID ORDER BY CTE.OrderLink, CTE.OperationNo))), Orders.ControllerOrderID + ''_10_Sheets'', NULL) AS OpBOMReference,
         Operation.FItemWidthIn AS OpDimWidth,
         Operation.FItemLengthIn AS OpDimLength,
         Grade.BoardCaliper AS OpDimHeight,
         Orders.WeightPerPiece AS OpDimNetWeight,
         Orders.OrderLink AS OpDistOrderLine,
         Orders.LateProductionDateTime AS OpDueDatetime,
         Orders.EarlyProductionDateTime AS OpEarliestDateTime,
         Operation.NumberOut AS OpPressWorkNumberOut,
         Operation.FPiecesPlannedIn * Operation.NumberOut AS OpQuantity,
         FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID ORDER BY Orders.OrderLink, operation.OperationNo))) AS OpRouteRefQty,
         LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID ORDER BY Orders.OrderLink, operation.OperationNo) AS OpRouteTooperation,
         ''PT'' + CAST(((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) * 60) AS VARCHAR) + ''S'' AS OpRunTimeDuration,
         ''PT'' + CAST((Operation.FProjectedSetupDuration * 60) AS VARCHAR) + ''S'' AS OpSetupTimeDuration,
         CTE.opPrimaryID AS OpPrimaryID,
         Machine.MachineID AS OpSystemConfigID,
         Machine.MachineID AS OpWorkCenterID,
         Machine.MachineID AS OpCostCenterID,
         Orders.OrderID AS OpJobID,
         Orders.SpecID AS OpFormID,
         plant.PlantID AS OpFacilityID,
         ''01'' AS OpCostCenterConfig,
         CTE.SeqNumber,
         MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID ORDER BY CTE.OrderLink, CTE.OperationNo) AS MinSeqNumber,
         MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID ORDER BY CTE.OrderLink, CTE.OperationNo ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS MaxSeqNumber
     FROM Orders with (nolock) 
     JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
     JOIN CTE ON Orders.OrderLink = CTE.OrderLink AND operation.OperationLink = CTE.OperationLink
     JOIN grade with (nolock) ON Orders.GradeLink = grade.GradeLink
     JOIN machine with (nolock) ON operation.OPMachineLink = machine.AreaLink
     JOIN plant with (nolock) ON orders.PlantLink = plant.PlantLink
     JOIN spec with (nolock) ON orders.SpecLink = spec.SpecLink
     JOIN Customer with (nolock) ON orders.ShipCustomerLink = customer.CustomerLink
     WHERE Orders.OrderID IN (parameterPlaceholders)
     ORDER BY Orders.OrderLink, operation.OperationNo',
     'Export of Production Orders',
     SYSDATETIME(),
     SYSDATETIME()
    ),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 13), 'item', 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID,
 (row_number() over (partition by Orders.OrderID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 where Orders.OrderID in (parameterPlaceholders) 
)
select 
Orders.OrderID + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID as ItemPrimaryID,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo))) , 
Orders.ControllerOrderID + ''_10_Sheets'', 
null) as OpBOMReference,
Operation.FItemWidthIn as ItemDimWidth,
Operation.FItemLengthIn as ItemDimLength,
Grade.BoardCaliper as ItemDimHeight,
Orders.WeightPerPiece as ItemDimNetWeight,
''Kgs'' as ItemBaseUOMCode,
plant.PlantID as PlantId,
Orders.OrderID as OrderID,
CTE.SeqNumber,
Min(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders) 
order by Orders.OrderLink,operation.OperationNo', 'Export of Item Master', SYSDATETIME(), SYSDATETIME()),

((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'order', 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID,
 (row_number() over (partition by Orders.OrderID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 where Orders.OrderID in (parameterPlaceholders) 
)
select 
Orders.OrderID as HdrPrimaryID,
Orders.OrderLink as LinePrimaryID,
Orders.OrderID + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID + ''-'' + CAST(Operation.SplitNumber AS varchar)  as CompPrimaryID,
CTE.opPrimaryID as OpPrimaryID,
Orders.SpecID as HdrDecription,
Orders.OrderID as HdrPrimaryID,
CustID as HdrCustomerID,
Orders.CustPO as HdrCustPO,
''Committed'' as HdrStatus,
plant.PlantID as PlantId,
Orders.OrderID as OrderID,
plant.PlantID as HdrPlantID,
Orders.OrderID as HdrJobID,
Orders.CustPO + ''-'' + Orders.SpecID as LineDescription,
Orders.LateProductionDateTime as LineDueDateTime,
Orders.TotalItemsRequired as LineQty,
Orders.OrderLink as LinePrimaryID,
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
(row_number() over (partition by Orders.OrderID order by Operation.OperationNo) + 1) as CompPackPrimaryID,
(Operation.FPiecesPlannedIn * Operation.NumberOut) as CompQuantity,
Operation.NumberOut as CompManNumberOut,
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID order by Orders.OrderLink,operation.OperationNo))) as CompRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID order by Orders.OrderLink,operation.OperationNo) as CompTooperation,
Orders.OrderID + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID + ''-'' + CAST(Operation.SplitNumber AS varchar) as CompPrimaryID,
CTE.opPrimaryID as CompFromoperation,
IIF ((CTE.SeqNumber  = (Max(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo 
RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))) , 
Orders.OrderLink, 
null) as CompOrderLine,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo))) , 
Orders.ControllerOrderID + ''_10_Sheets'', 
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID order by Orders.OrderLink,operation.OperationNo))) as OpRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID order by Orders.OrderLink,operation.OperationNo) as OpRouteTooperation,
''PT''+CAST(((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) * 60) AS VarChar)+''S'' as OpRunTimeDuration,
''PT''+CAST((Operation.FProjectedSetupDuration * 60) AS VarChar)+''S'' as OpSetupTimeDuration,
CTE.opPrimaryID as OpPrimaryID,
Machine.MachineID as OpSystemConfigID,
Machine.MachineID as OpWorkCenterID,
Machine.MachineID as OpCostCenterID,
Orders.OrderID as OpJobID,
Orders.SpecID as OpFormID,
plant.PlantID as OpFacilityID,
''01'' as OpCostCenterConfig,
CTE.SeqNumber,
Min(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders)
order by Orders.OrderLink,operation.OperationNo', 'Export of Production Orders', SYSDATETIME(), SYSDATETIME()),

((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'item', 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID,
 (row_number() over (partition by Orders.OrderID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 where Orders.OrderID in (parameterPlaceholders) 
)
select 
Orders.OrderID + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID as ItemPrimaryID,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo))) , 
Orders.ControllerOrderID + ''_10_Sheets'', 
null) as OpBOMReference,
Operation.FItemWidthIn as ItemDimWidth,
Operation.FItemLengthIn as ItemDimLength,
Grade.BoardCaliper as ItemDimHeight,
Orders.WeightPerPiece as ItemDimNetWeight,
''Kgs'' as ItemBaseUOMCode,
plant.PlantID as PlantId,
Orders.OrderID as OrderID,
CTE.SeqNumber,
Min(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders) 
order by Orders.OrderLink,operation.OperationNo', 'Export of Item Master', SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 27), 'machineshiftadjustment',
    'select AreaShft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc, areashft.shiftid, areashft.crewid, ''Shift Cycle Detail'' as shiftdetaildesc, areashft.startdatetime, areashft.enddatetime, crewsize, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive, areashft.* from areashft with (nolock) join machine with (nolock) on machine.arealink = areashft.arealink join plant with (nolock) on Plant.plantlink = machine.plantlink where machine.AreaLink in (parameterPlaceholders) and (areashft.StartDateTime >= CAST(CAST(SYSDATETIME() AS date) AS datetime)) and (areashft.StartDateTime <= CONVERT(datetime, DATEDIFF(DAY, -3, SYSDATETIME()))) order by Areashft.ShiftLink',
    'Export of Machine Shift Adjustments', SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 31), 'downshift',
    'select ''S'' + cast(Areashft.ShiftLink as varchar) as PrimaryID, ''Down Shift'' as Description, Areashft.StartDateTime, Areashft.EndDateTime, Machine.MachineID, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive , Areashft.* from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink where Areashft.EndDateTime > getdate() and Areashft.ActiveShift = 0 and Machine.AreaLink in (parameterPlaceholders) Order by Areashft.ShiftLink',
    'Export of DownShifts', SYSDATETIME(), SYSDATETIME()),
((SELECT id FROM @temp_new_listener WHERE rownum = 34), 'schedulechange', 'select Orders.LateProductionDateTime as DueDateTime,
Operation.DataDT2301 as StartSetupDateTime,
Operation.DataDT2302 as StartRunDateTime,
Operation.DataDT2303 as EndRunDateTime,
(Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + 
 CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
Orders.OrderLink as SchFormID,
(Orders.OrderID + ''_'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''-'' + 
 CAST(Operation.OperationNo AS varchar) + ''-'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID,
 Operation.*
from machine with (nolock) 
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
where machine.AreaLink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex', 'Export of Schedule Changes', SYSDATETIME(), SYSDATETIME());

INSERT INTO event_targets (
    event_listener_id,
    destination,
    type,
    attributes,
    cdate,
    mdate,
    format,
    eventclass
)
SELECT
    id,
    destination,
    'INTEG',
    '{}',
    SYSDATETIME(),
    SYSDATETIME(),
    'JSON',
    'corr.update.customer'
FROM (
    SELECT id, 'Bulksync Export' AS destination FROM event_listener WHERE entity_name = 'Customer' AND destination = 'Bulksync Export'
    UNION ALL
    SELECT id, 'Realtime Export' AS destination FROM event_listener WHERE entity_name = 'Customer' AND destination = 'Realtime Export'
) listeners;

-- 2. Insert into import_event_listener and import_event_handler for Invoice Acknowledge


DECLARE @new_import_event_listener_id TABLE(id INT);
INSERT INTO import_event_listener (
    name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate
) OUTPUT INSERTED.id INTO @new_import_event_listener_id
VALUES (
    'Invoice',
    'Acknowledge Invoice',
    'JSON.CBSINTEG.AcknowledgeInvoice.1',
    1, 1, 'InitialSeed', '#00DD00', SYSDATETIME(), SYSDATETIME()
);

DECLARE @listener_id INT;

SELECT @listener_id = id FROM @new_import_event_listener_id;
INSERT INTO import_event_handler (
    import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate
)
VALUES (
    @listener_id,
    'acknowledge',
    LOWER('Invoice'),
    'eflow',
    'AcknowledgeInvoice',
    'JSON.CBSINTEG.AcknowledgeInvoice.1',
    SYSDATETIME(),
    SYSDATETIME()
);

DECLARE @new_import_event_listener_id2 TABLE (id INT);
INSERT INTO import_event_listener (
    name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate
) OUTPUT INSERTED.id INTO @new_import_event_listener_id2
VALUES (
    'SalesOrder',
    'Release Held SalesOrder',
    'JSON.CBSINTEG.ERPReleaseSalesOrder.1',
    0, 1, 'InitialSeed', '#00DD00', SYSDATETIME(), SYSDATETIME()
);

DECLARE @listener2_id INT;

SELECT @listener2_id = id FROM @new_import_event_listener_id2;

INSERT INTO import_event_handler (
    import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate
)
VALUES (
    @listener2_id,
    'update',
    LOWER('SalesOrder'),
    'eflow',
    'Release Held SalesOrder',
    'JSON.CBSINTEG.ERPReleaseSalesOrder.1',
    SYSDATETIME(),
    SYSDATETIME()
);

-- -------------------------------------------------------------
-- Import Seeder (MSSQL) 
-- ------------------------------------------------------------

-- Declare a table variable to capture inserted IDs and their order
DECLARE @NewListeners TABLE (
    rownum INT IDENTITY(1,1) PRIMARY KEY,
    id INT
);

-- Insert into import_event_listener and capture inserted IDs
INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
OUTPUT INSERTED.id INTO @NewListeners(id)
VALUES
    ('ItemReceipts', 'Import of material(Pallet) creation', '*.MIS.ProcessReceiveItem.*', 0, 1, 'InitialSeed', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('MaterialTransaction', 'Import of Material Transaction', '*.MIS.ProcessMaterialTransactionCommand.*', 0, 1, 'InitialSeed', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('MachineProgress', 'Import of Machine Progress', '*.MIS.ProcessMachineProgressCommand.*', 0, 1, 'InitialSeed', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('MachineTransaction', 'Import of Machine Transaction', '*.MIS.ProcessMachineTransactionCommand.*', 0, 1, 'InitialSeed', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('AcknowledgeField', 'Acknowledgement of fields export', '*.MIS.AcknowledgeField.*', 1, 1, 'Acknowledgement', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('AcknowledgeCustomer', 'Acknowledgement of customer export', '*.MIS.AcknowledgeCustomerPartyMaster.*', 1, 1, 'Acknowledgement', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('AcknowledgeProductionOrder', 'Acknowledgement of production order export', '*.MIS.AcknowledgeProductionOrder.*', 1, 1, 'Acknowledgement', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('AcknowledgeItemMaster', 'Acknowledgement of item master export', '*.MIS.AcknowledgeItemMaster.*', 1, 1, 'Acknowledgement', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('AcknowledgeDownShiftTime', 'Acknowledgement of down shift/down time export', '*.MIS.AcknowledgeMaintenanceOrder.*', 1, 1, 'Acknowledgement', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('AcknowledgeInventory', 'Acknowledgement of inventory balance export', '*.MIS.AcknowledgeInventoryBalance.*', 1, 1, 'Acknowledgement', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('AcknowledgeSchedule', 'Acknowledgement of schedule export', '*.MIS.NotifyAcknowledgeSchedule.*', 1, 1, 'Acknowledgement', '#00DD00', SYSDATETIME(), SYSDATETIME()),
    ('RequestProductionOrder', 'Request of ProductionOrder', '*.MIS.RequestProductionOrder.*', 0, 1, 'InitialSeed', '#00DD00', SYSDATETIME(), SYSDATETIME());

-- Insert into import_event_handler using the captured IDs and their order
INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
VALUES
    ((SELECT id FROM @NewListeners WHERE rownum = 1), 'CreateOrUpdate', 'ItemReceipts', 'eflow', 'Import of material(Pallet) creation', '*.MIS.ProcessReceiveItem.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 2), 'CreateOrUpdate', 'MaterialTransaction', 'eflow', 'Import of Material Transaction', '*.MIS.ProcessMaterialTransactionCommand.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 3), 'CreateOrUpdate', 'MachineProgress', 'eflow', 'Import of Machine Progress', '*.MIS.ProcessMachineProgressCommand.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 4), 'CreateOrUpdate', 'MachineTransaction', 'eflow', 'Import of Machine Transaction', '*.MIS.ProcessMachineTransactionCommand.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 5), 'Acknowledge', 'Field', 'eflow', 'Acknowledgement of fields export', '*.MIS.AcknowledgeField.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 6), 'Acknowledge', 'Customer', 'eflow', 'Acknowledgement of customer export', '*.MIS.AcknowledgeCustomerPartyMaster.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 7), 'Acknowledge', 'Order', 'eflow', 'Acknowledgement of production order export', '*.MIS.AcknowledgeProductionOrder.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 8), 'Acknowledge', 'ItemMaster', 'eflow', 'Acknowledgement of item master export', '*.MIS.AcknowledgeItemMaster.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 9), 'Acknowledge', 'Downshift', 'eflow', 'Acknowledgement of down shift/down time export', '*.MIS.AcknowledgeMaintenanceOrder.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 10), 'Acknowledge', 'Inventorybalance', 'eflow', 'Acknowledgement of inventory balance export', '*.MIS.AcknowledgeInventoryBalance.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 11), 'Acknowledge', 'Schedule', 'eflow', 'Acknowledgement of schedule export', '*.MIS.NotifyAcknowledgeSchedule.*', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @NewListeners WHERE rownum = 12), 'Request', 'ProductionOrder', 'eflow', 'Request of ProductionOrder', '*.MIS.RequestProductionOrder.*', SYSDATETIME(), SYSDATETIME());


DECLARE @BaseData TABLE (
    name NVARCHAR(100),
    description NVARCHAR(255),
    topic_name NVARCHAR(255)
);

INSERT INTO @BaseData (name, description, topic_name)
VALUES
    ('Supplier', 'Import Supplier', 'JSON.CBSINTEG.UpdateSupplier.1'),
    ('Customer', 'Import Customer', 'JSON.CBSINTEG.UpdateCustomer.1');

-- Step 2: Insert into import_event_listener and capture inserted IDs and names
DECLARE @InsertedListeners TABLE (
    id INT,
    name NVARCHAR(100)
);

INSERT INTO import_event_listener (
    name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate
)
OUTPUT INSERTED.id, INSERTED.name INTO @InsertedListeners(id, name)
SELECT
    name,
    description,
    topic_name,
    0, -- FALSE
    1, -- TRUE
    'InitialSeed',
    '#00DD00',
    SYSDATETIME(),
    SYSDATETIME()
FROM @BaseData;

-- Step 3: Insert into import_event_handler using the captured IDs and names
INSERT INTO import_event_handler (
    import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate
)
SELECT
    id,
    'update',
    LOWER(name),
    'eflow',
    'Import ' + name,
    CASE
        WHEN name = 'Supplier' THEN 'JSON.CBSINTEG.UpdateSupplier.1'
        WHEN name = 'Customer' THEN 'JSON.CBSINTEG.UpdateCustomer.1'
    END,
    SYSDATETIME(),
    SYSDATETIME()
FROM @InsertedListeners;

-- -------------------------------------------------------------
-- Update Data (MSSQL)
-- -------------------------------------------------------------

UPDATE event_listener_query SET query = 
'WITH CTE AS (
    SELECT 
        Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
        ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) AS SeqNumber,
        (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(Orders.SplitNumber AS VARCHAR) + ''-'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + CAST(Operation.SplitNumber AS VARCHAR)) AS opPrimaryID
    FROM Orders with (nolock) 
    JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
    WHERE Orders.OrderID IN (parameterPlaceholders)
)
SELECT 
    Orders.OrderID AS HdrPrimaryID,
    Orders.OrderLink AS LinePrimaryID,
    Orders.OrderID + ''_'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + Machine.MachineID + ''-'' + CAST(Operation.SplitNumber AS VARCHAR) AS CompPrimaryID,
    CTE.opPrimaryID AS OpPrimaryID,
    Orders.SpecID AS HdrDecription,
    Orders.OrderID AS HdrPrimaryID,
    CustID AS HdrCustomerID,
    Orders.CustPO AS HdrCustPO,
    ''Committed'' AS HdrStatus,
    Orders.OrderID AS OrderID,
    plant.PlantID AS PlantId,
    plant.PlantID AS HdrPlantID,
    Orders.OrderID AS HdrJobID,
    Orders.CustPO + ''-'' + Orders.SpecID AS LineDescription,
    Orders.LateProductionDateTime AS LineDueDateTime,
    Orders.TotalItemsRequired AS LineQty,
    Orders.OrderLink AS LinePrimaryID,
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
    (ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) + 1) AS CompPackPrimaryID,
    (Operation.FPiecesPlannedIn * Operation.NumberOut) AS CompQuantity,
    Operation.NumberOut AS CompManNumberOut,
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, operation.OperationNo))) AS CompRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, operation.OperationNo) AS CompTooperation,
    Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(Orders.SplitNumber AS VARCHAR) + ''-'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + CAST(Operation.SplitNumber AS VARCHAR) + ''-'' + Machine.MachineID AS CompPrimaryID,
    CTE.opPrimaryID AS CompFromoperation,
    IIF((CTE.SeqNumber = (MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))), Orders.OrderLink, NULL) AS CompOrderLine,
    IIF((CTE.SeqNumber = (MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo))), Orders.ControllerOrderID + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_10_Sheets'', NULL) AS OpBOMReference,
    Operation.FItemWidthIn AS OpDimWidth,
    Operation.FItemLengthIn AS OpDimLength,
    Grade.BoardCaliper AS OpDimHeight,
    Orders.WeightPerPiece AS OpDimNetWeight,
    Orders.OrderLink AS OpDistOrderLine,
    Orders.LateProductionDateTime AS OpDueDatetime,
    Orders.EarlyProductionDateTime AS OpEarliestDateTime,
    Operation.NumberOut AS OpPressWorkNumberOut,
    Operation.FPiecesPlannedIn * Operation.NumberOut AS OpQuantity,
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, operation.OperationNo))) AS OpRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, operation.OperationNo) AS OpRouteTooperation,
    ''PT'' + CAST(((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) * 60) AS VARCHAR) + ''S'' AS OpRunTimeDuration,
    ''PT'' + CAST((Operation.FProjectedSetupDuration * 60) AS VARCHAR) + ''S'' AS OpSetupTimeDuration,
    CTE.opPrimaryID AS OpPrimaryID,
    Machine.MachineID AS OpSystemConfigID,
    Machine.MachineID AS OpWorkCenterID,
    Machine.MachineID AS OpCostCenterID,
    Orders.OrderID AS OpJobID,
    Orders.SpecID AS OpFormID,
    plant.PlantID AS OpFacilityID,
    ''01'' AS OpCostCenterConfig,
    CTE.SeqNumber,
    MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo) AS MinSeqNumber,
    MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS MaxSeqNumber
FROM Orders with (nolock) 
JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
JOIN CTE ON Orders.OrderLink = CTE.OrderLink AND operation.OperationLink = CTE.OperationLink
JOIN grade with (nolock) ON Orders.GradeLink = grade.GradeLink
JOIN machine with (nolock) ON operation.OPMachineLink = machine.AreaLink
JOIN plant with (nolock) ON orders.PlantLink = plant.PlantLink
JOIN spec with (nolock) ON orders.SpecLink = spec.SpecLink
JOIN Customer with (nolock) ON orders.ShipCustomerLink = customer.CustomerLink
WHERE Orders.OrderID IN (parameterPlaceholders)
ORDER BY Orders.OrderLink, operation.OperationNo'
WHERE name = 'order';


UPDATE event_listener_query SET query = 
'WITH CTE AS (
    SELECT 
        Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
        ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) AS SeqNumber,
        (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(Orders.SplitNumber AS VARCHAR) + ''-'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + CAST(Operation.SplitNumber AS VARCHAR)) AS opPrimaryID
    FROM Orders with (nolock) 
    JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
    WHERE Orders.OrderID IN (parameterPlaceholders)
)
SELECT 
    Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + Machine.MachineID AS ItemPrimaryID,
    IIF((CTE.SeqNumber = (MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo))), Orders.ControllerOrderID + ''_10_Sheets'', NULL) AS OpBOMReference,
    Operation.FItemWidthIn AS ItemDimWidth,
    Operation.FItemLengthIn AS ItemDimLength,
    Grade.BoardCaliper AS ItemDimHeight,
    Orders.WeightPerPiece AS ItemDimNetWeight,
    ''Kgs'' AS ItemBaseUOMCode,
    plant.PlantID AS PlantId,
    Orders.OrderID AS OrderID,
    CTE.SeqNumber,
    MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo) AS MinSeqNumber,
    MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS MaxSeqNumber
FROM Orders with (nolock) 
JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
JOIN CTE ON Orders.OrderLink = CTE.OrderLink AND operation.OperationLink = CTE.OperationLink
JOIN grade with (nolock) ON Orders.GradeLink = grade.GradeLink
JOIN machine with (nolock) ON operation.OPMachineLink = machine.AreaLink
JOIN plant with (nolock) ON orders.PlantLink = plant.PlantLink
JOIN spec with (nolock) ON orders.SpecLink = spec.SpecLink
JOIN Customer with (nolock) ON orders.ShipCustomerLink = customer.CustomerLink
WHERE Orders.OrderID IN (parameterPlaceholders)
ORDER BY Orders.OrderLink, operation.OperationNo'
WHERE name = 'item';

-- 1. Update event_listener_config for 'schedule'/'process'
UPDATE event_listener_config
SET data = 'select Orders.LateProductionDateTime as DueDateTime,
Operation.DataDT2301 as StartSetupDateTime,
Operation.DataDT2302 as StartRunDateTime,
Operation.DataDT2303 as EndRunDateTime,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(Orders.SplitNumber AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID, 
''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
Orders.OrderLink as SchFormID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(Orders.SplitNumber AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID,  
Operation.*
from machine with (nolock) 
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
where machine.AreaLink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'schedule'
  AND event_listener.event_name = 'process';

-- 2. Update event_listener_config for 'order'/'realtimesync'
UPDATE event_listener_config
SET data = 'select distinct transactionlink, dataint2, Orders.OrderLink, Orders.OrderID, Plant.PlantID from transact with (nolock) 
join orders with (nolock) on transact.DataInt2 = Orders.OrderLink
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype in (300, 302) and Orders.trackingstatus < 70 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (4, 5, 6)  
and (operation.CombinationLink = -1) order by Orders.OrderID'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'order'
  AND event_listener.destination = 'realtimesync';

-- 3. Update event_listener fields and values
UPDATE event_listener SET sequence = 16 WHERE entity_name = 'schedule' AND destination = 'bulksync';

UPDATE event_listener SET groupname = 'BulkSync Group' WHERE groupname = 'Group1';

UPDATE event_listener SET event_name = 'CreateOrUpdate' WHERE event_name IN ('process', 'plants', 'machines', 'users');

UPDATE event_listener SET destination = 'Bulksync Export' WHERE destination = 'bulksync';

UPDATE event_listener SET destination = 'Realtime Export' WHERE destination = 'realtimesync';

UPDATE event_listener SET nap_time = 2000 WHERE nap_time = 10;

UPDATE event_listener
SET entity_name = UPPER(SUBSTRING(entity_name, 1, 1)) + LOWER(SUBSTRING(entity_name, 2, LEN(entity_name)))
;

UPDATE event_listener SET batch_size = 20 WHERE batch_size = 1 AND bulksync = 0;

UPDATE event_listener_query SET query = 
'WITH CTE AS (
    SELECT 
        Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
        ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) AS SeqNumber,
        (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS VARCHAR) + ''-'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + CAST(Operation.SplitNumber AS VARCHAR)) AS opPrimaryID
    FROM Orders with (nolock) 
    JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
    WHERE Orders.OrderID IN (parameterPlaceholders)
)
SELECT 
    Orders.SpecID AS HdrDecription,
    Orders.OrderID AS HdrPrimaryID,
    CustID AS HdrCustomerID,
    Orders.CustPO AS HdrCustPO,
    ''Committed'' AS HdrStatus,
    Orders.OrderID AS OrderID,
    plant.PlantID AS PlantId,
    plant.PlantID AS HdrPlantID,
    Orders.OrderID AS HdrJobID,
    Orders.CustPO + ''-'' + Orders.SpecID AS LineDescription,
    Orders.LateProductionDateTime AS LineDueDateTime,
    Orders.TotalItemsRequired AS LineQty,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) AS LinePrimaryID,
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
    (ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) + 1) AS CompPackPrimaryID,
    (Operation.FPiecesPlannedIn * Operation.NumberOut) AS CompQuantity,
    Operation.NumberOut AS CompManNumberOut,
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, operation.OperationNo))) AS CompRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, operation.OperationNo) AS CompTooperation,
    Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS VARCHAR) + ''-'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + CAST(Operation.SplitNumber AS VARCHAR) + ''-'' + Machine.MachineID AS CompPrimaryID,
    CTE.opPrimaryID AS CompFromoperation,
    IIF((CTE.SeqNumber = (MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))), Orders.OrderLink, NULL) AS CompOrderLine,
    IIF((CTE.SeqNumber = (MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo))), Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_10_Sheets'', NULL) AS OpBOMReference,
    Operation.FItemWidthIn AS OpDimWidth,
    Operation.FItemLengthIn AS OpDimLength,
    Grade.BoardCaliper AS OpDimHeight,
    Orders.WeightPerPiece AS OpDimNetWeight,
    Orders.OrderLink AS OpDistOrderLine,
    Orders.LateProductionDateTime AS OpDueDatetime,
    Orders.EarlyProductionDateTime AS OpEarliestDateTime,
    Operation.NumberOut AS OpPressWorkNumberOut,
    Operation.FPiecesPlannedIn * Operation.NumberOut AS OpQuantity,
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, operation.OperationNo))) AS OpRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, operation.OperationNo) AS OpRouteTooperation,
    ''PT'' + CAST(((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) * 60) AS VARCHAR) + ''S'' AS OpRunTimeDuration,
    ''PT'' + CAST((Operation.FProjectedSetupDuration * 60) AS VARCHAR) + ''S'' AS OpSetupTimeDuration,
    CTE.opPrimaryID AS OpPrimaryID,
    Machine.MachineID AS OpSystemConfigID,
    Machine.MachineID AS OpWorkCenterID,
    Machine.MachineID AS OpCostCenterID,
    Orders.OrderID AS OpJobID,
    Orders.SpecID AS OpFormID,
    plant.PlantID AS OpFacilityID,
    ''01'' AS OpCostCenterConfig,
    CTE.SeqNumber,
    MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo) AS MinSeqNumber,
    MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS MaxSeqNumber
FROM Orders with (nolock) 
JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
JOIN CTE ON Orders.OrderLink = CTE.OrderLink AND operation.OperationLink = CTE.OperationLink
JOIN grade with (nolock) ON Orders.GradeLink = grade.GradeLink
JOIN machine with (nolock) ON operation.OPMachineLink = machine.AreaLink
JOIN plant with (nolock) ON orders.PlantLink = plant.PlantLink
JOIN spec with (nolock) ON orders.SpecLink = spec.SpecLink
JOIN Customer with (nolock) ON orders.ShipCustomerLink = customer.CustomerLink
WHERE Orders.OrderID IN (parameterPlaceholders)
ORDER BY Orders.OrderLink, operation.OperationNo'
WHERE name = 'order';

UPDATE event_listener_query
SET query = 'SELECT 
    Orders.LateProductionDateTime AS DueDateTime,
    Operation.DataDT2301 AS StartSetupDateTime,
    Operation.DataDT2302 AS StartRunDateTime,
    Operation.DataDT2303 AS EndRunDateTime,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS SchPrimaryID,
    ''01'' AS SchSystemConfig,
    Machine.MachineID AS SchWorkCenter,
    Machine.MachineID AS SchCostCenter,
    Orders.OrderID AS SchJobID,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) AS SchFormID,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS SchTaskID,
    Operation.*
FROM machine with (nolock) 
JOIN Operation with (nolock) ON Operation.OPMachineLink = Machine.AreaLink
JOIN Orders with (nolock) ON Orders.OrderLink = Operation.OrderLink
JOIN Plant with (nolock) ON Plant.PlantLink = Orders.PlantLink
WHERE Machine.AreaLink IN (SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%'')
  AND Operation.opstate BETWEEN 20 AND 50
  AND Operation.CombinationLink = -1
ORDER BY Operation.OPMachineLink, Operation.OPLineupIndex'
WHERE name = 'schedulechange';

UPDATE event_listener_config
SET data = 'SELECT Orders.LateProductionDateTime AS DueDateTime,
Operation.DataDT2301 AS StartSetupDateTime,
Operation.DataDT2302 AS StartRunDateTime,
Operation.DataDT2303 AS EndRunDateTime,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS SchPrimaryID,
''01'' AS SchSystemConfig,
Machine.MachineID AS SchWorkCenter,
Machine.MachineID AS SchCostCenter,
Orders.OrderID AS SchJobID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) AS SchFormID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS SchTaskID,
Operation.*
FROM Machine with (nolock) 
JOIN Operation with (nolock) ON Operation.OPMachineLink = Machine.AreaLink
JOIN Orders with (nolock) ON Orders.OrderLink = Operation.OrderLink
JOIN Plant with (nolock) ON Plant.PlantLink = Orders.PlantLink
WHERE Machine.AreaLink IN (SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%'')
  AND Operation.OPState BETWEEN 20 AND 50
  AND Operation.CombinationLink = -1
ORDER BY OPMachineLink, OPLineupIndex'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'CreateOrUpdate';

UPDATE event_listener_config
SET data = 'WITH InventoryBalance AS (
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
        ROW_NUMBER() OVER (PARTITION BY t.transactionlink ORDER BY t.transactionlink) AS SeqNumber
    FROM transact t with (nolock) 
    LEFT JOIN orders o with (nolock) ON o.orderlink = t.dataint2
    LEFT JOIN operation with (nolock) ON o.orderlink = operation.OrderLink 
        AND operation.OPLineupItemID = o.ControllerOrderID 
        AND operation.operationNo > t.dataint3
    LEFT JOIN plant p with (nolock) ON p.plantlink = o.plantlink
    LEFT JOIN loadtag_station ls with (nolock) ON ls.stationidx = t.dataint7
    LEFT JOIN machine m with (nolock) ON m.arealink = ls.machinelink
    LEFT JOIN (SELECT setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%'') AS ActiveMachines 
        ON operation.OPMachineLink = ActiveMachines.Setting
    WHERE t.transactiontype IN (250, 251) 
      AND t.DataInt8 IN (10, 15, 35, 75)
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
    IIF (
        ProducedByOperationNo < 20, 
        OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_10_Sheets'', 
        OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_'' + CAST(ProducedByOperationNo AS varchar) + ''_'' + MachineID
    ) AS ItemPrimaryID
FROM InventoryBalance
WHERE SeqNumber = 1 AND Setting IS NOT NULL
ORDER BY transactionlink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Realtime Export';

UPDATE event_listener_config
SET data = '
WITH OperationCTE AS (
    SELECT 
        operation.operationlink AS CommittedOperationLink, 
        operation.operationno AS CommittedOperationNo, 
        operation.orderlink, 
        operation.opmachinelink, 
        operation.OPState,
        (
            SELECT TOP 1 PrevOp.operationno 
            FROM operation PrevOp with (nolock) 
            WHERE PrevOp.orderlink = operation.orderlink 
              AND PrevOp.operationno < operation.operationno 
            ORDER BY PrevOp.operationno DESC
        ) AS PreviousOperationNo,
        (
            SELECT TOP 1 PrevOp.operationlink 
            FROM operation PrevOp  with (nolock)  
            WHERE PrevOp.orderlink = operation.orderlink 
              AND PrevOp.operationno < operation.operationno 
            ORDER BY PrevOp.operationno DESC
        ) AS PreviousOperationLink
    FROM operation with (nolock) 
    WHERE operation.opstate BETWEEN 20 AND 50 
      AND operation.opmachinelink IN (SELECT setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%'')
)
SELECT 
    ld.LoadtagIdx,
    ld.TagNumber,
    o.OrderID,
    o.PartID,
    o.ControllerOrderID,
    o.SpecID,
    p.PlantId,
    ld.OperationNo,
    o.SpecID AS Description,
    CASE 
        WHEN m1.machineid IS NOT NULL THEN m1.machineid 
        ELSE m2.machineid 
    END AS MachineId,
    ld.SheetsPerLoad,
    IIF (
        (cte.PreviousOperationNo < 20 OR cte.PreviousOperationNo IS NULL),
        o.OrderID + ''-'' + ISNULL(NULLIF(o.PartID, ''''), ''0'') + ''_10_Sheets'',
        o.OrderID + ''-'' + ISNULL(NULLIF(o.PartID, ''''), ''0'') + ''_'' + CAST(cte.PreviousOperationNo AS VARCHAR) + ''_'' + 
            (CASE WHEN m1.machineid IS NOT NULL THEN m1.machineid ELSE m2.machineid END)
    ) AS ItemPrimaryID,
    cte.CommittedOperationLink, 
    cte.CommittedOperationNo, 
    cte.orderlink, 
    cte.opmachinelink, 
    cte.OPState, 
    cte.PreviousOperationNo, 
    cte.PreviousOperationLink,
    ls.stationidx,
    ls.Status
FROM OperationCTE cte
JOIN loadtag_data ld with (nolock) ON ld.loadtagidx = cte.orderlink
JOIN orders o with (nolock) ON o.orderlink = ld.loadtagidx
JOIN loadtag_station ls with (nolock) ON ls.stationidx = ld.stationidx
LEFT JOIN plant p with (nolock) ON p.plantlink = o.plantlink
LEFT JOIN machine m1 with (nolock) ON m1.arealink = ls.MachineLink
LEFT JOIN machine m2 with (nolock) ON m2.arealink = cte.opmachinelink
WHERE 
    (
        (
            (cte.PreviousOperationNo >= 20 AND ld.operationno = cte.PreviousOperationNo)
            OR 
            ((cte.PreviousOperationNo < 20 OR cte.PreviousOperationNo IS NULL) AND ld.operationno < 20)
        )
        AND (ls.Status IN (10, 15, 35, 75))
    )
ORDER BY ld.LoadtagIdx
'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Bulksync Export';

UPDATE event_listener_config
SET data = 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.* ,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (s.PlantLink > 0) and (isnull(s.deletedflag,0) = 0)
 order by s.StopReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Downidlereasoncode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (isnull(s.dataint2301,0) = 0) and (s.PlantLink > 0)
 order by s.StopReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Downidlereasoncode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*, 
    CASE WHEN ISNULL(WastReas.deletedflag, 0) = 0 THEN 1 ELSE 0 END as isActive
    from WastReas with (nolock) 
    join Plant with (nolock) on Plant.plantlink = WastReas.plantlink 
    where WasteCategory in (2, 3)
    and ISNULL(WastReas.deletedflag, 0) = 0 
    and WastReas.PlantLink > 0 
    order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id 
    FROM event_listener 
    WHERE entity_name = 'Setuprunwastecode' 
      AND event_name = 'CreateOrUpdate' 
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W'' + CAST(wastreas.WasteReasonCode AS varchar)) AS Code, CodeDesc, WastReas.*,
    CASE WHEN ISNULL(WastReas.deletedflag, 0) = 0 THEN 1 ELSE 0 END as isActive
    from WastReas with (nolock) 
    join plant with (nolock) on plant.plantlink = WastReas.plantlink
    where WasteCategory in (2, 3)
      and (ISNULL(WastReas.DataStr2301, 0) = 0)
      and (WastReas.PlantLink > 0)
    order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id
    FROM event_listener
    WHERE entity_name = 'Setuprunwastecode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
    case when ISNULL(WastReas.deletedflag, 0) = 0 then 1 else 0 end as isActive
    from WastReas with (nolock) 
    join Plant with (nolock) on Plant.plantlink = WastReas.plantlink
    where WasteCategory in (1)
      and ISNULL(WastReas.deletedflag, 0) = 0
      and WastReas.PlantLink > 0
    order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id
    FROM event_listener
    WHERE entity_name = 'Damagecode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
    case when ISNULL(WastReas.deletedflag, 0) = 0 then 1 else 0 end as isActive
    from WastReas with (nolock) 
    join Plant with (nolock) on Plant.plantlink = WastReas.plantlink
    where WasteCategory in (1)
      and (ISNULL(WastReas.DataStr2301, 0) = 0)
      and (WastReas.PlantLink > 0)
    order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Damagecode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select p.PlantID, m.AreaLink, m.MachineID, m.MachineDescription,
    (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag, m.DataInt2302, m.MachineType,
    case when ISNULL(m.deletedflag, 0) = 0 then 1 else 0 end as isActive, m.*
    from machine m with (nolock) 
    join Plant p with (nolock) on m.PlantLink = p.PlantLink
    where (m.RestrictedFeedBackFlag = 1)
      and (m.PlantLink > 0)
      and (m.arealink > 0)
      and (isnull(m.deletedflag, 0) = 0)
      and (m.MachineType > 1)
    order by m.AreaLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Machines'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select p.PlantID, m.AreaLink, m.MachineID, m.MachineDescription,
    (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag, m.DataInt2302, m.MachineType,
    case when ISNULL(m.deletedflag, 0) = 0 then 1 else 0 end as isActive, m.*
    from machine m with (nolock) 
    join Plant p with (nolock) on m.PlantLink = p.PlantLink
    where (m.RestrictedFeedBackFlag = 1)
      and (isnull(m.DataInt2302, 0) = 0)
      and (m.PlantLink > 0)
      and (m.arealink > 0)
      and (m.MachineType > 1)
    order by m.AreaLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Machines'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, ISNULL(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (ISNULL(u.DeletedFlag, 0) = 0)
 and (u.PlantLink > 0) and (u.UserLink > 0) order by u.UserLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Users'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, ISNULL(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (ISNULL(u.DataInt2305, 0) = 0)
 and (u.PlantLink > 0) and (u.UserLink > 0) order by u.UserLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Users'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select p.PlantID, m.AreaLink, m.MachineID, m.MachineDescription,
    (m.MachineDescription + '' DefConfig'') as Defconfig, m.RestrictedFeedBackFlag, m.DataInt2302, m.MachineType,
    case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.*
    from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink
    where (m.RestrictedFeedBackFlag = 1) and (m.PlantLink > 0)
    and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1)
    Union
    select p.PlantID, m.AreaLink, m.MachineID, m.MachineDescription,
    (m.MachineDescription + ''DefConfig'') as Defconfig, m.RestrictedFeedBackFlag, m.DataInt2302, m.MachineType,
    case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.*
    from machine m with (nolock) cross join Plant p with (nolock) 
    where (m.RestrictedFeedBackFlag = 1)
    and (m.PlantLink < 0) and (p.PlantLink > 0) and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1)
    order by m.AreaLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Machines'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select p.PlantID, m.AreaLink, m.MachineID, m.MachineDescription,
    (m.MachineDescription + '' DefConfig'') as Defconfig, m.RestrictedFeedBackFlag,
    m.DataInt2302, m.MachineType, case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.*
    from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink
    where (m.RestrictedFeedBackFlag = 1)
    and (isnull(m.DataInt2302, 0) = 0) and (m.PlantLink > 0) and (m.arealink > 0) and (m.MachineType > 1)
    Union
    select p.PlantID, m.AreaLink, m.MachineID, m.MachineDescription,
    (m.MachineDescription + '' DefConfig'') as Defconfig, m.RestrictedFeedBackFlag,
    m.DataInt2302, m.MachineType, case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.*
    from machine m with (nolock) cross join Plant p with (nolock) 
    where (m.RestrictedFeedBackFlag = 1) and (isnull(m.DataInt2302, 0) = 0)
    and (m.PlantLink < 0) and (p.PlantLink > 0) and (m.arealink > 0) and (m.MachineType > 1)
    order by m.AreaLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Machines'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (isnull(u.DeletedFlag, 0) = 0)
 and (u.PlantLink > 0) and (u.UserLink > 0)
 Union
 select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) cross join Plant p with (nolock) where (isnull(u.DeletedFlag, 0) = 0) and (u.PlantLink < 0) and (p.PlantLink > 0)
 and (u.UserLink > 0) order by u.UserLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Users'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (isnull(u.DataInt2305, 0) = 0)
 and (u.PlantLink > 0) and (u.UserLink > 0)
 Union
 select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) cross join Plant p with (nolock) where (isnull(u.DataInt2305, 0) = 0) and (u.PlantLink < 0) and (p.PlantLink > 0)
 and (u.UserLink > 0) order by u.UserLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Users'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (s.PlantLink > 0) and (isnull(s.deletedflag,0) = 0)
 Union
 select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) cross join Plant p with (nolock) where (s.PlantLink < 0) and (p.PlantLink > 0)
 and (isnull(s.deletedflag,0) = 0) order by s.StopReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Downidlereasoncode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (isnull(s.dataint2301,0) = 0) and (s.PlantLink > 0)
 Union
 select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) cross join Plant p with (nolock) where (isnull(s.dataint2301,0) = 0) and (s.PlantLink < 0) and (p.PlantLink > 0)
 order by s.StopReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Downidlereasoncode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
    case when ISNULL(WastReas.deletedflag, 0) = 0 then 1 else 0 end as isActive
    from WastReas with (nolock) 
    join Plant with (nolock) on Plant.plantlink = WastReas.plantlink
    where WasteCategory in (2, 3)
      and ISNULL(WastReas.deletedflag, 0) = 0
      and WastReas.PlantLink > 0
    union
    select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
    case when ISNULL(WastReas.deletedflag, 0) = 0 then 1 else 0 end as isActive
    from WastReas with (nolock) 
    cross join Plant with (nolock) 
    where WasteCategory in (2, 3)
      and ISNULL(WastReas.deletedflag, 0) = 0
      and WastReas.PlantLink < 0
      and Plant.PlantLink > 0
    order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Setuprunwastecode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
    case when ISNULL(WastReas.deletedflag, 0) = 0 then 1 else 0 end as isActive
    from WastReas with (nolock) 
    join Plant with (nolock) on Plant.plantlink = WastReas.plantlink
    where WasteCategory in (2, 3)
      and ISNULL(WastReas.DataStr2301, 0) = 0
      and WastReas.PlantLink > 0
    union
    select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
    case when ISNULL(WastReas.deletedflag, 0) = 0 then 1 else 0 end as isActive
    from WastReas with (nolock) 
    cross join Plant with (nolock) 
    where WasteCategory in (2, 3)
      and ISNULL(WastReas.DataStr2301, 0) = 0
      and WastReas.PlantLink < 0
      and Plant.PlantLink > 0
    order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Setuprunwastecode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) 
 join Plant with (nolock) on Plant.PlantLink = WastReas.PlantLink where WasteCategory in (1) and (ISNULL(WastReas.deletedflag,0) = 0)
 and (WastReas.PlantLink > 0)
 Union
 select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) 
 cross join Plant with (nolock) where WasteCategory in (1) and (ISNULL(WastReas.deletedflag,0) = 0)
 and (WastReas.PlantLink < 0) and (Plant.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
  SELECT TOP 1 id FROM event_listener
  WHERE entity_name = 'Damagecode'
    AND event_name = 'CreateOrUpdate'
    AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join Plant with (nolock) on Plant.PlantLink = WastReas.PlantLink where WasteCategory in (1)
 and (ISNULL(WastReas.DataStr2301,0) = 0) and (WastReas.PlantLink > 0)
 Union
 select Plant.PlantID, (''W'' + WastReas.WasteReasonCode) as Code, CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) cross join Plant with (nolock) where WasteCategory in (1) and (ISNULL(WastReas.DataStr2301,0) = 0)
 and (WastReas.PlantLink < 0) and (Plant.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
  SELECT TOP 1 id FROM event_listener
  WHERE entity_name = 'Damagecode'
    AND event_name = 'CreateOrUpdate'
    AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId,
 opcode.ReportCategoryID, opcode.* from opcode with (nolock) join plant with (nolock) on opcode.PlantLink = plant.PlantLink
 where (OpcodeLink > 0) and (Opcode.PlantLink > 0)
 Union
 select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId, opcode.ReportCategoryID,
 opcode.* from opcode with (nolock) cross join plant with (nolock) where (OpcodeLink > 0) and (Opcode.PlantLink < 0) and
 (Plant.PlantLink > 0) order by Opcode.OpcodeLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Opcode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId,
 opcode.ReportCategoryID, opcode.* from opcode with (nolock) join plant with (nolock) on opcode.PlantLink = plant.PlantLink
 where (isnull(opcode.DataInt2301,0) = 0) and (OpcodeLink > 0) and (Opcode.PlantLink > 0)
 Union
 select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId, opcode.ReportCategoryID,
 opcode.* from opcode with (nolock) cross join plant with (nolock) where (isnull(opcode.DataInt2301,0) = 0) and (OpcodeLink > 0) and
 (Opcode.PlantLink < 0) and (Plant.PlantLink > 0) order by Opcode.OpcodeLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Opcode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink
 where (isnull(u.DeletedFlag, 0) = 0)
 and (u.PlantLink > 0) and (u.UserLink > 0)
 and exists(
   select 1 
   from UserSoftwareRole us  with (nolock) 
   join SoftwareRole s with (nolock) 
     on us.SoftwareRoleLink = s.SoftwareRoleLink 
     where us.UserLink = u.UserLink
     and s.SoftwareRoleID = ''Converting Production Operations''
   )
 Union
 select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) cross join Plant p with (nolock) 
 where (isnull(u.DeletedFlag, 0) = 0) and (u.PlantLink < 0) and (p.PlantLink > 0)
 and (u.UserLink > 0)
 and exists(
   select 1 
   from UserSoftwareRole us with (nolock) 
   join SoftwareRole s with (nolock) 
     on us.SoftwareRoleLink = s.SoftwareRoleLink 
     where us.UserLink = u.UserLink
     and s.SoftwareRoleID = ''Converting Production Operations''
   )
 order by u.UserLink'
WHERE event_listener_id = (
  SELECT TOP 1 id FROM event_listener
  WHERE entity_name = 'Users'
    AND event_name = 'CreateOrUpdate'
    AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink
 where (isnull(u.DataInt2305, 0) = 0)
 and (u.PlantLink > 0) and (u.UserLink > 0)
 and exists(
   select 1 
   from UserSoftwareRole us with (nolock) 
   join SoftwareRole s with (nolock) 
     on us.SoftwareRoleLink = s.SoftwareRoleLink 
     where us.UserLink = u.UserLink
     and s.SoftwareRoleID = ''Converting Production Operations''
   )
 Union
 select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) cross join Plant p with (nolock) 
 where (isnull(u.DataInt2305, 0) = 0) and (u.PlantLink < 0) and (p.PlantLink > 0)
 and (u.UserLink > 0)
 and exists(
   select 1 
   from UserSoftwareRole us with (nolock) 
   join SoftwareRole s with (nolock) 
     on us.SoftwareRoleLink = s.SoftwareRoleLink 
     where us.UserLink = u.UserLink
     and s.SoftwareRoleID = ''Converting Production Operations''
   )
 order by u.UserLink'
WHERE event_listener_id = (
  SELECT TOP 1 id FROM event_listener
  WHERE entity_name = 'Users'
    AND event_name = 'CreateOrUpdate'
    AND destination = 'Realtime Export'
);

UPDATE event_listener_query
SET query = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) as SchFormID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
Operation.*
from machine with (nolock)  
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
join v_opEstimatedTimes on v_opEstimatedTimes.operationlink = operation.operationlink
where machine.AreaLink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'
WHERE name = 'schedulechange';

UPDATE event_listener_config
SET data = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) as SchFormID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
Operation.*
from machine with (nolock) 
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
join v_opEstimatedTimes on v_opEstimatedTimes.operationlink = operation.operationlink
where machine.AreaLink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'CreateOrUpdate';

UPDATE event_listener_query SET query = '
WITH CTE AS (
    SELECT 
        Orders.OrderLink, 
        Operation.OperationLink, 
        Operation.OperationNo, 
        Orders.OrderID, 
        Orders.PartID,
        ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) AS SeqNumber,
        (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS VARCHAR) + ''-'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + CAST(Operation.SplitNumber AS VARCHAR)) AS opPrimaryID
    FROM Orders with (nolock) 
    JOIN Operation with (nolock) ON Orders.OrderLink = Operation.OrderLink
    WHERE Orders.OrderID IN (parameterPlaceholders)
)
SELECT 
    Orders.SpecID AS HdrDecription,
    Orders.OrderID AS HdrPrimaryID,
    CustID AS HdrCustomerID,
    Orders.CustPO AS HdrCustPO,
    (CASE 
        WHEN Orders.TrackingStatus = 70 THEN ''Complete''
        WHEN Orders.TrackingStatus = 253 THEN ''Cancelled''
        ELSE ''Committed''
    END) AS HdrStatus,
    Orders.OrderID AS OrderID,
    plant.PlantID AS PlantId,
    plant.PlantID AS HdrPlantID,
    Orders.OrderID AS HdrJobID,
    Orders.CustPO + ''-'' + Orders.SpecID AS LineDescription,
    Orders.LateProductionDateTime AS LineDueDateTime,
    Orders.TotalItemsRequired AS LineQty,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) AS LinePrimaryID,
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
    (ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) + 1) AS CompPackPrimaryID,
    (Operation.FPiecesPlannedIn * Operation.NumberOut) AS CompQuantity,
    Operation.NumberOut AS CompManNumberOut,
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / 
        (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo))
    ) AS CompRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo) AS CompTooperation,
    Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS VARCHAR) + ''-'' + CAST(Operation.OperationNo AS VARCHAR) + ''_'' + CAST(Operation.SplitNumber AS VARCHAR) + ''-'' + Machine.MachineID AS CompPrimaryID,
    CTE.opPrimaryID AS CompFromoperation,
    IIF(
        CTE.SeqNumber = (MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING)),
        Orders.OrderLink,
        NULL
    ) AS CompOrderLine,
    IIF(
        CTE.SeqNumber = (MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo)),
        Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_10_Sheets'',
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
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / 
        (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo))
    ) AS OpRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo) AS OpRouteTooperation,
    ''PT'' + CAST(((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) * 60) AS VARCHAR) + ''S'' AS OpRunTimeDuration,
    ''PT'' + CAST((Operation.FProjectedSetupDuration * 60) AS VARCHAR) + ''S'' AS OpSetupTimeDuration,
    CTE.opPrimaryID AS OpPrimaryID,
    Machine.MachineID AS OpSystemConfigID,
    Machine.MachineID AS OpWorkCenterID,
    Machine.MachineID AS OpCostCenterID,
    Orders.OrderID AS OpJobID,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) AS OpFormID,
    plant.PlantID AS OpFacilityID,
    ''01'' AS OpCostCenterConfig,
    CTE.SeqNumber,
    MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo) AS MinSeqNumber,
    MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS MaxSeqNumber
FROM Orders with (nolock) 
JOIN Operation with (nolock) ON Orders.OrderLink = Operation.OrderLink
JOIN CTE ON Orders.OrderLink = CTE.OrderLink AND Operation.OperationLink = CTE.OperationLink
JOIN Grade with (nolock) ON Orders.GradeLink = Grade.GradeLink
JOIN Machine with (nolock) ON Operation.OPMachineLink = Machine.AreaLink
JOIN Plant with (nolock) ON Orders.PlantLink = Plant.PlantLink
JOIN Spec with (nolock) ON Orders.SpecLink = Spec.SpecLink
JOIN Customer with (nolock) ON Orders.ShipCustomerLink = Customer.CustomerLink
WHERE Orders.OrderID IN (parameterPlaceholders)
ORDER BY Orders.OrderLink, Operation.OperationNo
' WHERE name = 'order';

UPDATE elc
SET elc.data = 'select Distinct OrderID, Plant.PlantID from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where Orders.trackingstatus < 70 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (0, 4, 5, 6)  
and (operation.CombinationLink = -1) 
order by Orders.OrderID'
FROM event_listener_config elc
JOIN event_listener el ON elc.event_listener_id = el.id
WHERE el.entity_name = 'Order'
  AND el.event_name = 'CreateOrUpdate'
  AND el.destination = 'Bulksync Export';

UPDATE elc
SET elc.data = 'select transact.TransactionLink, Orders.OrderID, Plant.PlantID from transact with (nolock) 
join orders with (nolock) on transact.DataInt2 = Orders.OrderLink
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype in (300, 302) and Orders.pbsordertype in (1, 3) and Orders.ordertype in (0, 4, 5, 6)  
and (operation.CombinationLink = -1) 
union
select transact.TransactionLink, Orders.OrderID, Plant.PlantID from transact with (nolock) 
join operation with (nolock) on operation.operationlink = transact.dataint2 
join orders with (nolock) on operation.OrderLink = Orders.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype = 801 and transact.objecttype = 1009 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (0, 4, 5, 6)  
and (operation.CombinationLink = -1)  
union
select transact.TransactionLink, Orders.OrderID, Plant.PlantID from transact with (nolock) 
join operation with (nolock) on operation.operationlink = transact.dataint1 
join orders with (nolock) on  operation.OrderLink = Orders.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype = 204 and transact.objecttype = 49 and transact.dataflt1 <> transact.dataflt3 and Orders.pbsordertype in (1, 3) 
and Orders.ordertype in (0, 4, 5, 6) 
and (operation.CombinationLink = -1) 
order by transact.TransactionLink,Orders.OrderID'
FROM event_listener_config elc
JOIN event_listener el ON elc.event_listener_id = el.id
WHERE el.entity_name = 'Order'
  AND el.event_name = 'CreateOrUpdate'
  AND el.destination = 'Realtime Export';

-- 1. Update batch_size for Order CreateOrUpdate Realtime Export
UPDATE event_listener
SET batch_size = 100
WHERE entity_name = 'Order'
  AND event_name = 'CreateOrUpdate'
  AND destination = 'Realtime Export';

-- 2. Update event_listener_config for Plantshift Bulksync Export
UPDATE event_listener_config
SET data = 'WITH Settings AS (
    SELECT CAST(value AS INT) AS SettingValue
    FROM STRING_SPLIT(
        (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
)
SELECT ShiftID,
       CASE WHEN ISNULL(AreaShft.DeletedFlag,0) = 0 THEN 1 ELSE 0 END AS isActive,
       plant.PlantID,
       CAST(MIN(AreaShft.StartDateTime) AS time) AS StartDate,
       CAST(MIN(AreaShft.EndDateTime) AS time) AS EndDate
FROM Areashft with (nolock) 
JOIN Machine with (nolock) ON Machine.AreaLink = Areashft.AreaLink
JOIN plant with (nolock) ON Machine.PlantLink = plant.PlantLink
WHERE Areashft.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
GROUP BY AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID
ORDER BY Areashft.ShiftID'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Plantshift'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

-- 3. Update event_listener_config for Plantshift Realtime Export
UPDATE event_listener_config
SET data = 'WITH Settings AS (
    SELECT CAST(value AS INT) AS SettingValue
    FROM STRING_SPLIT(
        (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
)
SELECT ShiftID,
       CASE WHEN ISNULL(AreaShft.DeletedFlag,0) = 0 THEN 1 ELSE 0 END AS isActive,
       plant.PlantID,
       CAST(MIN(AreaShft.StartDateTime) AS time) AS StartDate,
       CAST(MIN(AreaShft.EndDateTime) AS time) AS EndDate
FROM Areashft with (nolock) 
JOIN Machine with (nolock) ON Machine.AreaLink = Areashft.AreaLink
JOIN plant with (nolock) ON Machine.PlantLink = plant.PlantLink
WHERE Areashft.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
GROUP BY AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID
ORDER BY Areashft.ShiftID'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Plantshift'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

-- 4. Update event_listener_config for Crewusers Bulksync Export
UPDATE event_listener_config
SET data = 'WITH Settings AS (
    SELECT CAST(value AS INT) AS SettingValue
    FROM STRING_SPLIT(
        (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
)
SELECT CrewID,
       CASE WHEN ISNULL(Areashft.Deletedflag,0) = 0 THEN 1 ELSE 0 END AS isActive,
       plant.PlantID
FROM Areashft with (nolock) 
JOIN Machine with (nolock) ON Machine.AreaLink = Areashft.AreaLink
JOIN plant with (nolock) ON Machine.PlantLink = plant.PlantLink
WHERE Areashft.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
GROUP BY AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID
ORDER BY Areashft.CrewID'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Crewusers'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'WITH Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT CrewID, CASE WHEN ISNULL(Areashft.Deletedflag,0) = 0 THEN 1 ELSE 0 END AS isActive,
 plant.PlantID FROM Areashft with (nolock) 
 JOIN Machine with (nolock) ON Machine.AreaLink = Areashft.AreaLink
 JOIN plant with (nolock) ON Machine.PlantLink = plant.PlantLink
 WHERE Areashft.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
 GROUP BY AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID
 ORDER BY Areashft.CrewID'
WHERE event_listener_id = (
  SELECT TOP 1 id FROM event_listener WHERE entity_name = 'Crewusers'
  AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'WITH Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT Areashft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' AS ShiftDesc,
 Areashft.ShiftID, Areashft.CrewID, ''Shift Cycle Detail'' AS ShiftDetailDesc, Areashft.StartDateTime, Areashft.EndDateTime,
 CrewSize, CASE WHEN ISNULL(Areashft.deletedflag,0) = 0 THEN 1 ELSE 0 END AS isActive, Areashft.*
 FROM Areashft with (nolock) 
 JOIN Machine with (nolock) ON Machine.AreaLink = Areashft.AreaLink
 JOIN Plant with (nolock) ON Plant.PlantLink = Machine.PlantLink
 WHERE Machine.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
   AND (Areashft.EndDateTime > SYSDATETIME())
 ORDER BY Areashft.ShiftLink'
WHERE event_listener_id = (
  SELECT TOP 1 id FROM event_listener WHERE entity_name = 'Machineshift'
  AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'WITH Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT AreaShft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' AS ShiftDesc,
 Areashft.ShiftID, Areashft.CrewID, ''Shift Cycle Detail'' AS ShiftDetailDesc, Areashft.StartDateTime,
 Areashft.EndDateTime, CrewSize, CASE WHEN ISNULL(Areashft.deletedflag,0) = 0 THEN 1 ELSE 0 END AS isActive,
 Areashft.*
 FROM Areashft with (nolock) 
 JOIN Machine with (nolock) ON Machine.AreaLink = Areashft.AreaLink
 JOIN Plant with (nolock) ON Plant.PlantLink = Machine.PlantLink
 WHERE Machine.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
   AND (AreaShft.StartDateTime >= CAST(CAST(SYSDATETIME() AS date) AS datetime))
   AND (AreaShft.StartDateTime <= DATEADD(DAY, -3, SYSDATETIME()))
 ORDER BY Areashft.ShiftLink'
WHERE event_listener_id = (
  SELECT TOP 1 id FROM event_listener WHERE entity_name = 'Machineshift'
  AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'WITH Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT ''D'' + CAST(machdown.StopPeriodLink AS varchar) AS PrimaryID, stopreas.codedesc AS Description, 
 machdown.PeriodStartDateTime AS StartDateTime, machdown.PeriodEndDateTime AS EndDateTime, machine.MachineID, 
 machdown.*, CASE WHEN ISNULL(machdown.deletedflag,0) = 0 THEN 1 ELSE 0 END AS isActive
 FROM machdown with (nolock) 
 JOIN machine with (nolock) ON machine.arealink = machdown.arealink
 JOIN stopreas with (nolock) ON stopreas.stopreasonlink = machdown.stopreasonlink 
 WHERE machdown.arealink IN (SELECT SettingValue FROM Settings with (nolock))
   AND periodenddatetime > SYSDATETIME() AND scheduleddown = 1
 ORDER BY machdown.StopPeriodLink'
WHERE event_listener_id = (
  SELECT TOP 1 id FROM event_listener WHERE entity_name = 'Downtime'
  AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export'
);

UPDATE event_listener_config
SET data = 'WITH Settings AS (
    SELECT CAST([value] AS INT) AS SettingValue
    FROM STRING_SPLIT(
        (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
)
SELECT ''D'' + CAST(machdown.StopPeriodLink AS varchar) AS PrimaryID,
       stopreas.codedesc AS Description,
       machdown.PeriodStartDateTime AS StartDateTime,
       machdown.PeriodEndDateTime AS EndDateTime,
       machine.MachineID,
       machdown.*,
       CASE WHEN ISNULL(machdown.deletedflag,0) = 0 THEN 1 ELSE 0 END AS isActive
FROM machdown with (nolock) 
JOIN machine with (nolock) ON machine.arealink = machdown.arealink
JOIN stopreas with (nolock) ON stopreas.stopreasonlink = machdown.stopreasonlink
WHERE machdown.arealink IN (SELECT SettingValue FROM Settings with (nolock))
  AND (machdown.periodstartdatetime >= CAST(SYSDATETIME() AS date))
  AND (machdown.periodstartdatetime <= DATEADD(DAY, -3, SYSDATETIME()))
  AND scheduleddown = 1
ORDER BY machdown.StopPeriodLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Downtime'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_query
SET query = 'SELECT Orders.LateProductionDateTime AS DueDateTime,
    v_opEstimatedTimes.EstStartDateTime AS StartSetupDateTime,
    v_opEstimatedTimes.EstRunStartDateTime AS StartRunDateTime,
    v_opEstimatedTimes.EstEndDateTime AS EndRunDateTime,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS SchPrimaryID,
    ''01'' AS SchSystemConfig,
    Machine.MachineID AS SchWorkCenter,
    Machine.MachineID AS SchCostCenter,
    Orders.OrderID AS SchJobID,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) AS SchFormID,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS SchTaskID,
    Operation.*
FROM machine with (nolock) 
JOIN Operation with (nolock) ON operation.OPMachineLink = machine.AreaLink
JOIN orders with (nolock) ON Orders.OrderLink = Operation.orderlink
JOIN Plant with (nolock) ON Plant.PlantLink = Orders.PlantLink
JOIN v_opEstimatedTimes ON v_opEstimatedTimes.operationlink = operation.operationlink
WHERE machine.AreaLink IN (
    SELECT CAST([value] AS INT) AS SettingValue
    FROM STRING_SPLIT(
        (SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
)
AND Operation.opstate BETWEEN 20 AND 50
AND Operation.CombinationLink = -1
ORDER BY opmachinelink, oplineupindex'
WHERE name = 'schedulechange';

UPDATE event_listener_config
SET data = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) as SchFormID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
Operation.*
from machine with (nolock) 
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
join v_opEstimatedTimes on v_opEstimatedTimes.operationlink = operation.operationlink
where machine.AreaLink in (
    SELECT CAST(value AS INT) AS SettingValue
    FROM STRING_SPLIT(
        (SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '',''
    )
)
and Operation.opstate between 20 and 50
and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'CreateOrUpdate';

UPDATE event_listener_config
SET data = 'WITH InventoryBalance AS (
    select o.OrderID, 
        o.PartID, 
        o.ControllerOrderID, 
        o.SpecID, 
        p.PlantId, 
        m.MachineID, 
        dataint1 TagNumber, 
        dataint2 OrderLink, 
        dataint3 ProducedByOperationNo, 
        DataInt5 SheetsPerLoad, 
        DataInt8 LocationType, 
        ls.StationName, 
        operation.operationno, 
        t.transactionlink,
        ActiveMachines.Setting, 
        (row_number() over (partition by t.transactionlink order by t.transactionlink)) as SeqNumber
    from transact t with (nolock)  
    left join orders o with (nolock) on o.orderlink = t.dataint2
    left join operation with (nolock) on o.orderlink = operation.OrderLink and operation.OPLineupItemID = o.ControllerOrderID and operation.operationNo > t.dataint3
    left join plant p with (nolock) on p.plantlink = o.plantlink
    left join loadtag_station ls with (nolock) on ls.stationidx = t.dataint7
    left join machine m with (nolock) on m.arealink = ls.machinelink
    left join (
        SELECT CAST(value AS INT) AS Setting
        FROM STRING_SPLIT(
            (SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '',''
        )
    ) as ActiveMachines on operation.OPMachineLink = ActiveMachines.Setting
    where transactiontype in (250, 251) and t.DataInt8 in (10, 15, 35, 75)
)
SELECT Transactionlink, TagNumber, OrderID, PartID, ControllerOrderID, SpecID, PlantId, MachineID, OrderLink, ProducedByOperationNo, 
    SheetsPerLoad, LocationType, StationName, operationno, Setting, SpecID as Description,
    IIF ((ProducedByOperationNo < 20), OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_10_Sheets'', 
        OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_'' + CAST(ProducedByOperationNo AS varchar) + ''_'' + MachineID) as ItemPrimaryID
FROM InventoryBalance
WHERE SeqNumber = 1 and Setting is not null
order by transactionlink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Realtime Export';

UPDATE event_listener_config
SET data = 'WITH OperationCTE AS (
    SELECT 
        operation.operationlink AS CommittedOperationLink, 
        operation.operationno AS CommittedOperationNo, 
        operation.orderlink, 
        operation.opmachinelink, 
        operation.OPState,
        (
            SELECT TOP 1 PrevOp.operationno 
            FROM operation PrevOp with (nolock) 
            WHERE PrevOp.orderlink = operation.orderlink 
              AND PrevOp.operationno < operation.operationno 
            ORDER BY PrevOp.operationno DESC
        ) AS PreviousOperationNo,
        (
            SELECT TOP 1 PrevOp.operationlink 
            FROM operation PrevOp with (nolock) 
            WHERE PrevOp.orderlink = operation.orderlink 
              AND PrevOp.operationno < operation.operationno 
            ORDER BY PrevOp.operationno DESC
        ) AS PreviousOperationLink
    FROM operation with (nolock) 
    WHERE operation.opstate BETWEEN 20 AND 50 
      AND operation.opmachinelink IN (
        SELECT CAST(value AS INT) AS SettingValue
        FROM STRING_SPLIT(
            (SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''),
            '',''
        )
      )
)
SELECT 
    ld.LoadtagIdx,
    ld.TagNumber,
    o.OrderID,
    o.PartID,
    o.ControllerOrderID,
    o.SpecID,
    p.PlantId,
    ld.OperationNo,
    o.SpecID AS Description,
    CASE 
        WHEN m1.machineid IS NOT NULL THEN m1.machineid 
        ELSE m2.machineid 
    END AS MachineId,
    ld.SheetsPerLoad,
    IIF (
        (cte.PreviousOperationNo < 20 OR cte.PreviousOperationNo IS NULL),
        o.OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_10_Sheets'',
        o.OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_'' + CAST(cte.PreviousOperationNo AS varchar) + ''_'' + 
            (CASE WHEN m1.machineid IS NOT NULL THEN m1.machineid ELSE m2.machineid END)
    ) AS ItemPrimaryID,    
    cte.CommittedOperationLink, 
    cte.CommittedOperationNo, 
    cte.orderlink, 
    cte.opmachinelink, 
    cte.OPState, 
    cte.PreviousOperationNo, 
    cte.PreviousOperationLink,
    ls.stationidx,
    ls.Status
FROM OperationCTE cte
JOIN loadtag_data ld with (nolock) ON ld.loadtagidx = cte.orderlink
JOIN orders o with (nolock) ON o.orderlink = ld.loadtagidx
JOIN loadtag_station ls with (nolock) ON ls.stationidx = ld.stationidx
LEFT JOIN plant p with (nolock) ON p.plantlink = o.plantlink
LEFT JOIN machine m1 with (nolock) ON m1.arealink = ls.MachineLink
LEFT JOIN machine m2 with (nolock) ON m2.arealink = cte.opmachinelink
WHERE 
    (
        (
            (cte.PreviousOperationNo >= 20 AND ld.operationno = cte.PreviousOperationNo)
            OR 
            ((cte.PreviousOperationNo < 20 OR cte.PreviousOperationNo IS NULL) AND ld.operationno < 20)
        )
        AND (ls.Status IN (10, 15, 35, 75))
    )
ORDER BY ld.LoadtagIdx'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Bulksync Export';

UPDATE event_targets
SET eventclass = 'corr.export.user'
WHERE event_listener_id IN (
    SELECT id
    FROM event_listener
    WHERE entity_name = 'Users'
      AND event_name = 'CreateOrUpdate'
);

UPDATE event_listener_config
SET data = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) as SchFormID,
(Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
Operation.*
from machine with (nolock) 
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
join v_opEstimatedTimes on v_opEstimatedTimes.operationlink = operation.operationlink
where machine.AreaLink in (
    SELECT CAST([value] AS INT)
    FROM STRING_SPLIT(
        (SELECT TOP 1 Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''),
        '',''
    )
)
and Operation.opstate between 20 and 50
and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'CreateOrUpdate';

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
        ROW_NUMBER() OVER (PARTITION BY t.transactionlink ORDER BY t.transactionlink) AS SeqNumber
    FROM transact t with (nolock) 
    LEFT JOIN orders o with (nolock) ON o.orderlink = t.dataint2
    LEFT JOIN operation with (nolock) ON o.orderlink = operation.OrderLink 
        AND operation.OPLineupItemID = o.ControllerOrderID 
        AND operation.operationNo > t.dataint3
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

UPDATE event_listener_config
SET data = 'WITH OperationCTE AS (
    SELECT 
        operation.operationlink AS CommittedOperationLink, 
        operation.operationno AS CommittedOperationNo, 
        operation.orderlink, 
        operation.opmachinelink, 
        operation.OPState,
        (
            SELECT TOP 1 PrevOp.operationno 
            FROM operation PrevOp with (nolock) 
            WHERE PrevOp.orderlink = operation.orderlink 
              AND PrevOp.operationno < operation.operationno 
            ORDER BY PrevOp.operationno DESC
        ) AS PreviousOperationNo,
        (
            SELECT TOP 1 PrevOp.operationlink 
            FROM operation PrevOp with (nolock) 
            WHERE PrevOp.orderlink = operation.orderlink 
              AND PrevOp.operationno < operation.operationno 
            ORDER BY PrevOp.operationno DESC
        ) AS PreviousOperationLink
    FROM operation with (nolock) 
    WHERE operation.opstate BETWEEN 20 AND 50 
      AND operation.opmachinelink IN (
        SELECT CAST(value AS INT) AS SettingValue
        FROM STRING_SPLIT(
            (SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '',''
        )
      )
)
SELECT 
    ld.LoadtagIdx,
    ld.TagNumber,
    o.OrderID,
    o.PartID,
    o.ControllerOrderID,
    o.SpecID,
    p.PlantId,
    ld.OperationNo,
    o.SpecID AS Description,
    CASE 
        WHEN m1.machineid IS NOT NULL THEN m1.machineid 
        ELSE m2.machineid 
    END AS MachineId,
    ld.SheetsPerLoad,
    IIF (
        (cte.PreviousOperationNo < 20 OR cte.PreviousOperationNo IS NULL),
        o.OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_10_Sheets'',
        o.OrderID + ''-'' + ISNULL(NULLIF(PartID, ''''), ''0'') + ''_'' + CAST(cte.PreviousOperationNo AS varchar) + ''_'' + 
            (CASE WHEN m1.machineid IS NOT NULL THEN m1.machineid ELSE m2.machineid END)
    ) AS ItemPrimaryID,
    cte.CommittedOperationLink, 
    cte.CommittedOperationNo, 
    cte.orderlink, 
    cte.opmachinelink, 
    cte.OPState, 
    cte.PreviousOperationNo, 
    cte.PreviousOperationLink,
    ls.stationidx,
    ls.Status
FROM OperationCTE cte
JOIN loadtag_data ld with (nolock) ON ld.loadtagidx = cte.orderlink
JOIN orders o with (nolock) ON o.orderlink = ld.loadtagidx
JOIN loadtag_station ls with (nolock) ON ls.stationidx = ld.stationidx
LEFT JOIN plant p with (nolock) ON p.plantlink = o.plantlink
LEFT JOIN machine m1 with (nolock) ON m1.arealink = ls.MachineLink
LEFT JOIN machine m2 with (nolock) ON m2.arealink = cte.opmachinelink
WHERE 
    (
        (
            (cte.PreviousOperationNo >= 20 AND ld.operationno = cte.PreviousOperationNo)
            OR 
            ((cte.PreviousOperationNo < 20 OR cte.PreviousOperationNo IS NULL) AND ld.operationno < 20)
        )
        AND (ls.Status IN (10, 15, 35, 75, 77))
    )
ORDER BY ld.LoadtagIdx'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Bulksync Export';

UPDATE event_listener_query SET query = 
'WITH CTE AS (
    SELECT 
        Orders.OrderLink, 
        Operation.OperationLink, 
        Operation.OperationNo, 
        Orders.OrderID, 
        Orders.PartID,
        ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) AS SeqNumber,
        (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS opPrimaryID
    FROM Orders with (nolock) 
    JOIN Operation with (nolock) ON Orders.OrderLink = Operation.OrderLink
    WHERE Orders.OrderID IN (parameterPlaceholders)
)
SELECT 
    Orders.SpecID AS HdrDecription,
    Orders.OrderID AS HdrPrimaryID,
    CustID AS HdrCustomerID,
    Orders.CustPO AS HdrCustPO,
    (CASE 
        WHEN Orders.TrackingStatus = 70 THEN ''Complete''
        WHEN Orders.TrackingStatus = 253 THEN ''Cancelled''
        ELSE ''Committed''
    END) AS HdrStatus,
    Orders.OrderID AS OrderID,
    Plant.PlantID AS PlantId,
    Plant.PlantID AS HdrPlantID,
    Orders.OrderID AS HdrJobID,
    Orders.CustPO + ''-'' + Orders.SpecID AS LineDescription,
    Orders.LateProductionDateTime AS LineDueDateTime,
    Orders.TotalItemsRequired AS LineQty,
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) AS LinePrimaryID,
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
    (ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) + 1) AS CompPackPrimaryID,
    (Operation.FPiecesPlannedIn * Operation.NumberOut) AS CompQuantity,
    Operation.NumberOut AS CompManNumberOut,
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / 
        (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo))
    ) AS CompRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo) AS CompTooperation,
    Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(ISNULL(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID AS CompPrimaryID,
    CTE.opPrimaryID AS CompFromoperation,
    IIF(
        (CTE.SeqNumber = (MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))),
        Orders.OrderLink,
        NULL
    ) AS CompOrderLine,
    IIF(
        (CTE.SeqNumber = (MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo))),
        Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'') + ''_10_Sheets'',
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
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / 
        (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo))
    ) AS OpRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo) AS OpRouteTooperation,
    IIF(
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
    (Orders.OrderID + ''-'' + ISNULL(NULLIF(Orders.PartID, ''''), ''0'')) AS OpFormID,
    Plant.PlantID AS OpFacilityID,
    ''01'' AS OpCostCenterConfig,
    CTE.SeqNumber,
    MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo) AS MinSeqNumber,
    MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS MaxSeqNumber
FROM Orders with (nolock) 
JOIN Operation with (nolock) ON Orders.OrderLink = Operation.OrderLink
JOIN CTE ON Orders.OrderLink = CTE.OrderLink AND Operation.OperationLink = CTE.OperationLink
JOIN Grade with (nolock) ON Orders.GradeLink = Grade.GradeLink
JOIN Machine with (nolock) ON Operation.OPMachineLink = Machine.AreaLink
JOIN Plant with (nolock) ON Orders.PlantLink = Plant.PlantLink
JOIN Spec with (nolock) ON Orders.SpecLink = Spec.SpecLink
JOIN Customer with (nolock) ON Orders.ShipCustomerLink = Customer.CustomerLink
WHERE Orders.OrderID IN (parameterPlaceholders)
ORDER BY Orders.OrderLink, Operation.OperationNo'
WHERE name = 'order';

-- Step 1: Materialize the listeners into a temp table (without the sequence)
IF OBJECT_ID('tempdb..#listeners') IS NOT NULL DROP TABLE #listeners;
CREATE TABLE #listeners (
    event_listener_id INT,
    destination NVARCHAR(100)
);

INSERT INTO #listeners (event_listener_id, destination)
SELECT id, 'Bulksync Export'
FROM event_listener
WHERE entity_name = 'Customer' AND destination = 'Bulksync Export'
UNION ALL
SELECT id, 'Realtime Export'
FROM event_listener
WHERE entity_name = 'Customer' AND destination = 'Realtime Export';

-- Step 2: Insert into event_targets using NEXT VALUE FOR in a simple SELECT
INSERT INTO event_targets (
    
    event_listener_id,
    destination,
    type,
    attributes,
    cdate,
    mdate,
    format,
    eventclass
)
SELECT
    event_listener_id,
    'INTEG',
    'eflow',
    '{}',
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP,
    'JSON',
    'corr.update.customer'
FROM #listeners;

DROP TABLE #listeners;

-- Drop temp table if it exists
IF OBJECT_ID('tempdb..#temp_new_listener1') IS NOT NULL
    DROP TABLE #temp_new_listener1;

-- Create temp table
CREATE TABLE #temp_new_listener1(id INT);

-- Insert into import_event_listener and capture the new id
DECLARE @new_listener_id INT;

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
OUTPUT INSERTED.id INTO #temp_new_listener1(id)
VALUES
    ('Order', 'Import of Order Transaction', 'JSON.MES.Order.1', 0, 1, 'InitialSeed', '#00DD00', GETDATE(), GETDATE());

-- Or, if you want to use a variable:
-- SET @new_listener_id = SCOPE_IDENTITY();

-- Insert into import_event_handler using the new listener id
INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT
    id, 'CreateOrUpdate', 'Order', 'eflow', 'Import of Order Transaction', 'JSON.MES.Order.1', GETDATE(), GETDATE()
FROM #temp_new_listener1;

-- Drop temp table
DROP TABLE #temp_new_listener1;

-- Update for 'Realtime Export'
UPDATE elc
SET elc.data = 'select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock) 
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.custID <> '''') and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0)
     order by customer.CustomerLink'
FROM event_listener_config elc
INNER JOIN event_listener el
    ON elc.event_listener_id = el.id
WHERE el.entity_name = 'Customer'
  AND el.destination = 'Realtime Export';

-- Update for 'Bulksync Export'
UPDATE elc
SET elc.data = 'select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock) 
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.custID <> '''') and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink'
FROM event_listener_config elc
INNER JOIN event_listener el
    ON elc.event_listener_id = el.id
WHERE el.entity_name = 'Customer'
  AND el.destination = 'Bulksync Export';


 -- Create temp table for new listener IDs
IF OBJECT_ID('tempdb..#temp_new_listener2') IS NOT NULL DROP TABLE #temp_new_listener2;
CREATE TABLE #temp_new_listener2 (id INT);

-- Insert into import_event_listener and capture the new ID
INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
OUTPUT INSERTED.id INTO #temp_new_listener2(id)
VALUES
    ('RollStock', 'RollStock Receipts', 'JSON.CBSINTEG.ReceiveRollStock.1', 0, 1, 'InitialSeed', '#00DD00', GETDATE(), GETDATE());

-- Insert into import_event_handler using the new listener ID
INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
VALUES
    ((SELECT TOP 1 id FROM #temp_new_listener2), 'Receipt', 'RollStock', 'eflow', 'RollStock Receipts', 'JSON.CBSINTEG.ReceiveRollStock.1', GETDATE(), GETDATE());

-- Drop temp table
DROP TABLE #temp_new_listener2;

UPDATE event_targets
SET eventclass = 'corr.export.crewuser'
WHERE event_listener_id IN (
    SELECT id
    FROM event_listener
    WHERE entity_name = 'Crewusers'
      AND event_name = 'CreateOrUpdate'
);


UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3)
 and (isnull(WastReas.DataInt2301,0) = 0) and (WastReas.PlantLink > 0)
 Union
 select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) cross join plant with (nolock) where WasteCategory in (2, 3) and (isnull(WastReas.DataInt2301,0) = 0)
 and (WastReas.PlantLink < 0) and (plant.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Setuprunwastecode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (1)
 and (isnull(WastReas.DataInt2301,0) = 0) and (WastReas.PlantLink > 0)
 Union
 select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) cross join plant with (nolock) where WasteCategory in (1) and (isnull(WastReas.DataInt2301,0) = 0)
 and (WastReas.PlantLink < 0) and (plant.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener
    WHERE entity_name = 'Damagecode'
      AND event_name = 'CreateOrUpdate'
      AND destination = 'Realtime Export'
);

UPDATE event_listener_query
SET query = 'WITH CTE AS (
    SELECT 
        Orders.OrderLink, 
        Operation.OperationLink, 
        Operation.OperationNo, 
        Orders.OrderID, 
        Orders.PartID,
        ROW_NUMBER() OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Operation.OperationNo) AS SeqNumber,
        (Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(COALESCE(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) AS opPrimaryID
    FROM Orders with (nolock) 
    JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink 
    WHERE Orders.OrderID IN (parameterPlaceholders)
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
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo))) AS CompRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo) AS CompTooperation,
    Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(COALESCE(NULLIF(Orders.SplitNumber, ''''), ''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID AS CompPrimaryID,
    Orders.OrderID + ''-'' + COALESCE(NULLIF(Orders.PartID, ''''), ''0'') + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID AS CompDisplayID,
    CTE.opPrimaryID AS CompFromoperation,
    IIF (
        (CTE.SeqNumber = (MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))),
        Orders.OrderLink, 
        NULL
    ) AS CompOrderLine,
    IIF (
        (CTE.SeqNumber = (MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo))),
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
    FLOOR((Operation.FPiecesPlannedIn * Operation.NumberOut) / (LEAD(Operation.NumberOut) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo))) AS OpRouteRefQty,
    LEAD(CTE.opPrimaryID) OVER (PARTITION BY Orders.OrderID, Orders.PartID ORDER BY Orders.OrderLink, Operation.OperationNo) AS OpRouteTooperation,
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
    MIN(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo) AS MinSeqNumber,
    MAX(CTE.SeqNumber) OVER (PARTITION BY CTE.OrderID, CTE.PartID ORDER BY CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS MaxSeqNumber
FROM Orders with (nolock) 
JOIN operation with (nolock) ON Orders.Orderlink = Operation.OrderLink
JOIN CTE ON Orders.OrderLink = CTE.OrderLink AND operation.OperationLink = CTE.OperationLink
JOIN grade with (nolock) ON Orders.GradeLink = grade.GradeLink
JOIN machine with (nolock) ON operation.OPMachineLink = machine.AreaLink
JOIN plant with (nolock) ON orders.PlantLink = plant.PlantLink
JOIN spec with (nolock) ON orders.SpecLink = spec.SpecLink
JOIN Customer with (nolock) ON orders.ShipCustomerLink = customer.CustomerLink
WHERE Orders.OrderID IN (parameterPlaceholders)
ORDER BY Orders.OrderLink, Operation.OperationNo'
WHERE name = 'order';

UPDATE event_listener_query
SET query = 'WITH Settings AS (
    SELECT CAST([value] AS INT) AS SettingValue
    FROM STRING_SPLIT(
        (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
)
SELECT 
    AreaShft.AreaLink, 
    Plant.PlantID, 
    Machine.MachineID, 
    ''Shift Cycle Description'' AS ShiftDesc, 
    AreaShft.ShiftID, 
    AreaShft.CrewID,
    ''Shift Cycle Detail'' AS ShiftDetailDesc, 
    AreaShft.StartDateTime, 
    AreaShft.EndDateTime, 
    CrewSize,
    CASE WHEN ISNULL(AreaShft.DeletedFlag,0) = 0 THEN 1 ELSE 0 END AS isActive, 
    AreaShft.*
FROM AreaShft with (nolock) 
JOIN Machine with (nolock) ON Machine.AreaLink = AreaShft.AreaLink
JOIN Plant with (nolock) ON Plant.PlantLink = Machine.PlantLink
WHERE Machine.AreaLink IN (parameterPlaceholders)
  AND Machine.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
  AND (AreaShft.StartDateTime >= CAST(CAST(GETDATE() AS date) AS datetime))
  AND (AreaShft.StartDateTime <= DATEADD(DAY, 3, CAST(CAST(GETDATE() AS date) AS datetime)))
ORDER BY AreaShft.ShiftLink'
WHERE event_listener_id = (
    SELECT TOP 1 id FROM event_listener 
    WHERE entity_name = 'Machineshift' 
      AND event_name = 'adjustment' 
      AND destination = 'Realtime Export'
);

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
        WHERE Orders.OrderID IN (parameterPlaceholders)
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
    WHERE Orders.OrderID IN (parameterPlaceholders)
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
WHERE Orders.OrderID IN (parameterPlaceholders)
ORDER BY Orders.OrderID, Orders.PartID, operation.OperationNo, Orders.OrderLink, Operation.SplitNumber'
WHERE name = 'order';

UPDATE event_listener
SET groupname = 'OrderGroup', sequence = 1
WHERE entity_name = 'Customer' AND event_name = 'CreateOrUpdate' AND bulksync = 0;

UPDATE event_listener
SET groupname = 'OrderGroup', sequence = 2
WHERE entity_name = 'Order' AND event_name = 'CreateOrUpdate' AND bulksync = 0;

UPDATE event_listener_config
SET data = 'select transact.TransactionLink, Orders.OrderID, Plant.PlantID from transact with (nolock) 
join orders with (nolock) on transact.DataInt2 = Orders.OrderLink
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype in (300, 302) and Orders.pbsordertype in (1, 3) and Orders.ordertype in (0, 4, 5, 6)  
and (operation.CombinationLink = -1) and (transact.TransactionLink > parameterPlaceholders)
union
select transact.TransactionLink, Orders.OrderID, Plant.PlantID from transact with (nolock) 
join operation with (nolock) on operation.operationlink = transact.dataint2 
join orders with (nolock) on operation.OrderLink = Orders.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype = 801 and transact.objecttype = 1009 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (0, 4, 5, 6)  
and (operation.CombinationLink = -1) and (transact.TransactionLink > parameterPlaceholders)  
union
select transact.TransactionLink, Orders.OrderID, Plant.PlantID from transact with (nolock) 
join operation with (nolock) on operation.operationlink = transact.dataint1 
join orders with (nolock) on  operation.OrderLink = Orders.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype = 204 and transact.objecttype = 49 and transact.dataflt1 <> transact.dataflt3 and Orders.pbsordertype in (1, 3) 
and Orders.ordertype in (0, 4, 5, 6) 
and (operation.CombinationLink = -1) and (transact.TransactionLink > parameterPlaceholders)
order by transact.TransactionLink,Orders.OrderID'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Order'
  AND event_listener.event_name = 'CreateOrUpdate'
  AND event_listener.bulksync = 0;

UPDATE event_listener_config
SET data = 'select Transactionlink, Dataint1 from transact with (nolock) 
where transactiontype in (200, 201, 203, 204, 205, 209) 
and (transact.TransactionLink > parameterPlaceholders) order by transactionlink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'Changes'
  AND event_listener.bulksync = 0;

UPDATE event_listener_config
SET data = 'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock) 
where TransactionType = 206 
and (transact.TransactionLink > parameterPlaceholders) 
order by TransactionLink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Machineshift'
  AND event_listener.event_name = 'adjustment'
  AND event_listener.bulksync = 0;

UPDATE event_listener_config
SET data = 'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock) 
where TransactionType = 206 
and (transact.TransactionLink > parameterPlaceholders) 
order by TransactionLink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Downshift'
  AND event_listener.event_name = 'CreateOrUpdate'
  AND event_listener.bulksync = 0;

--OrderStatus

-- Drop temp table if it exists
IF OBJECT_ID('tempdb..#temp_new_listener_OrderStatus') IS NOT NULL
    DROP TABLE temp_new_listener_OrderStatus;

-- Create temp table
CREATE TABLE #temp_new_listener_OrderStatus(id INT);

-- Insert into import_event_listener and capture the new id
DECLARE @new_listener_id_OrderStatus INT;

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
OUTPUT INSERTED.id INTO #temp_new_listener_OrderStatus(id)
VALUES
    ('OrderStatus', 'Import of OrderStatus Transaction', 'JSON.MES.OrderStatus.1', 0, 1, 'InitialSeed', '#00DD00', GETDATE(), GETDATE());

-- Or, if you want to use a variable:
-- SET @new_listener_id = SCOPE_IDENTITY();

-- Insert into import_event_handler using the new listener id
INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT
    id, 'CreateOrUpdate', 'OrderStatus', 'eflow', 'Import of OrderStatus Transaction', 'JSON.MES.OrderStatus.1', GETDATE(), GETDATE()
FROM #temp_new_listener_OrderStatus;

-- Drop temp table
DROP TABLE #temp_new_listener_OrderStatus;

--PaperGrades

-- Drop temp table if it exists
IF OBJECT_ID('tempdb..#temp_new_listener_PaperGrades') IS NOT NULL
    DROP TABLE #temp_new_listener_PaperGrades;

-- Create temp table
CREATE TABLE #temp_new_listener_PaperGrades(id INT);

-- Insert into import_event_listener and capture the new id
DECLARE @new_listener_PaperGrades INT;

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
OUTPUT INSERTED.id INTO #temp_new_listener_PaperGrades(id)
VALUES
    ('PaperGrades', 'Import of PaperGrade Transaction', 'JSON.MES.PaperGrades.1', 0, 1, 'InitialSeed', '#00DD00', GETDATE(), GETDATE());

-- Or, if you want to use a variable:
-- SET @new_listener_id = SCOPE_IDENTITY();

-- Insert into import_event_handler using the new listener id
INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT
    id, 'CreateOrUpdate', 'PaperGrades', 'eflow', 'Import of PaperGrade Transaction', 'JSON.MES.PaperGrades.1', GETDATE(), GETDATE()
FROM #temp_new_listener_PaperGrades;

-- Drop temp table
DROP TABLE #temp_new_listener_PaperGrades;

--Ink

-- Drop temp table if it exists
IF OBJECT_ID('tempdb..#temp_new_listener_InkColorDef') IS NOT NULL
    DROP TABLE #temp_new_listener_InkColorDef;

-- Create temp table
CREATE TABLE #temp_new_listener_InkColorDef(id INT);

-- Insert into import_event_listener and capture the new id
DECLARE @new_listener_id_InkColorDef INT;

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
OUTPUT INSERTED.id INTO #temp_new_listener_InkColorDef(id)
VALUES
    ('InkColorDef', 'Import of Ink Color definition Transaction', 'JSON.MES.InkColorDef.1', 0, 1, 'InitialSeed', '#00DD00', GETDATE(), GETDATE());

-- Or, if you want to use a variable:
-- SET @new_listener_id = SCOPE_IDENTITY();

-- Insert into import_event_handler using the new listener id
INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT
    id, 'CreateOrUpdate', 'InkColorDef', 'eflow', 'Import of Ink Color definition Transaction', 'JSON.MES.InkColorDef.1', GETDATE(), GETDATE()
FROM #temp_new_listener_InkColorDef;

-- Drop temp table
DROP TABLE #temp_new_listener_InkColorDef;


--BoardGrade

-- Drop temp table if it exists
IF OBJECT_ID('tempdb..#temp_new_listener_BoardGrades') IS NOT NULL
    DROP TABLE #temp_new_listener_BoardGrades;

-- Create temp table
CREATE TABLE #temp_new_listener_BoardGrades(id INT);

-- Insert into import_event_listener and capture the new id
DECLARE @new_listener_id_BoardGrades INT;

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
OUTPUT INSERTED.id INTO #temp_new_listener_BoardGrades(id)
VALUES
    ('BoardGrades', 'Import of BoardGrades', 'JSON.MES.BoardGrades.1', 0, 1, 'InitialSeed', '#00DD00', GETDATE(), GETDATE());

-- Or, if you want to use a variable:
-- SET @new_listener_id = SCOPE_IDENTITY();

-- Insert into import_event_handler using the new listener id
INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT
    id, 'CreateOrUpdate', 'BoardGrades', 'eflow', 'Import of BoardGrades', 'JSON.MES.BoardGrades.1', GETDATE(), GETDATE()
FROM #temp_new_listener_BoardGrades;

-- Drop temp table
DROP TABLE #temp_new_listener_BoardGrades;

UPDATE event_listener
SET groupname = 'OrderGroup', sequence = 3
WHERE entity_name = 'Schedule' AND event_name = 'Changes' AND bulksync = 0;

-- Update for Crewusers
UPDATE elc
SET elc.data = 'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock) 
where TransactionType = 206 
and (transact.TransactionLink > parameterPlaceholders) 
order by TransactionLink'
FROM event_listener_config elc
INNER JOIN event_listener el
    ON elc.event_listener_id = el.id
WHERE el.event_name = 'CreateOrUpdate'
  AND el.entity_name = 'Crewusers'
  AND el.destination = 'Realtime Export';

-- Update for Plantshift
UPDATE elc
SET elc.data = 'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock) 
where TransactionType = 206 
and (transact.TransactionLink > parameterPlaceholders) 
order by TransactionLink'
FROM event_listener_config elc
INNER JOIN event_listener el
    ON elc.event_listener_id = el.id
WHERE el.event_name = 'CreateOrUpdate'
  AND el.entity_name = 'Plantshift'
  AND el.destination = 'Realtime Export';


-- Insert for Crewusers
INSERT INTO event_listener_query 
    (event_listener_id, name, query, description, cdate, mdate)
VALUES (
    (SELECT TOP 1 id FROM event_listener WHERE event_name = 'CreateOrUpdate' AND entity_name = 'Crewusers' AND destination = 'Realtime Export'),
    'crewusersupdate',
    'With Settings AS (
        SELECT CAST(value AS INT) AS SettingValue
        FROM STRING_SPLIT(
            (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
    )
    SELECT CrewID, CASE WHEN ISNULL(Areashft.Deletedflag,0) = 0 THEN 1 ELSE 0 END as isActive,
    plant.PlantID FROM Areashft with (nolock) 
    JOIN Machine with (nolock) ON Machine.AreaLink = Areashft.AreaLink 
    JOIN plant with (nolock) ON Machine.PlantLink = plant.PlantLink 
    WHERE Areashft.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
    AND Areashft.AreaLink IN (parameterPlaceholders)
    GROUP BY AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID 
    ORDER BY Areashft.CrewID',
    'Export of Crew Users',
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP
);

-- Insert for Plantshift
INSERT INTO event_listener_query 
    (event_listener_id, name, query, description, cdate, mdate)
VALUES ((SELECT TOP 1 id FROM event_listener WHERE event_name = 'CreateOrUpdate' AND entity_name = 'Plantshift' AND destination = 'Realtime Export'),
    'plantshiftupdate',
    'With Settings AS (
        SELECT CAST(value AS INT) AS SettingValue
        FROM STRING_SPLIT(
            (SELECT STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
    )
    SELECT ShiftID, CASE WHEN ISNULL(AreaShft.DeletedFlag,0) = 0 THEN 1 ELSE 0 END as isActive,
    plant.PlantID, CAST(MIN(AreaShft.StartDateTime) as time) as StartDate,
    CAST(MIN(AreaShft.EndDateTime) as time) as EndDate 
    FROM Areashft with (nolock) 
    JOIN Machine with (nolock) ON Machine.AreaLink = Areashft.AreaLink 
    JOIN plant with (nolock) ON Machine.PlantLink = plant.PlantLink
    WHERE Areashft.AreaLink IN (SELECT SettingValue FROM Settings with (nolock))
    AND Areashft.AreaLink IN (parameterPlaceholders)
    GROUP BY AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID 
    ORDER BY Areashft.ShiftID',
    'Export of Plant Shift',
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP
);

-- Update batch size for Order CreateOrUpdate event listener
UPDATE event_listener
SET batch_size = 1000
WHERE entity_name = 'Schedule'
  AND event_name = 'CreateOrUpdate'
  AND destination = 'Realtime Export';