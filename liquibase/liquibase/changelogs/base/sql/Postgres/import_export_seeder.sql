-- -------------------------------------------------------------
-- Export Seeder
-- -------------------------------------------------------------
CREATE TEMP TABLE temp_new_listener(id INT);

WITH new_ids AS(
INSERT INTO "event_listener" 
    ("id", "event_name", "entity_name", "destination", "description", "frequency", "batch_size", "lastscantime", "status", "is_active", "cdate", "mdate", "groupname", "sequence", "run_status", "nap_time", "bulksync") 
    VALUES 
    (nextval('event_listener_id_seq'), 'plants', 'plants', 'bulksync', 'Bulk Sync Export for plants', '0/20 * * * * ?', 50, 0, 0, 'f', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'Group1', 1, 0, 10,'t'),
    (nextval('event_listener_id_seq'), 'plants', 'plants', 'realtimesync', 'Real time Export for plants', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'machines', 'machines', 'bulksync', 'Bulk Sync Export for machines', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-11 12:42:52.026189','2025-03-11 12:42:52.026189', 'Group1', 2, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'machines', 'machines', 'realtimesync', 'Real time Export for machines', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-11 12:45:06.424774', '2025-03-11 12:45:06.424774', 'none', 0, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'users', 'users', 'bulksync', 'Bulk Sync Export for users', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-17 10:42:38.448231','2025-03-17 10:42:38.448231', 'Group1', 3, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'users', 'users', 'realtimesync', 'Real time Export for users', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-17 10:42:38.448231', '2025-03-17 10:42:38.448231', 'none', 0, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'downidlereasoncode', 'bulksync', 'Bulk Sync Export for opcodereason', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'Group1', 5, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'downidlereasoncode', 'realtimesync', 'Real time Export for opcodereason', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'none', 0, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'setuprunwastecode', 'bulksync', 'Bulk Sync Export for SetupRunWasteCode', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'Group1', 6, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'setuprunwastecode', 'realtimesync', 'Real time Export for SetupRunWasteCode', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'none', 0, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'damagecode', 'bulksync', 'Bulk Sync Export for DamageCode', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'Group1', 7, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'damagecode', 'realtimesync', 'Real time Export for DamageCode', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'none', 0, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'order', 'bulksync', 'Bulk Sync Export for Order', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 14, 0 ,10, 't'),
    (nextval('event_listener_id_seq'), 'process', 'order', 'realtimesync', 'Real time Export for Order', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'opcode', 'bulksync', 'Bulk Sync Export for OpCode', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'Group1', 4, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'opcode', 'realtimesync', 'Real time Export for OpCode', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'none', 0, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'customer', 'bulksync', 'Bulk Sync Export for Customer', '0/20 * * * * ?', 50, 0, 0, 'f',CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 13, 0, 10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'customer', 'realtimesync', 'Real time Export for Customer', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'schedule', 'bulksync', 'Bulk Sync Export for Schedules', '0/20 * * * * ?', 100, 0, 0, 'f',CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 15, 0, 10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'schedule', 'realtimesync', 'Real time Export for Schedules', '0 0/15 * * * ?', 100, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'plantshift', 'bulksync', 'Bulk Sync Export for PlantShift', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'Group1', 8, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'plantshift', 'realtimesync', 'Real time Export for PlantShift', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'MachineShiftGroup', 1, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'crewusers', 'bulksync', 'Bulk Sync Export for CrewUsers', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'Group1', 9, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'crewusers', 'realtimesync', 'Real time Export for CrewUsers', '0/20 * * * * ?', 1, 0, 0, 'f', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'MachineShiftGroup', 2, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'process', 'machineshift', 'bulksync', 'Bulk Sync Export for MachineShift', '0/20 * * * * ?', 50, 0, 0, 'f','2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'Group1', 10, 0,10,'t'),
    (nextval('event_listener_id_seq'), 'process', 'machineshift', 'realtimesync', 'Real time Export for MachineShift', '0 0 0 * * ?', 1, 0, 0, 'f', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'none', 0, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'adjustment', 'machineshift', 'realtimesync', 'Real time Export for MachineShift Adjustment', '0/20 * * * * ?', 20, 0, 0, 'f', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'MachineShiftGroup', 3, 0,0,'f'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'InventoryBalance', 'Bulksync Export', 'Bulk Sync Export for Inventory Balance', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 15, 0 , 2000, 't'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'InventoryBalance', 'Realtime Export', 'Real time Export for Inventory Balance', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'Downshift', 'Bulksync Export', 'Bulk Sync Export for DownShift', '0/20 * * * * ?', 50, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BulkSync Group', 11, 0, 2000,'t'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'Downshift', 'Realtime Export', 'Real time Export for DownShift', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'Downtime', 'Bulksync Export', 'Bulk Sync Export for DownTime', '0/20 * * * * ?', 50, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BulkSync Group', 12, 0, 2000,'t'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'Downtime', 'Realtime Export', 'Real time Export for DownTime', '0 0 0 * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0, 'f'),
    (nextval('event_listener_id_seq'), 'Changes', 'Schedule', 'Realtime Export', 'Real time Export for Schedule changes', '0/20 * * * * ?', 1000, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'Supplier', 'Bulksync Export', 'Bulk Sync Export for Supplier', '0/20 * * * * ?', 50, 0, 0, 'f',CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 13, 0, 10,'t'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'Supplier', 'Realtime Export', 'Real time Export for Supplier', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'NewInvoice', 'Invoice', 'New Invoice', 'Export of New Invoices', '0/20 * * * * ?', 20, 0, 0, false, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0, false),
    (nextval('event_listener_id_seq'), 'FailedInvoice', 'Invoice', 'Failed Invoice', 'Export of Failed Invoices', '0/20 * * * * ?', 20, 0, 0, false, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0, false),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'FinishedGoods', 'Bulksync Export', 'Bulk Sync Export for FinishedGoods', '0/20 * * * * ?', 50, 0, 0, 'f',CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 13, 0, 10,'t'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'FinishedGoods', 'Realtime Export', 'Real time Export for FinishedGoods', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'SalesOrder', 'Bulksync Export', 'Bulk Sync Export for SalesOrder', '0/20 * * * * ?', 50, 0, 0, 'f',CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 13, 0, 10,'t'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'SalesOrder', 'Realtime Export', 'Real time Export for SalesOrder', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f') ,
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ItemSpec', 'Bulk Export', 'Bulk Sync Export for ItemSpec', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f') ,
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ItemSpec', 'Real time Export', 'Real time Export for ItemSpec', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ProductionOrder', 'Bulk Export', 'Bulk Export Production Order', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ProductionOrder', 'Real time Export', 'Real time Export Production Order', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f')
    
    RETURNING id
)

INSERT INTO temp_new_listener(id)
SELECT id FROM new_ids;


INSERT INTO "event_listener_config" 
("id", "event_listener_id", "event_type", "data", "api_url", "api_key", "api_secret", "other_attributes", "cdate", "mdate") 
VALUES 
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'query', 'Select Plantlink, PlantID, PlantName, 
                (select 
                    case 
                    when setting is not null then IIF(setting = ''Metric'', ''true'', ''false'') 
                    else IIF(defaultvalue = ''Metric'', ''true'', ''false'')   
                    end UnitSetting 
                 from configsettingsrecdict rd with (nolock) 
                 left join configsettings cs with (nolock) on cs.item = rd.item 
                 where rd.item like ''%Units of Measure%''
                ) MetricIndicator
                from Plant with (nolock) where (plantlink > 0) order by Plant.Plantlink', NULL, NULL, NULL, NULL, '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 1 LIMIT 1), 'query', 'Select Plantlink, PlantID, PlantName, 
                (select 
                    case 
                    when setting is not null then IIF(setting = ''Metric'', ''true'', ''false'') 
                    else IIF(defaultvalue = ''Metric'', ''true'', ''false'')   
                    end UnitSetting 
                 from configsettingsrecdict rd with (nolock)  
                 left join configsettings cs with (nolock) on cs.item = rd.item 
                 where rd.item like ''%Units of Measure%''
                ) MetricIndicator
                from Plant with (nolock) where (isnull(DataInt2302,0) = 0)  and (plantlink > 0) order by Plant.Plantlink', NULL, NULL, NULL, NULL, '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281'),
(nextval('event_listener_config_id_seq'),(SELECT id FROM temp_new_listener OFFSET 2 LIMIT 1), 'query', 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription, (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) and (m.PlantLink > 0) and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1) order by m.AreaLink',
                NULL, NULL, NULL, NULL, '2025-03-11 14:12:08.230907', '2025-03-11 14:12:08.230907'),
(nextval('event_listener_config_id_seq'),(SELECT id FROM temp_new_listener OFFSET 3 LIMIT 1), 'query', 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription, (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) and (isnull(m.DataInt2302, 0) = 0) and (m.PlantLink > 0) and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1) order by m.AreaLink',
                NULL, NULL, NULL, NULL, '2025-03-11 14:13:29.23529', '2025-03-11 14:13:29.23529'),
(nextval('event_listener_config_id_seq'),(SELECT id FROM temp_new_listener OFFSET 4 LIMIT 1), 'query', 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag, u.UserID, p.PlantID, u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (isnull(u.DeletedFlag, 0) = 0) and (u.PlantLink > 0) and (u.UserLink > 0) order by u.UserLink',
                NULL, NULL, NULL, NULL, '2025-03-17 10:55:27.249576', '2025-03-17 10:55:27.249576'),
(nextval('event_listener_config_id_seq'),(SELECT id FROM temp_new_listener OFFSET 5 LIMIT 1), 'query', 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag , u.UserID, p.PlantID, u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (isnull(u.DataInt2305, 0) = 0) and (isnull(u.DeletedFlag, 0) = 0) and (u.PlantLink > 0) and (u.UserLink > 0) order by u.UserLink',
                NULL, NULL, NULL, NULL, '2025-03-17 10:55:27.249576', '2025-03-17 10:55:27.249576'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 6 LIMIT 1), 'query', 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.* , case 	when ISNULL(s.deletedflag,0) = 0 then 1 	else 0 	end as isActive from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (s.PlantLink > 0) and (s.StopReasonLink > 0) and (isnull(s.deletedflag,0) = 0) order by s.StopReasonLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 7 LIMIT 1), 'query', 
    'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*, case 	when ISNULL(s.deletedflag,0) = 0 then 1 	else 0 	end as isActive from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (isnull(s.dataint2301,0) = 0) and (s.PlantLink > 0) and (s.StopReasonLink > 0) and (isnull(s.deletedflag,0) = 0) order by s.StopReasonLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 8 LIMIT 1), 'query', 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.* , case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3) and (isnull(WastReas.deletedflag,0) = 0) and (WastReas.WasteReasonLink > 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 9 LIMIT 1), 'query', 
    'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*, case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3) and (isnull(WastReas.deletedflag,0) = 0) and (isnull(WastReas.DataStr2301,0) = 0) and (WastReas.WasteReasonLink > 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 10 LIMIT 1), 'query', 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*, case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (1) and (isnull(WastReas.deletedflag,0) = 0) and (WastReas.WasteReasonLink > 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 11 LIMIT 1), 'query', 
    'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*, case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (1) and (isnull(WastReas.deletedflag,0) = 0) and (isnull(WastReas.DataStr2301,0) = 0) and (WastReas.WasteReasonLink > 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 12 LIMIT 1), 'query', 'select Distinct OrderID, Plant.PlantID from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where Orders.trackingstatus < 70 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (4, 5, 6)  
and (operation.CombinationLink = -1) 
order by Orders.OrderID', NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 13 LIMIT 1), 'query', 'select distinct transactionlink, dataint2, Orders.OrderLink, Orders.OrderID, Plant.PlantID from transact with (nolock)  
join orders with (nolock) on transact.DataInt2 = Orders.OrderLink
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype = 300 and Orders.trackingstatus < 70 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (4, 5, 6)  
and (operation.CombinationLink = -1) order by Orders.OrderID', NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 14 LIMIT 1), 'query', 'select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId, opcode.ReportCategoryID, opcode.* from opcode with (nolock) join plant with (nolock) on opcode.PlantLink = plant.PlantLink where (OpcodeLink > 0) order by Opcode.OpcodeLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 15 LIMIT 1), 'query', 
    'select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId, opcode.ReportCategoryID, opcode.* from opcode with (nolock) join plant with (nolock) on opcode.PlantLink = plant.PlantLink where (isnull(opcode.DataInt2301,0) = 0) and (OpcodeLink > 0) order by Opcode.OpcodeLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 16 LIMIT 1), 'query', 
    'select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.BillToLink is null) and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink',
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 17 LIMIT 1), 'query', 
    'select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.BillToLink is null) and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink',
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 18 LIMIT 1), 'query', 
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
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 19 LIMIT 1), 'query', 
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
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 20 LIMIT 1), 'query', 'SELECT ShiftID, case when ISNULL(AreaShft.DeletedFlag,0) = 0 then 1 else 0 end as isActive, plant.PlantID, CAST(Min(AreaShft.StartDateTime) as time) as StartDate, CAST(Min(AreaShft.EndDateTime) as time) as EndDate FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') Group By AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID order by Areashft.ShiftID',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 21 LIMIT 1), 'query', 
    'SELECT ShiftID, case when ISNULL(AreaShft.DeletedFlag,0) = 0 then 1 else 0 end as isActive, plant.PlantID, CAST(Min(AreaShft.StartDateTime) as time) as StartDate, CAST(Min(AreaShft.EndDateTime) as time) as EndDate FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') Group By AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID order by Areashft.ShiftID',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 22 LIMIT 1), 'query', 'SELECT CrewID, case when ISNULL(Areashft.Deletedflag,0) = 0 then 1 else 0 end as isActive , plant.PlantID FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') Group By AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID order by Areashft.CrewID',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 23 LIMIT 1), 'query', 
    'SELECT CrewID, case when ISNULL(Areashft.Deletedflag,0) = 0 then 1 else 0 end as isActive , plant.PlantID FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') Group By AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID order by Areashft.CrewID',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 24 LIMIT 1), 'query', 'select Areashft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc, Areashft.ShiftID, Areashft.CrewID, ''Shift Cycle Detail'' as ShiftDetailDesc, Areashft.StartDateTime, Areashft.EndDateTime, CrewSize, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive, Areashft.* from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join Plant with (nolock) on Plant.PlantLink = Machine.PlantLink where Machine.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and (Areashft.EndDateTime > getdate()) order by Areashft.ShiftLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 25 LIMIT 1), 'query', 
    'select AreaShft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc, Areashft.ShiftID, Areashft.CrewID, ''Shift Cycle Detail'' as ShiftDetailDesc, Areashft.StartDateTime, Areashft.EndDateTime, CrewSize, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive, Areashft.* from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join Plant with (nolock) on Plant.PlantLink = Machine.PlantLink where Machine.AreaLink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and (AreaShft.StartDateTime >= CAST(CAST(GETDATE() AS date) AS datetime)) and (AreaShft.StartDateTime <= CONVERT(datetime, DATEDIFF(DAY, -3, GETDATE()))) order by Areashft.ShiftLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 26 LIMIT 1), 'query', 
    'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock) where TransactionType = 206 order by TransactionLink',
                NULL, NULL, NULL, NULL, '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818'),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 27 LIMIT 1), 'query', 'WITH OperationCTE AS (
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
      and operation.opmachinelink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'')
)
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
JOIN loadtag_station ls  with (nolock) ON ls.stationidx = ld.stationidx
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
order by ld.LoadtagIdx', NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 28 LIMIT 1), 'query', 'WITH InventoryBalance AS (select o.OrderID, 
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
order by transactionlink', NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 29 LIMIT 1), 'query', 
'select ''S'' + cast(areashft.ShiftLink as varchar) as PrimaryID, ''Down Shift'' as Description, Areashft.StartDateTime, Areashft.EndDateTime, 
Machine.MachineID, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive , Areashft.* 
from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink where Areashft.EndDateTime > getdate() and Areashft.ActiveShift = 0 
Order by Areashft.ShiftLink',
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 30 LIMIT 1), 'query', 
    'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock) where TransactionType = 206 order by TransactionLink',
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 31 LIMIT 1), 'query', 
'select ''D'' + cast(machdown.StopPeriodLink as varchar) as PrimaryID, stopreas.codedesc as Description, 
 machdown.PeriodStartDateTime as StartDateTime, machdown.PeriodEndDateTime as EndDateTime, machine.MachineID, 
 machdown.*, case when ISNULL(machdown.deletedflag,0) = 0 then 1 else 0 end as isActive from machdown with (nolock)  
 join machine with (nolock) on machine.arealink = machdown.arealink join stopreas with (nolock) on stopreas.stopreasonlink = machdown.stopreasonlink 
 where machdown.arealink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') 
 and periodenddatetime > getdate() and scheduleddown = 1 Order by machdown.StopPeriodLink',
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 32 LIMIT 1), 'query', 
    'select ''D'' + cast(machdown.StopPeriodLink as varchar) as PrimaryID, stopreas.codedesc as Description, 
    machdown.PeriodStartDateTime as StartDateTime, machdown.PeriodEndDateTime as EndDateTime, machine.MachineID, machdown.*, 
    case when ISNULL(machdown.deletedflag,0) = 0 then 1 else 0 end as isActive 
    from machdown with (nolock) join machine with (nolock) on machine.arealink = machdown.arealink join stopreas with (nolock) on stopreas.stopreasonlink = machdown.stopreasonlink 
    where machdown.arealink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') 
    and (machdown.periodstartdatetime >= CAST(CAST(GETDATE() AS date) AS datetime)) 
    and (machdown.periodstartdatetime <= CONVERT(datetime, DATEDIFF(DAY, -3, GETDATE()))) and scheduleddown = 1 Order by machdown.StopPeriodLink',
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 33 LIMIT 1), 'query', 
    'select Transactionlink, Dataint1 from transact with (nolock) where transactiontype in (200, 201, 203, 204, 205, 209) order by transactionlink', 
    NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 34 LIMIT 1), 'query', 
    'select * from supplier with (nolock)       
     where (supplierLink > 0) and (isnull(deletedflag,0) = 0) 
     order by SupplierLink',
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), (SELECT id FROM temp_new_listener OFFSET 35 LIMIT 1), 'query', 
    'select * from supplier with (nolock)       
     where (supplierLink > 0) and (isnull(DataInt2305, 0) = 0) 
     order by supplierLink',
                NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 36 LIMIT 1), 
     'query', 
     'select * from Invoice with (nolock) where HostTransferFlag = 0 and (MarkAsVoid = 0 OR MarkAsVoid IS NULL) AND BilledFlag = 1 order by InvoiceLink ',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

    (nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 37 LIMIT 1), 
     'query', 
     'select * from Invoice with (nolock) where HostTransferFlag = 128 and (MarkAsVoid = 0 OR MarkAsVoid IS NULL) AND BilledFlag = 1 order by InvoiceLink ',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 38 LIMIT 1), 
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
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

    (nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 39 LIMIT 1), 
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
ORDER BY t.TransactionLink ',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 40 LIMIT 1), 
     'query', 
     'SELECT * FROM sales with (nolock) order by SalesLink ',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 41 LIMIT 1), 
     'query', 
     'SELECT * FROM sales with (nolock) WHERE DataInt2305 = 0 order by SalesLink',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 42 LIMIT 1), 
     'query', 
     'SELECT DISTINCT pr.ProductLink
FROM ProductRevision pr WITH (NOLOCK)
JOIN DeliverySpec ds WITH (NOLOCK) ON ds.ProductRevisionLink = pr.ProductRevisionLink
JOIN Estimate es WITH (NOLOCK) ON es.DeliverySpecLink = ds.DeliverySpecLink
AND es.Status = 3 order by pr.ProductLink ',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 43 LIMIT 1), 
     'query', 
     'SELECT DISTINCT pr.ProductLink
FROM ProductRevision pr WITH (NOLOCK)
JOIN DeliverySpec ds WITH (NOLOCK) ON ds.ProductRevisionLink = pr.ProductRevisionLink
JOIN Estimate es WITH (NOLOCK) ON es.DeliverySpecLink = ds.DeliverySpecLink
AND es.Status = 3 and (isnull(es.DataInt2303, 0) = 0) order by pr.ProductLink',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 44 LIMIT 1), 
     'query', 
     'SELECT DISTINCT o.OrderLink, tr.DataInt2, tr.TransactionLink
FROM transact tr WITH (NOLOCK)
JOIN Orders o WITH (NOLOCK) ON o.OrderLink = tr.DataInt2 where o.pbsordertype in (1, 3)  order by tr.TransactionLink ',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),     

(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM temp_new_listener OFFSET 45 LIMIT 1), 
     'query', 
     'SELECT DISTINCT o.OrderLink, tr.DataInt2, tr.TransactionLink
FROM transact tr WITH (NOLOCK)
JOIN Orders o WITH (NOLOCK) ON o.OrderLink = tr.DataInt2 where o.pbsordertype in (1, 3) AND tr.TransactionLink > {CorrSuiteIntg;ExportProductionOrder}  order by tr.TransactionLink  ',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);     



INSERT INTO "event_targets" 
("id", "event_listener_id", "destination", "type", "attributes", "cdate", "mdate", "format", "eventclass") 
VALUES 
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'BOD', 'corr.export.plants'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 1 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'BOD', 'corr.export.plants'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 2 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-11 14:30:11.411595', '2025-03-11 14:30:11.411595', 'BOD', 'corr.export.machines'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 3 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-11 14:31:05.014097', '2025-03-11 14:31:05.014097', 'BOD', 'corr.export.machines'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 4 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-17 11:05:06.968902', '2025-03-17 11:05:06.968902', 'BOD', 'corr.export.users'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 5 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-17 11:05:06.968902', '2025-03-17 11:05:06.968902', 'BOD', 'corr.export.users'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 6 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.downidlereason'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 7 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.downidlereason'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 8 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.setuprunwastecode'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 9 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.setuprunwastecode'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 10 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.damagecode'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 11 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.damagecode'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 12 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.orders'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 13 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.orders'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 14 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.opcode'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 15 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.opcode'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 16 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessCustomerPartyMaster.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.customer'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 16 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.customer'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 17 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessCustomerPartyMaster.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.customer'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 17 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.customer'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 18 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.NotifySchedule.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.schedule'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 19 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.NotifySchedule.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.schedule'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 20 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.plantshift'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 21 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.plantshift'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 22 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.crewusers'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 23 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.crewusers'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 24 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.machineshift'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 25 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.machineshift'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 26 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-18 12:54:52.939818', '2025-03-18 12:54:52.939818', 'BOD', 'corr.export.machineshift'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 27 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessInventoryBalance.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.invbal'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 28 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessInventoryBalance.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.invbal'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 29 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessMaintenanceOrder.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.downshift'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 30 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessMaintenanceOrder.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.downshift'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 31 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessMaintenanceOrder.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.downtime'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 32 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessMaintenanceOrder.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.downtime'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 33 LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.NotifySchedule.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.schedulechange'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 34 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.supplier'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 35 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.supplier'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 36 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.create.invoice'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 37 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.create.invoice'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 38 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.create.finishedgoods'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 39 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.create.finishedgoods'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 40 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.create.salesorder'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 41 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.create.salesorder'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 42 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.itemspec'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 43 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.itemspec'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 44 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.productionorder'),
(nextval('event_targets_id_seq'), (SELECT id FROM temp_new_listener OFFSET 45 LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.productionorder');


INSERT INTO "event_listener_query" 
("id", "event_listener_id", "name", "query", "description", "cdate", "mdate") 
VALUES 
(nextval('event_listener_query_id_seq'), (SELECT id FROM temp_new_listener OFFSET 12 LIMIT 1), 'order', 'with CTE as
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
Orders.OrderID as OrderID,
plant.PlantID as PlantId,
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
order by Orders.OrderLink,operation.OperationNo', 'Export of Production Orders', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

(nextval('event_listener_query_id_seq'), (SELECT id FROM temp_new_listener OFFSET 12 LIMIT 1), 'item', 'with CTE as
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
order by Orders.OrderLink,operation.OperationNo', 'Export of Item Master', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

(nextval('event_listener_query_id_seq'), (SELECT id FROM temp_new_listener OFFSET 13 LIMIT 1), 'order', 'with CTE as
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
order by Orders.OrderLink,operation.OperationNo', 'Export of Production Orders', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),

(nextval('event_listener_query_id_seq'), (SELECT id FROM temp_new_listener OFFSET 13 LIMIT 1), 'item', 'with CTE as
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
order by Orders.OrderLink,operation.OperationNo', 'Export of Item Master', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM temp_new_listener OFFSET 26 LIMIT 1), 'machineshiftadjustment',
    'select AreaShft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc, areashft.shiftid, areashft.crewid, ''Shift Cycle Detail'' as shiftdetaildesc, areashft.startdatetime, areashft.enddatetime, crewsize, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive, areashft.* from areashft with (nolock) join machine with (nolock) on machine.arealink = areashft.arealink join plant with (nolock) on Plant.plantlink = machine.plantlink where machine.AreaLink in (parameterPlaceholders) and (areashft.StartDateTime >= CAST(CAST(GETDATE() AS date) AS datetime)) and (areashft.StartDateTime <= CONVERT(datetime, DATEDIFF(DAY, -3, GETDATE()))) order by Areashft.ShiftLink',
    'Export of Machine Shift Adjustments', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM temp_new_listener OFFSET 30 LIMIT 1), 'downshift',
    'select ''S'' + cast(Areashft.ShiftLink as varchar) as PrimaryID, ''Down Shift'' as Description, Areashft.StartDateTime, Areashft.EndDateTime, Machine.MachineID, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive , Areashft.* from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink where Areashft.EndDateTime > getdate() and Areashft.ActiveShift = 0 and Machine.AreaLink in (parameterPlaceholders) Order by Areashft.ShiftLink',
    'Export of DownShifts', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM temp_new_listener OFFSET 33 LIMIT 1), 'schedulechange', 'select Orders.LateProductionDateTime as DueDateTime,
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
order by opmachinelink, oplineupindex', 'Export of Schedule Changes', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

DROP TABLE temp_new_listener;


With listeners AS (
    SELECT
        (select nextval('event_targets_id_seq')) AS new_id,
        id AS event_listener_id,
        'Bulksync Export' AS destination
    FROM event_listener
    WHERE entity_name = 'Customer' AND destination = 'Bulksync Export'
    
    UNION ALL
    
    SELECT
        (select nextval('event_targets_id_seq')) AS new_id,
        id AS event_listener_id,
        'Realtime Export' AS destination
    FROM event_listener
    WHERE entity_name = 'Customer' AND destination = 'Realtime Export'
)
INSERT INTO event_targets (
    id,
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
    new_id,
    event_listener_id,
    'INTEG',
    'eflow',
    '{}',
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP,
    'JSON',
    'corr.update.customer'
FROM listeners;


WITH max_ids AS (
    SELECT 
        COALESCE(MAX(id), 0) AS max_event_listener_id,
        (SELECT COALESCE(MAX(id), 0) FROM import_event_handler) AS max_event_handler_id
    FROM import_event_listener
),
new_listener AS (
    SELECT 
        nextval('import_event_listener_id_seq') AS new_listener_id,
        'Invoice' AS name,
        'Acknowledge Invoice' AS description,
        'JSON.CBSINTEG.AcknowledgeInvoice.1' AS topic_name
    FROM max_ids
),
inserted_listener AS (
    INSERT INTO import_event_listener (
        id, name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate
    )
    SELECT 
        new_listener_id,
        name,
        description,
        topic_name,
        TRUE,
        TRUE,
        'InitialSeed',
        '#00DD00',
        CURRENT_TIMESTAMP,
        CURRENT_TIMESTAMP
    FROM new_listener
    RETURNING id, name
),
new_handler AS (
    SELECT
        nextval('import_event_handler_id_seq') AS new_handler_id,
        id AS listener_id,
        name
    FROM inserted_listener, max_ids
)
INSERT INTO import_event_handler (
    id, import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate
)
SELECT
    new_handler_id,
    listener_id,
    'acknowledge',
    LOWER(name),
    'eflow',
    'AcknowledgeInvoice',
    'JSON.CBSINTEG.AcknowledgeInvoice.1',
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP
FROM new_handler;

WITH max_ids AS (
    SELECT 
        COALESCE(MAX(id), 0) AS max_event_listener_id,
        (SELECT COALESCE(MAX(id), 0) FROM import_event_handler) AS max_event_handler_id
    FROM import_event_listener
),
new_listeners AS (
    SELECT 
        nextval('import_event_listener_id_seq') AS new_listener_id,
        name,
        description,
        topic_name
    FROM (
        SELECT 'SalesOrder' AS name, 'Release Held SalesOrder' AS description, 'JSON.CBSINTEG.ERPReleaseSalesOrder.1' AS topic_name        
    ) base_data,
    max_ids
),
inserted_listeners AS (
    INSERT INTO import_event_listener (
        id, name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate
    )
    SELECT 
        new_listener_id,
        name,
        description,
        topic_name,
        FALSE,
        TRUE,
        'InitialSeed',
        '#00DD00',
        CURRENT_TIMESTAMP,
        CURRENT_TIMESTAMP
    FROM new_listeners
    RETURNING id, name
),
new_handlers AS (
    SELECT
        nextval('import_event_handler_id_seq') AS new_handler_id,
        id AS listener_id,
        name
    FROM inserted_listeners,
    max_ids
)
INSERT INTO import_event_handler (
    id, import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate
)
SELECT
    new_handler_id,
    listener_id,
    'update',
    LOWER(name),
    'eflow',
    'Release Held SalesOrder',
    CASE 
        WHEN name = 'SalesOrder' THEN 'JSON.CBSINTEG.ERPReleaseSalesOrder.1'        
    END,
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP
FROM new_handlers;

-- -------------------------------------------------------------
-- Import Seeder
-- ------------------------------------------------------------

CREATE TEMP TABLE temp_new_listener(id INT);

With new_ids AS(
INSERT INTO "import_event_listener" 
    ("id", "name", "description", "topic_name", "is_acknowledgement", "is_active", "tag", "color", "cdate", "mdate") 
    VALUES 
    (nextval('import_event_listener_id_seq'), 'ItemReceipts', 'Import of material(Pallet) creation', '*.MIS.ProcessReceiveItem.*', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    (nextval('import_event_listener_id_seq'), 'MaterialTransaction', 'Import of Material Transaction', '*.MIS.ProcessMaterialTransactionCommand.*', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    (nextval('import_event_listener_id_seq'), 'MachineProgress', 'Import of Machine Progress', '*.MIS.ProcessMachineProgressCommand.*', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    (nextval('import_event_listener_id_seq'), 'MachineTransaction', 'Import of Machine Transaction', '*.MIS.ProcessMachineTransactionCommand.*', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),    
    (nextval('import_event_listener_id_seq'), 'AcknowledgeField', 'Acknowledgement of fields export', '*.MIS.AcknowledgeField.*', 't', 't', 'Acknowledgement', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	(nextval('import_event_listener_id_seq'), 'AcknowledgeCustomer', 'Acknowledgement of customer export', '*.MIS.AcknowledgeCustomerPartyMaster.*', 't', 't', 'Acknowledgement', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	(nextval('import_event_listener_id_seq'), 'AcknowledgeProductionOrder', 'Acknowledgement of production order export', '*.MIS.AcknowledgeProductionOrder.*', 't', 't', 'Acknowledgement', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	(nextval('import_event_listener_id_seq'), 'AcknowledgeItemMaster', 'Acknowledgement of item master export', '*.MIS.AcknowledgeItemMaster.*', 't', 't', 'Acknowledgement', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	(nextval('import_event_listener_id_seq'), 'AcknowledgeDownShiftTime', 'Acknowledgement of down shift/down time export', '*.MIS.AcknowledgeMaintenanceOrder.*', 't', 't', 'Acknowledgement', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	(nextval('import_event_listener_id_seq'), 'AcknowledgeInventory', 'Acknowledgement of inventory balance export', '*.MIS.AcknowledgeInventoryBalance.*', 't', 't', 'Acknowledgement', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	(nextval('import_event_listener_id_seq'), 'AcknowledgeSchedule', 'Acknowledgement of schedule export', '*.MIS.NotifyAcknowledgeSchedule.*', 't', 't', 'Acknowledgement', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    (nextval('import_event_listener_id_seq'), 'RequestProductionOrder', 'Request of ProductionOrder', '*.MIS.RequestProductionOrder.*', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
RETURNING id
)


INSERT INTO temp_new_listener(id)
SELECT id FROM new_ids;

INSERT INTO "import_event_handler" 
("id", "import_event_listener_id", "event_name", "entity_name", "source", "description", "topic_name", "cdate", "mdate") 
VALUES 
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'CreateOrUpdate', 'ItemReceipts', 'eflow', 'Import of material(Pallet) creation',  '*.MIS.ProcessReceiveItem.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 1 LIMIT 1), 'CreateOrUpdate', 'MaterialTransaction', 'eflow', 'Import of Material Transaction',  '*.MIS.ProcessMaterialTransactionCommand.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 2 LIMIT 1), 'CreateOrUpdate', 'MachineProgress', 'eflow', 'Import of Machine Progress',  '*.MIS.ProcessMachineProgressCommand.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 3 LIMIT 1), 'CreateOrUpdate', 'MachineTransaction', 'eflow', 'Import of Machine Transaction',  '*.MIS.ProcessMachineTransactionCommand.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 4 LIMIT 1), 'Acknowledge', 'Field', 'eflow', 'Acknowledgement of fields export',  '*.MIS.AcknowledgeField.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 5 LIMIT 1), 'Acknowledge', 'Customer', 'eflow', 'Acknowledgement of customer export',  '*.MIS.AcknowledgeCustomerPartyMaster.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 6 LIMIT 1), 'Acknowledge', 'Order', 'eflow', 'Acknowledgement of production order export',  '*.MIS.AcknowledgeProductionOrder.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 7 LIMIT 1), 'Acknowledge', 'ItemMaster', 'eflow', 'Acknowledgement of item master export',  '*.MIS.AcknowledgeItemMaster.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 8 LIMIT 1), 'Acknowledge', 'Downshift', 'eflow', 'Acknowledgement of down shift/down time export',  '*.MIS.AcknowledgeMaintenanceOrder.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 9 LIMIT 1), 'Acknowledge', 'Inventorybalance', 'eflow', 'Acknowledgement of inventory balance export',  '*.MIS.AcknowledgeInventoryBalance.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 10 LIMIT 1), 'Acknowledge', 'Schedule', 'eflow', 'Acknowledgement of schedule export',  '*.MIS.NotifyAcknowledgeSchedule.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener OFFSET 11 LIMIT 1), 'Request', 'ProductionOrder', 'eflow', 'Request of ProductionOrder',  '*.MIS.RequestProductionOrder.*', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);


DROP TABLE temp_new_listener;

WITH new_listeners AS (
    SELECT
        nextval('import_event_listener_id_seq') AS new_listener_id,
        name,
        description,
        topic_name
    FROM (
        SELECT 'Supplier' AS name, 'Import Supplier' AS description, 'JSON.CBSINTEG.UpdateSupplier.1' AS topic_name
        UNION ALL
        SELECT 'Customer', 'Import Customer', 'JSON.CBSINTEG.UpdateCustomer.1'
    ) base_data
),
inserted_listeners AS (
    INSERT INTO import_event_listener (
        id, name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate
    )
    SELECT
        new_listener_id,
        name,
        description,
        topic_name,
        FALSE,
        TRUE,
        'InitialSeed',
        '#00DD00',
        CURRENT_TIMESTAMP,
        CURRENT_TIMESTAMP
    FROM new_listeners
    RETURNING id, name
),
new_handlers AS (
    SELECT
        nextval('import_event_handler_id_seq') AS new_handler_id,
        id AS listener_id,
        name
    FROM inserted_listeners
)
INSERT INTO import_event_handler (
    id, import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate
)
SELECT
    new_handler_id,
    listener_id,
    'update',
    LOWER(name),
    'eflow',
    CONCAT('Import ', name),
    CASE
        WHEN name = 'Supplier' THEN 'JSON.CBSINTEG.UpdateSupplier.1'
        WHEN name = 'Customer' THEN 'JSON.CBSINTEG.UpdateCustomer.1'
    END,
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP
FROM new_handlers;



-- -------------------------------------------------------------
-- Update Data
-- -------------------------------------------------------------


update event_listener_query set query = 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
 (row_number() over (partition by Orders.OrderID, Orders.PartID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(Orders.SplitNumber AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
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
Orders.OrderID as OrderID,
plant.PlantID as PlantId,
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
(row_number() over (partition by Orders.OrderID, Orders.PartID order by Operation.OperationNo) + 1) as CompPackPrimaryID,
(Operation.FPiecesPlannedIn * Operation.NumberOut) as CompQuantity,
Operation.NumberOut as CompManNumberOut,
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as CompRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as CompTooperation,
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(Orders.SplitNumber AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID  as CompPrimaryID,
CTE.opPrimaryID as CompFromoperation,
IIF ((CTE.SeqNumber  = (Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo 
RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))) , 
Orders.OrderLink, 
null) as CompOrderLine,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo))) , 
Orders.ControllerOrderID + coalesce(nullif(Orders.PartID,''''),''0'') + ''_10_Sheets'', 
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as OpRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as OpRouteTooperation,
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
Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders)
order by Orders.OrderLink,operation.OperationNo' where name = 'order';


update event_listener_query set query = 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
 (row_number() over (partition by Orders.OrderID, Orders.PartID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(Orders.SplitNumber AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 where Orders.OrderID in (parameterPlaceholders) 
)
select 
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID as ItemPrimaryID,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo))) , 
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
Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders) 
order by Orders.OrderLink,operation.OperationNo' where name = 'item'; 


update event_listener_config set data = 'select Orders.LateProductionDateTime as DueDateTime,
Operation.DataDT2301 as StartSetupDateTime,
Operation.DataDT2302 as StartRunDateTime,
Operation.DataDT2303 as EndRunDateTime,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(Orders.SplitNumber AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID, 
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
Orders.OrderLink as SchFormID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(Orders.SplitNumber AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID,  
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

update event_listener_config set data = 'select distinct transactionlink, dataint2, Orders.OrderLink, Orders.OrderID, Plant.PlantID from transact with (nolock)  
join orders with (nolock) on transact.DataInt2 = Orders.OrderLink
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where transact.transactiontype in (300, 302) and Orders.trackingstatus < 70 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (4, 5, 6)  
and (operation.CombinationLink = -1) order by Orders.OrderID' 
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'order'
  AND event_listener.destination = 'realtimesync'; 

update event_listener set sequence = 16 where entity_name = 'schedule' and destination = 'bulksync'; 

update event_listener set groupname = 'BulkSync Group' where groupname = 'Group1'; 

update event_listener set event_name = 'CreateOrUpdate' where event_name in ('process', 'plants', 'machines', 'users');

update event_listener set destination = 'Bulksync Export' where destination = 'bulksync';

update event_listener set destination = 'Realtime Export' where destination = 'realtimesync';

update event_listener set nap_time = 2000 where nap_time = 10;

update event_listener set entity_name = CONCAT(UPPER(SUBSTRING(entity_name, 1, 1)), LOWER(SUBSTRING(entity_name, 2, LENGTH(entity_name))));

update event_listener set batch_size = 20 where batch_size = 1 and bulksync = 'f';

update event_listener_query set query = 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
 (row_number() over (partition by Orders.OrderID, Orders.PartID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 where Orders.OrderID in (parameterPlaceholders) 
)
select 
Orders.SpecID as HdrDecription,
Orders.OrderID as HdrPrimaryID,
CustID as HdrCustomerID,
Orders.CustPO as HdrCustPO,
''Committed'' as HdrStatus,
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as CompRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as CompTooperation,
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID  as CompPrimaryID,
CTE.opPrimaryID as CompFromoperation,
IIF ((CTE.SeqNumber  = (Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo 
RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))) , 
Orders.OrderLink, 
null) as CompOrderLine,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo))) , 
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as OpRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as OpRouteTooperation,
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
Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders)
order by Orders.OrderLink,operation.OperationNo' where name = 'order';


update event_listener_query set query = 'select Orders.LateProductionDateTime as DueDateTime,
Operation.DataDT2301 as StartSetupDateTime,
Operation.DataDT2302 as StartRunDateTime,
Operation.DataDT2303 as EndRunDateTime,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as SchFormID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
 Operation.*
from machine with (nolock)  
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
where machine.AreaLink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'  where name = 'schedulechange';

update event_listener_config set data = 'select Orders.LateProductionDateTime as DueDateTime,
Operation.DataDT2301 as StartSetupDateTime,
Operation.DataDT2302 as StartRunDateTime,
Operation.DataDT2303 as EndRunDateTime,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as SchFormID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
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
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'CreateOrUpdate';

update event_listener_config set data = 'WITH InventoryBalance AS (select o.OrderID, 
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
IIF ((ProducedByOperationNo < 20) , OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_10_Sheets'', 
OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_'' + CAST(ProducedByOperationNo AS varchar) + ''_'' + MachineID) as ItemPrimaryID
FROM InventoryBalance
WHERE SeqNumber = 1 and Setting is not null
order by transactionlink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Realtime Export';

update event_listener_config set data = 'WITH OperationCTE AS (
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
      and operation.opmachinelink in (select setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'')
)
SELECT 
	ld.LoadtagIdx,ld.TagNumber, o.OrderID, o.PartID, o.ControllerOrderID, o.SpecID, p.PlantId,
    ld.OperationNo, o.SpecID as Description,
    CASE 
        WHEN m1.machineid IS NOT NULL THEN m1.machineid 
        ELSE m2.machineid 
    END AS MachineId,
    ld.SheetsPerLoad,
	IIF ((cte.PreviousOperationNo < 20 or cte.PreviousOperationNo is null) , o.OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_10_Sheets'', 
	o.OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_'' + CAST(cte.PreviousOperationNo AS varchar) + ''_'' + CASE 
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
order by ld.LoadtagIdx'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Bulksync Export';

UPDATE event_listener_config
SET data = 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.* ,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (s.PlantLink > 0) and (isnull(s.deletedflag,0) = 0)
 order by s.StopReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Downidlereasoncode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (isnull(s.dataint2301,0) = 0) and (s.PlantLink > 0)
 order by s.StopReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Downidlereasoncode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.* ,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3)
 and (isnull(WastReas.deletedflag,0) = 0) and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Setuprunwastecode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3)
 and (isnull(WastReas.DataStr2301,0) = 0) and (WastReas.PlantLink > 0)
 order by WastReas.WasteReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Setuprunastecode'
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) 
 join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (1) and (isnull(WastReas.deletedflag,0) = 0)
 and (WastReas.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Damagecode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (1)
 and (isnull(WastReas.DataStr2301,0) = 0) and (WastReas.PlantLink > 0)
 order by WastReas.WasteReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Damagecode'
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription,
 (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType,
 case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.* 
 from machine m with (nolock) join Plant with (nolock) p on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) and (m.PlantLink > 0) 
 and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1) order by m.AreaLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Machines' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription,
 (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,
 m.DataInt2302, m.MachineType, case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.*
 from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) 
 and (isnull(m.DataInt2302, 0) = 0) and (m.PlantLink > 0) and (m.arealink > 0) and (m.MachineType > 1)
 order by m.AreaLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Machines' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (isnull(u.DeletedFlag, 0) = 0)
 and (u.PlantLink > 0) and (u.UserLink > 0) order by u.UserLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Users' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink where (isnull(u.DataInt2305, 0) = 0)
 and (u.PlantLink > 0) and (u.UserLink > 0) order by u.UserLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Users' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription,
 (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType,
 case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.* 
 from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) and (m.PlantLink > 0) 
 and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1)
 Union
 select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription,
 (m.MachineDescription + ''DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType,
 case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.* 
 from machine m with (nolock) cross join Plant p with (nolock) where (m.RestrictedFeedBackFlag = 1)
 and (m.PlantLink < 0) and (p.PlantLink > 0) and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1) 
 order by m.AreaLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Machines' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription,
 (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,
 m.DataInt2302, m.MachineType, case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.*
 from machine m with (nolock) join Plant p with (nolock) on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) 
 and (isnull(m.DataInt2302, 0) = 0) and (m.PlantLink > 0) and (m.arealink > 0) and (m.MachineType > 1)
 Union
 select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription,
 (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,
 m.DataInt2302, m.MachineType, case when ISNULL(m.deletedflag,0) = 0 then 1 else 0 end as isActive, m.*
 from machine m with (nolock) cross join Plant p with (nolock) where (m.RestrictedFeedBackFlag = 1) and (isnull(m.DataInt2302, 0) = 0)
 and (m.PlantLink < 0) and (p.PlantLink > 0) and (m.arealink > 0) and (m.MachineType > 1)
 order by m.AreaLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Machines' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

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
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Users' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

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
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Users' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.* ,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (s.PlantLink > 0) and (isnull(s.deletedflag,0) = 0)
 Union
 select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.* ,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) cross join Plant p with (nolock) where (s.PlantLink < 0) and (p.PlantLink > 0)
 and (isnull(s.deletedflag,0) = 0) order by s.StopReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Downidlereasoncode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) join Plant p with (nolock) on s.PlantLink = p.PlantLink where (isnull(s.dataint2301,0) = 0) and (s.PlantLink > 0)
 Union
 select p.PlantID, (s.StopReasonCode) Code, s.CodeDesc, s.*,
 case when ISNULL(s.deletedflag,0) = 0 then 1 else 0 end as isActive
 from stopreas s with (nolock) cross join Plant p with (nolock) where (isnull(s.dataint2301,0) = 0) and (s.PlantLink < 0) and (p.PlantLink > 0)
 order by s.StopReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Downidlereasoncode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.* ,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3)
 and (isnull(WastReas.deletedflag,0) = 0) and (WastReas.PlantLink > 0)
 Union
 select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.* ,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) cross join plant with (nolock) where WasteCategory in (2, 3) and (isnull(WastReas.deletedflag,0) = 0)
 and (WastReas.PlantLink < 0) and (plant.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Setuprunwastecode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (2, 3)
 and (isnull(WastReas.DataStr2301,0) = 0) and (WastReas.PlantLink > 0)
 Union
 select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) cross join plant with (nolock) where WasteCategory in (2, 3) and (isnull(WastReas.DataStr2301,0) = 0)
 and (WastReas.PlantLink < 0) and (plant.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Setuprunwastecode'
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) 
 join plant with (nolock)  on plant.plantlink = WastReas.plantlink where WasteCategory in (1) and (isnull(WastReas.deletedflag,0) = 0)
 and (WastReas.PlantLink > 0)
 Union
 select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive from WastReas with (nolock) 
 cross join plant with (nolock) where WasteCategory in (1) and (isnull(WastReas.deletedflag,0) = 0)
 and (WastReas.PlantLink < 0) and (plant.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Damagecode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) join plant with (nolock) on plant.plantlink = WastReas.plantlink where WasteCategory in (1)
 and (isnull(WastReas.DataStr2301,0) = 0) and (WastReas.PlantLink > 0)
 Union
 select Plant.PlantID, (''W''+wastreas.WasteReasonCode) Code,CodeDesc, WastReas.*,
 case when ISNULL(WastReas.deletedflag,0) = 0 then 1 else 0 end as isActive
 from WastReas with (nolock) cross join plant with (nolock) where WasteCategory in (1) and (isnull(WastReas.DataStr2301,0) = 0)
 and (WastReas.PlantLink < 0) and (plant.PlantLink > 0) order by WastReas.WasteReasonLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Damagecode'
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId,
 opcode.ReportCategoryID, opcode.* from opcode with (nolock) join plant with (nolock) on opcode.PlantLink = plant.PlantLink
 where (OpcodeLink > 0) and (Opcode.PlantLink > 0)
 Union
 select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId, opcode.ReportCategoryID,
 opcode.* from opcode with (nolock) cross join plant with (nolock) where (OpcodeLink > 0) and (Opcode.PlantLink < 0) and
 (Plant.PlantLink > 0) order by Opcode.OpcodeLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Opcode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId,
 opcode.ReportCategoryID, opcode.* from opcode with (nolock) join plant with (nolock) on opcode.PlantLink = plant.PlantLink
 where (isnull(opcode.DataInt2301,0) = 0) and (OpcodeLink > 0) and (Opcode.PlantLink > 0)
 Union
 select Plant.PlantID, Opcode.Opcode, Opcode.Description, opcode.DmiCategoryId, opcode.ReportCategoryID,
 opcode.* from opcode with (nolock) cross join plant with (nolock) where (isnull(opcode.DataInt2301,0) = 0) and (OpcodeLink > 0) and
 (Opcode.PlantLink < 0) and (Plant.PlantLink > 0) order by Opcode.OpcodeLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Opcode'
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'select u.UserLink, u.FirstName, u.LastName, u.UserPassword, isnull(u.SupervisorFlag,0) as SupervisorFlag,
 u.UserID, p.PlantID, case when ISNULL(u.deletedflag,0) = 0 then 1 else 0 end as isActive,
 u.* from users u with (nolock) join Plant p with (nolock) on u.PlantLink = p.PlantLink
 where (isnull(u.DeletedFlag, 0) = 0)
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
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Users' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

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
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Users' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

update event_listener_query set query = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as SchFormID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
 Operation.*
from machine with (nolock) 
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
join v_opEstimatedTimes on v_opEstimatedTimes.operationlink = operation.operationlink
where machine.AreaLink in (select Setting from ConfigSettings with (nolock) where Item like ''%CorrSuiteIntg;AC4D_AreaLink%'') and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'  where name = 'schedulechange';


update event_listener_config set data = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as SchFormID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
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
  

update event_listener_query set query = 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
 (row_number() over (partition by Orders.OrderID, Orders.PartID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 where Orders.OrderID in (parameterPlaceholders) 
)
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as CompRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as CompTooperation,
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID  as CompPrimaryID,
CTE.opPrimaryID as CompFromoperation,
IIF ((CTE.SeqNumber  = (Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo 
RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))) , 
Orders.OrderLink, 
null) as CompOrderLine,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo))) , 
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as OpRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as OpRouteTooperation,
''PT''+CAST(((Operation.EstimatedEndDateTime - Operation.EstimatedStartDateTime - Operation.FProjectedSetupDuration) * 60) AS VarChar)+''S'' as OpRunTimeDuration,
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
Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders)
order by Orders.OrderLink,operation.OperationNo' where name = 'order';


update event_listener_config set data = 'select Distinct OrderID, Plant.PlantID from Orders
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join plant with (nolock) on orders.PlantLink = plant.PlantLink
where Orders.trackingstatus < 70 and Orders.pbsordertype in (1, 3) and Orders.ordertype in (0, 4, 5, 6)  
and (operation.CombinationLink = -1) 
order by Orders.OrderID'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Order'
  AND event_listener.event_name = 'CreateOrUpdate'
  AND event_listener.destination = 'Bulksync Export';
  
update event_listener_config set data = 'select transact.TransactionLink, Orders.OrderID, Plant.PlantID from transact with (nolock)  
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
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Order'
  AND event_listener.event_name = 'CreateOrUpdate'
  AND event_listener.destination = 'Realtime Export';
  
update event_listener set batch_size = 100
WHERE event_listener.entity_name = 'Order'
  AND event_listener.event_name = 'CreateOrUpdate'
  AND event_listener.destination = 'Realtime Export';

UPDATE event_listener_config
SET data = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT ShiftID, case when ISNULL(AreaShft.DeletedFlag,0) = 0 then 1 else 0 end as isActive, plant.PlantID,
 CAST(Min(AreaShft.StartDateTime) as time) as StartDate,
 CAST(Min(AreaShft.EndDateTime) as time) as EndDate FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join
 plant on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in(Select SettingValue from Settings with (nolock))
 Group By AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID order by Areashft.ShiftID'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Plantshift' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT ShiftID, case when ISNULL(AreaShft.DeletedFlag,0) = 0 then 1 else 0 end as isActive,
 plant.PlantID, CAST(Min(AreaShft.StartDateTime) as time) as StartDate,
 CAST(Min(AreaShft.EndDateTime) as time) as EndDate FROM Areashft with (nolock) join Machine with (nolock) 
 on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink
 where Areashft.AreaLink in (Select SettingValue from Settings with (nolock))
 Group By AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID order by Areashft.ShiftID'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Plantshift' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT CrewID, case when ISNULL(Areashft.Deletedflag,0) = 0 then 1 else 0 end as isActive,
 plant.PlantID FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) 
 on Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (Select SettingValue from Settings with (nolock))
 Group By AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID order by Areashft.CrewID'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Crewusers' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT CrewID, case when ISNULL(Areashft.Deletedflag,0) = 0 then 1 else 0 end as isActive,
 plant.PlantID FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on
 Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (Select SettingValue from Settings with (nolock))
 Group By AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID order by Areashft.CrewID'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Crewusers' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 select Areashft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc,
 Areashft.ShiftID, Areashft.CrewID, ''Shift Cycle Detail'' as ShiftDetailDesc, Areashft.StartDateTime, Areashft.EndDateTime,
 CrewSize, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive, Areashft.* from Areashft with (nolock) join Machine with (nolock) 
 on Machine.AreaLink = Areashft.AreaLink join Plant with (nolock) on Plant.PlantLink = Machine.PlantLink
 where Machine.AreaLink in (Select SettingValue from Settings with (nolock)) and (Areashft.EndDateTime > getdate()) order by Areashft.ShiftLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Machineshift' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 select AreaShft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc,
 Areashft.ShiftID, Areashft.CrewID, ''Shift Cycle Detail'' as ShiftDetailDesc, Areashft.StartDateTime,
 Areashft.EndDateTime, CrewSize, case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive,
 Areashft.* from Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join Plant with (nolock) on
 Plant.PlantLink = Machine.PlantLink where Machine.AreaLink in (Select SettingValue from Settings with (nolock))
 and (AreaShft.StartDateTime >= CAST(CAST(GETDATE() AS date) AS datetime))
 and (AreaShft.StartDateTime <= CONVERT(datetime, DATEDIFF(DAY, -3, GETDATE()))) order by Areashft.ShiftLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Machineshift' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 select ''D'' + cast(machdown.StopPeriodLink as varchar) as PrimaryID, stopreas.codedesc as Description, 
 machdown.PeriodStartDateTime as StartDateTime, machdown.PeriodEndDateTime as EndDateTime, machine.MachineID, 
 machdown.*, case when ISNULL(machdown.deletedflag,0) = 0 then 1 else 0 end as isActive from machdown with (nolock)  
 join machine with (nolock) on machine.arealink = machdown.arealink join stopreas with (nolock) on stopreas.stopreasonlink = machdown.stopreasonlink 
 where machdown.arealink in (Select SettingValue from Settings with (nolock))
 and periodenddatetime > getdate() and scheduleddown = 1 Order by machdown.StopPeriodLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Downtime' 
AND event_name = 'CreateOrUpdate' AND destination = 'Bulksync Export' LIMIT 1);

UPDATE event_listener_config
SET data = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 select ''D'' + cast(machdown.StopPeriodLink as varchar) as PrimaryID, stopreas.codedesc as Description, 
 machdown.PeriodStartDateTime as StartDateTime, machdown.PeriodEndDateTime as EndDateTime, machine.MachineID, machdown.*, 
 case when ISNULL(machdown.deletedflag,0) = 0 then 1 else 0 end as isActive 
 from machdown with (nolock) join machine with (nolock) on machine.arealink = machdown.arealink join stopreas with (nolock) on stopreas.stopreasonlink = machdown.stopreasonlink 
 where machdown.arealink in (Select SettingValue from Settings with (nolock)) 
 and (machdown.periodstartdatetime >= CAST(CAST(GETDATE() AS date) AS datetime)) 
 and (machdown.periodstartdatetime <= CONVERT(datetime, DATEDIFF(DAY, -3, GETDATE()))) and scheduleddown = 1 Order by machdown.StopPeriodLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Downtime' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

update event_listener_query set query = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as SchFormID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
 Operation.*
from machine with (nolock)  
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
join v_opEstimatedTimes on v_opEstimatedTimes.operationlink = operation.operationlink
where machine.AreaLink in (SELECT CAST(value AS INT) AS SettingValue
FROM STRING_SPLIT((SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','' )) and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'  where name = 'schedulechange';

update event_listener_config set data = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as SchFormID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
 Operation.*
from machine with (nolock)  
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
join v_opEstimatedTimes on v_opEstimatedTimes.operationlink = operation.operationlink
where machine.AreaLink in (SELECT CAST(value AS INT) AS SettingValue
FROM STRING_SPLIT((SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','' )) and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'CreateOrUpdate';
  
update event_listener_config set data = 'WITH InventoryBalance AS (select o.OrderID, 
o.PartID, o.ControllerOrderID, o.SpecID, p.PlantId, m.MachineID, dataint1 TagNumber, dataint2 OrderLink, 
dataint3 ProducedByOperationNo, DataInt5 SheetsPerLoad, DataInt8 LocationType, ls.StationName, operation.operationno, t.transactionlink,
ActiveMachines.Setting, (row_number() over (partition by t.transactionlink order by t.transactionlink)) as SeqNumber
from transact t with (nolock) 
left join orders o with (nolock) on o.orderlink = t.dataint2
left join operation with (nolock) on o.orderlink = operation.OrderLink and operation.OPLineupItemID = o.ControllerOrderID and operation.operationNo > t.dataint3
left join plant p with (nolock) on p.plantlink = o.plantlink
left join loadtag_station ls with (nolock) on ls.stationidx = t.dataint7
left join machine m with (nolock) on m.arealink = ls.machinelink
left join (SELECT CAST(value AS INT) AS Setting
FROM STRING_SPLIT((SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','' )) as ActiveMachines 
on operation.OPMachineLink = ActiveMachines.Setting
where transactiontype in (250, 251) and t.DataInt8 in (10, 15, 35, 75))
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

update event_listener_config set data = 'WITH OperationCTE AS (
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
      and operation.opmachinelink in (SELECT CAST(value AS INT) AS SettingValue
FROM STRING_SPLIT((SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','' ))
)
SELECT 
	ld.LoadtagIdx,ld.TagNumber, o.OrderID, o.PartID, o.ControllerOrderID, o.SpecID, p.PlantId,
    ld.OperationNo, o.SpecID as Description,
    CASE 
        WHEN m1.machineid IS NOT NULL THEN m1.machineid 
        ELSE m2.machineid 
    END AS MachineId,
    ld.SheetsPerLoad,
	IIF ((cte.PreviousOperationNo < 20 or cte.PreviousOperationNo is null) , o.OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_10_Sheets'', 
	o.OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_'' + CAST(cte.PreviousOperationNo AS varchar) + ''_'' + CASE 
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
order by ld.LoadtagIdx'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Bulksync Export';

WITH eventlistenerids AS (
 SELECT id as eventlistenerid FROM event_listener WHERE entity_name = 'Users' 
AND event_name = 'CreateOrUpdate') 
UPDATE event_targets
SET eventclass = 'corr.export.user'
WHERE event_listener_id in (SELECT eventlistenerid FROM eventlistenerids);

update event_listener_config set data = 'select Orders.LateProductionDateTime as DueDateTime,
v_opEstimatedTimes.EstStartDateTime as StartSetupDateTime,
v_opEstimatedTimes.EstRunStartDateTime as StartRunDateTime,
v_opEstimatedTimes.EstEndDateTime as EndRunDateTime,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchPrimaryID,
 ''01'' as SchSystemConfig,
Machine.MachineID as SchWorkCenter,
Machine.MachineID as SchCostCenter,
Orders.OrderID as SchJobID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'')) as SchFormID,
(Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as SchTaskID, 
 Operation.*
from machine with (nolock)  
join Operation with (nolock) on operation.OPMachineLink = machine.AreaLink
join orders with (nolock) on Orders.OrderLink = Operation.orderlink
join Plant with (nolock) on Plant.PlantLink = Orders.PlantLink
join v_opEstimatedTimes on v_opEstimatedTimes.operationlink = operation.operationlink
where machine.AreaLink in (SELECT CAST(value AS INT) AS SettingValue
FROM STRING_SPLIT((SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','' )) and
Operation.opstate between 20 and 50 and Operation.CombinationLink = -1
order by opmachinelink, oplineupindex'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'CreateOrUpdate';
  
update event_listener_config set data = 'WITH InventoryBalance AS (select o.OrderID, 
o.PartID, o.ControllerOrderID, o.SpecID, p.PlantId, m.MachineID, dataint1 TagNumber, dataint2 OrderLink, 
dataint3 ProducedByOperationNo, DataInt5 SheetsPerLoad, DataInt8 LocationType, ls.StationName, operation.operationno, t.transactionlink,
ActiveMachines.Setting, (row_number() over (partition by t.transactionlink order by t.transactionlink)) as SeqNumber
from transact t with (nolock) 
left join orders o with (nolock) on o.orderlink = t.dataint2
left join operation with (nolock) on o.orderlink = operation.OrderLink and operation.OPLineupItemID = o.ControllerOrderID and operation.operationNo > t.dataint3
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

update event_listener_config set data = 'WITH OperationCTE AS (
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
      and operation.opmachinelink in (SELECT CAST(value AS INT) AS SettingValue
FROM STRING_SPLIT((SELECT Setting FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','' ))
)
SELECT 
	ld.LoadtagIdx,ld.TagNumber, o.OrderID, o.PartID, o.ControllerOrderID, o.SpecID, p.PlantId,
    ld.OperationNo, o.SpecID as Description,
    CASE 
        WHEN m1.machineid IS NOT NULL THEN m1.machineid 
        ELSE m2.machineid 
    END AS MachineId,
    ld.SheetsPerLoad,
	IIF ((cte.PreviousOperationNo < 20 or cte.PreviousOperationNo is null) , o.OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_10_Sheets'', 
	o.OrderID + ''-'' + coalesce(nullif(PartID,''''),''0'') + ''_'' + CAST(cte.PreviousOperationNo AS varchar) + ''_'' + CASE 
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
		and (ls.Status in (10, 15, 35, 75, 77))
    )
order by ld.LoadtagIdx'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Inventorybalance'
  AND event_listener.destination = 'Bulksync Export';

update event_listener_query set query = 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
 (row_number() over (partition by Orders.OrderID, Orders.PartID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 where Orders.OrderID in (parameterPlaceholders) 
)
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as CompRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as CompTooperation,
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID  as CompPrimaryID,
CTE.opPrimaryID as CompFromoperation,
IIF ((CTE.SeqNumber  = (Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo 
RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))) , 
Orders.OrderLink, 
null) as CompOrderLine,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo))) , 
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as OpRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as OpRouteTooperation,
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
Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders)
order by Orders.OrderLink,operation.OperationNo' where name = 'order';

CREATE TEMP TABLE temp_new_listener(id INT);
WITH
 new_ids AS(
INSERT INTO "import_event_listener" 
    ("id", "name", "description", "topic_name", "is_acknowledgement", "is_active", "tag", "color", "cdate", "mdate") 
    VALUES 
    (nextval('import_event_listener_id_seq'), 'OrderStatus', 'Import of Order Status Transaction', 'JSON.MES.OrderStatus.1', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
RETURNING id
)

INSERT INTO temp_new_listener(id)
SELECT id FROM new_ids;


INSERT INTO "import_event_handler" 
("id", "import_event_listener_id", "event_name", "entity_name", "source", "description", "topic_name", "cdate", "mdate") 
VALUES 
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'CreateOrUpdate', 'OrderStatus', 'eflow', 'Import of Order Status Transaction',  'JSON.MES.OrderStatus.1', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);


DROP TABLE temp_new_listener;


-- - Added missing Target for Customer Entity
With listeners AS (
    SELECT
        (select nextval('event_targets_id_seq')) AS new_id,
        id AS event_listener_id,
        'Bulksync Export' AS destination
    FROM event_listener
    WHERE entity_name = 'Customer' AND destination = 'Bulksync Export'
    
    UNION ALL
    
    SELECT
        (select nextval('event_targets_id_seq')) AS new_id,
        id AS event_listener_id,
        'Realtime Export' AS destination
    FROM event_listener
    WHERE entity_name = 'Customer' AND destination = 'Realtime Export'
)
INSERT INTO event_targets (
    id,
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
    new_id,
    event_listener_id,
    'INTEG',
    'eflow',
    '{}',
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP,
    'JSON',
    'corr.update.customer'
FROM listeners;

CREATE TEMP TABLE temp_new_listener(id INT);
WITH max_event_listener_id AS
(SELECT COALESCE(MAX(id),0) AS
max_id FROM "import_event_listener"
),
 new_ids AS(
INSERT INTO "import_event_listener" 
    ("id", "name", "description", "topic_name", "is_acknowledgement", "is_active", "tag", "color", "cdate", "mdate") 
    VALUES 
    (nextval('import_event_listener_id_seq'), 'Order', 'Import of Order Transaction', 'JSON.MES.Order.1', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
RETURNING id
)

INSERT INTO temp_new_listener(id)
SELECT id FROM new_ids;

WITH max_event_handler_id AS
(SELECT COALESCE(MAX(id),0) AS
max_id FROM "import_event_handler"
)
INSERT INTO "import_event_handler" 
("id", "import_event_listener_id", "event_name", "entity_name", "source", "description", "topic_name", "cdate", "mdate") 
VALUES 
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'CreateOrUpdate', 'Order', 'eflow', 'Import of Order Transaction',  'JSON.MES.Order.1', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);


DROP TABLE temp_new_listener;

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

CREATE TEMP TABLE temp_new_listener(id INT);

With new_ids AS(
INSERT INTO "import_event_listener" 
    ("id", "name", "description", "topic_name", "is_acknowledgement", "is_active", "tag", "color", "cdate", "mdate") 
    VALUES 
    (nextval('import_event_listener_id_seq'), 'RollStock', 'RollStock Receipts', 'JSON.CBSINTEG.ReceiveRollStock.1', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
RETURNING id
)


INSERT INTO temp_new_listener(id)
SELECT id FROM new_ids;

INSERT INTO "import_event_handler" 
("id", "import_event_listener_id", "event_name", "entity_name", "source", "description", "topic_name", "cdate", "mdate") 
VALUES 
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'Receipt', 'RollStock', 'eflow', 'RollStock Receipts',  'JSON.CBSINTEG.ReceiveRollStock.1', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

DROP TABLE temp_new_listener;

WITH eventlistenerids AS (
 SELECT id as eventlistenerid FROM event_listener WHERE entity_name = 'Crewusers' 
AND event_name = 'CreateOrUpdate') 
UPDATE event_targets
SET eventclass = 'corr.export.crewuser'
WHERE event_listener_id in (SELECT eventlistenerid FROM eventlistenerids);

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
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Setuprunwastecode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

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
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Damagecode' 
AND event_name = 'CreateOrUpdate' AND destination = 'Realtime Export' LIMIT 1);

update event_listener_query set query = 'with CTE as
(select 
 Orders.OrderLink, Operation.OperationLink, Operation.OperationNo, Orders.OrderID, Orders.PartID,
 (row_number() over (partition by Orders.OrderID, Orders.PartID order by Operation.OperationNo)) as SeqNumber,
 (Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar)) as opPrimaryID
 from Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
 where Orders.OrderID in (parameterPlaceholders) 
)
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as CompRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as CompTooperation,
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(coalesce(nullif(Orders.SplitNumber,''''),''0'') AS varchar) + ''-'' + CAST(Operation.OperationNo AS varchar) + ''_'' + CAST(Operation.SplitNumber AS varchar) + ''-'' + Machine.MachineID  as CompPrimaryID,
Orders.OrderID + ''-'' + coalesce(nullif(Orders.PartID,''''),''0'') + ''_'' + CAST(Operation.OperationNo AS varchar) + ''_'' + Machine.MachineID as CompDisplayID,
CTE.opPrimaryID as CompFromoperation,
IIF ((CTE.SeqNumber  = (Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo 
RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING))) , 
Orders.OrderLink, 
null) as CompOrderLine,
IIF ((CTE.SeqNumber  = (Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo))) , 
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
Floor((Operation.FPiecesPlannedIn * Operation.NumberOut) / (lead(Operation.NumberOut) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo))) as OpRouteRefQty,
lead(CTE.opPrimaryID) over (partition by Orders.OrderID, Orders.PartID order by Orders.OrderLink,operation.OperationNo) as OpRouteTooperation,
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
Min(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo) as MinSeqNumber,
Max(CTE.SeqNumber) over (partition by CTE.OrderID, CTE.PartID order by CTE.OrderLink, CTE.OperationNo RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) as MaxSeqNumber
from Orders with (nolock) 
join operation with (nolock) on Orders.Orderlink = Operation.OrderLink 
join CTE on Orders.OrderLink = CTE.OrderLink and operation.OperationLink = CTE.OperationLink
join grade with (nolock) on Orders.GradeLink = grade.GradeLink
join machine with (nolock) on operation.OPMachineLink = machine.AreaLink
join plant with (nolock) on orders.PlantLink = plant.PlantLink
join spec with (nolock) on orders.SpecLink = spec.SpecLink
join Customer with (nolock) on orders.ShipCustomerLink = customer.CustomerLink
where Orders.OrderID in (parameterPlaceholders)
order by Orders.OrderLink,operation.OperationNo' where name = 'order';

UPDATE event_listener_query
SET query = 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 select AreaShft.AreaLink, Plant.PlantID, Machine.MachineID, ''Shift Cycle Description'' as ShiftDesc, areashft.shiftid, areashft.crewid,
 ''Shift Cycle Detail'' as shiftdetaildesc, areashft.startdatetime, areashft.enddatetime, crewsize,
 case when ISNULL(Areashft.deletedflag,0) = 0 then 1 else 0 end as isActive, areashft.* from areashft with (nolock) 
 join machine with (nolock) on machine.arealink = areashft.arealink 
 join plant with (nolock) on Plant.plantlink = machine.plantlink 
 where machine.AreaLink in (parameterPlaceholders)
 and machine.AreaLink in (Select SettingValue from Settings with (nolock))
 and (areashft.StartDateTime >= CAST(CAST(GETDATE() AS date) AS datetime))
 and (areashft.StartDateTime <= CONVERT(datetime, DATEDIFF(DAY, -3, GETDATE()))) order by Areashft.ShiftLink'
WHERE event_listener_id = (SELECT id FROM event_listener WHERE entity_name = 'Machineshift' 
AND event_name = 'adjustment' AND destination = 'Realtime Export' LIMIT 1);

update event_listener_query set query = 'with 
OperationNoGroup AS (
  SELECT
    OrderID,
	PartID,
    OperationNo,
	MachineID,
    ROW_NUMBER() OVER (ORDER BY OrderID, PartID, OperationNo) AS GroupNo
  FROM (
    SELECT DISTINCT Orders.OrderID, Orders.PartID, Operation.OperationNo, Machine.MachineID FROM Orders with (nolock) join operation with (nolock) on Orders.Orderlink = Operation.OrderLink join machine with (nolock) on operation.OPMachineLink = machine.AreaLink where Orders.OrderID in (parameterPlaceholders)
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
 where Orders.OrderID in (parameterPlaceholders))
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
where Orders.OrderID in (parameterPlaceholders)
order by Orders.OrderID, Orders.PartID, operation.OperationNo, Orders.OrderLink, Operation.SplitNumber' where name = 'order';

update event_listener set groupname = 'OrderGroup', sequence = 1 where entity_name = 'Customer' and event_name = 'CreateOrUpdate' and bulksync = 'f';
update event_listener set groupname = 'OrderGroup', sequence = 2 where entity_name = 'Order' and event_name = 'CreateOrUpdate' and bulksync = 'f';


update event_listener_config set data = 'select transact.TransactionLink, Orders.OrderID, Plant.PlantID from transact with (nolock)  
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
order by transact.TransactionLink,Orders.OrderID' FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Order'
  AND event_listener.event_name = 'CreateOrUpdate' 
  AND event_listener.bulksync = 'f';


update event_listener_config set data = 'select Transactionlink, Dataint1 from transact with (nolock)  
where transactiontype in (200, 201, 203, 204, 205, 209) 
and (transact.TransactionLink > parameterPlaceholders) order by transactionlink' FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'Changes' 
  AND event_listener.bulksync = 'f';


update event_listener_config set data = 'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock)  
where TransactionType = 206 
and (transact.TransactionLink > parameterPlaceholders) 
order by TransactionLink' FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Machineshift'
  AND event_listener.event_name = 'adjustment' 
  AND event_listener.bulksync = 'f';


update event_listener_config set data = 'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock)  
where TransactionType = 206 
and (transact.TransactionLink > parameterPlaceholders) 
order by TransactionLink' FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.entity_name = 'Downshift'
  AND event_listener.event_name = 'CreateOrUpdate' 
  AND event_listener.bulksync = 'f';

--PaperGrade
CREATE TEMP TABLE temp_new_listener(id INT);
WITH
 new_ids AS(
INSERT INTO "import_event_listener" 
    ("id", "name", "description", "topic_name", "is_acknowledgement", "is_active", "tag", "color", "cdate", "mdate") 
    VALUES 
    (nextval('import_event_listener_id_seq'), 'PaperGrades', 'Import of PaperGrade Transaction', 'JSON.MES.PaperGrades.1', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
RETURNING id
)

INSERT INTO temp_new_listener(id)
SELECT id FROM new_ids;


INSERT INTO "import_event_handler" 
("id", "import_event_listener_id", "event_name", "entity_name", "source", "description", "topic_name", "cdate", "mdate") 
VALUES 
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'CreateOrUpdate', 'PaperGrades', 'eflow', 'Import of PaperGrade Transaction',  'JSON.MES.PaperGrades.1', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);


DROP TABLE temp_new_listener; 

--Ink
CREATE TEMP TABLE temp_new_listener(id INT);
WITH
 new_ids AS(
INSERT INTO "import_event_listener" 
    ("id", "name", "description", "topic_name", "is_acknowledgement", "is_active", "tag", "color", "cdate", "mdate") 
    VALUES 
    (nextval('import_event_listener_id_seq'), 'InkColorDef', 'Import of Ink Color definition Transaction', 'JSON.MES.InkColorDef.1', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
RETURNING id
)

INSERT INTO temp_new_listener(id)
SELECT id FROM new_ids;


INSERT INTO "import_event_handler" 
("id", "import_event_listener_id", "event_name", "entity_name", "source", "description", "topic_name", "cdate", "mdate") 
VALUES 
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'CreateOrUpdate', 'InkColorDef', 'eflow', 'Import of Ink Color definition Transaction',  'JSON.MES.InkColorDef.1', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);


DROP TABLE temp_new_listener;

--BoardGrade
CREATE TEMP TABLE temp_new_listener(id INT);
WITH
 new_ids AS(
INSERT INTO "import_event_listener" 
    ("id", "name", "description", "topic_name", "is_acknowledgement", "is_active", "tag", "color", "cdate", "mdate") 
    VALUES 
    (nextval('import_event_listener_id_seq'), 'BoardGrades', 'Import of BoardGrades', 'JSON.MES.BoardGrades.1', 'f', 't', 'InitialSeed', '#00DD00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
RETURNING id
)

INSERT INTO temp_new_listener(id)
SELECT id FROM new_ids;


INSERT INTO "import_event_handler" 
("id", "import_event_listener_id", "event_name", "entity_name", "source", "description", "topic_name", "cdate", "mdate") 
VALUES 
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener LIMIT 1), 'CreateOrUpdate', 'BoardGrades', 'eflow', 'Import of BoardGrades',  'JSON.MES.BoardGrades.1', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);


DROP TABLE temp_new_listener;

update event_listener set groupname = 'OrderGroup', sequence = 3 where entity_name = 'Schedule' and event_name = 'Changes' and bulksync = 'f';

update event_listener_config set data = 'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock)  
where TransactionType = 206 
and (transact.TransactionLink > parameterPlaceholders) 
order by TransactionLink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.event_name = 'CreateOrUpdate'
  AND event_listener.entity_name = 'Crewusers'
  AND event_listener.destination = 'Realtime Export';

update event_listener_config set data = 'select TransactionLink, DataInt1 ModifiedAreaLink from Transact with (nolock)  
where TransactionType = 206 
and (transact.TransactionLink > parameterPlaceholders) 
order by TransactionLink'
FROM event_listener
WHERE event_listener_config.event_listener_id = event_listener.id
  AND event_listener.event_name = 'CreateOrUpdate'
  AND event_listener.entity_name = 'Plantshift'
  AND event_listener.destination = 'Realtime Export';
  
INSERT INTO "event_listener_query" 
("id", "event_listener_id", "name", "query", "description", "cdate", "mdate") 
VALUES 
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE event_listener.event_name = 'CreateOrUpdate' AND event_listener.entity_name = 'Crewusers'
 AND event_listener.destination = 'Realtime Export' LIMIT 1), 'crewusersupdate', 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT CrewID, case when ISNULL(Areashft.Deletedflag,0) = 0 then 1 else 0 end as isActive,
 plant.PlantID FROM Areashft with (nolock) join Machine with (nolock) on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on
 Machine.PlantLink = plant.PlantLink where Areashft.AreaLink in (Select SettingValue from Settings with (nolock))
 and Areashft.AreaLink in (parameterPlaceholders)
 Group By AreaShft.CrewID, Areashft.Deletedflag, plant.PlantID order by Areashft.CrewID', 'Export of Crew Users', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

 INSERT INTO "event_listener_query" 
("id", "event_listener_id", "name", "query", "description", "cdate", "mdate") 
VALUES 
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE event_listener.event_name = 'CreateOrUpdate' AND event_listener.entity_name = 'Plantshift'
 AND event_listener.destination = 'Realtime Export' LIMIT 1), 'plantshiftupdate', 'With Settings AS (
 SELECT CAST(value AS INT) AS SettingValue
 FROM STRING_SPLIT(
 (Select STRING_AGG(Setting, '','') FROM ConfigSettings with (nolock) WHERE Item LIKE ''%CorrSuiteIntg;AC4D_AreaLink%''), '','')
 )
 SELECT ShiftID, case when ISNULL(AreaShft.DeletedFlag,0) = 0 then 1 else 0 end as isActive,
 plant.PlantID, CAST(Min(AreaShft.StartDateTime) as time) as StartDate,
 CAST(Min(AreaShft.EndDateTime) as time) as EndDate FROM Areashft with (nolock) join Machine with (nolock) 
 on Machine.AreaLink = Areashft.AreaLink join plant with (nolock) on Machine.PlantLink = plant.PlantLink
 where Areashft.AreaLink in (Select SettingValue from Settings with (nolock))
 and Areashft.AreaLink in (parameterPlaceholders)
 Group By AreaShft.ShiftID, Areashft.DeletedFlag, plant.PlantID order by Areashft.ShiftID', 'Export of Plant Shift', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

 update event_listener set batch_size = 1000
 WHERE event_listener.entity_name = 'Schedule'
  AND event_listener.event_name = 'CreateOrUpdate'
  AND event_listener.destination = 'Realtime Export';