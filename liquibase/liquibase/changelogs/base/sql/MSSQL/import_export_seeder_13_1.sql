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
   ('CreateOrUpdate', 'ReportOrderStatus', 'Bulksync Export', 'Bulk Sync Export for ReportOrderStatus', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 10, 1),
   ('CreateOrUpdate', 'ReportOrderStatus', 'Realtime Export', 'Real time Export for ReportOrderStatus', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
   ('CreateOrUpdate', 'FinishedGoodsChange', 'Bulksync Export', 'Bulk Sync Export for Finished Goods', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 10, 1),
   ('CreateOrUpdate', 'FinishedGoodsChange', 'Realtime Export', 'Real time Export for Finished Goods', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
   ('CreateOrUpdate', 'WorkInProgress', 'Bulksync Export', 'Bulk Sync Export for WorkInProgress', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 10, 1),
   ('CreateOrUpdate', 'WorkInProgress', 'Realtime Export', 'Real time Export for WorkInProgress', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
   ('CreateOrUpdate', 'ConvertingSchedule', 'Bulksync Export', 'Bulk Sync Export for ConvertingSchedule', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 10, 1),
   ('CreateOrUpdate', 'ConvertingSchedule', 'Realtime Export', 'Real time Export for ConvertingSchedule', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
   ('CreateOrUpdate', 'CorrugatorSchedule', 'Bulksync Export', 'Bulk Sync Export for CorrugatorSchedule', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 10, 1),
   ('CreateOrUpdate', 'CorrugatorSchedule', 'Realtime Export', 'Real time Export for CorrugatorSchedule', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
   ('CreateOrUpdate', 'ConvertingProduction', 'Bulksync Export', 'Bulk Sync Export for ConvertingProduction', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 10, 1),
   ('CreateOrUpdate', 'ConvertingProduction', 'Realtime Export', 'Real time Export for ConvertingProduction', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
   ('CreateOrUpdate', 'CorrugatorProduction', 'Bulksync Export', 'Bulk Sync Export for CorrugatorProduction', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 10, 1),
   ('CreateOrUpdate', 'CorrugatorProduction', 'Realtime Export', 'Real time Export for CorrugatorProduction', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
   ('Acknowledge', 'MachineTransaction', 'Realtime Export', 'Real time Export for MachineTransaction Acknowledgement', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0),
   ('Acknowledge', 'MaterialTransaction', 'Realtime Export', 'Real time Export for MaterialTransaction Acknowledgement', '0/20 * * * * ?', 1, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0);


-- 3. Insert into event_listener_config using the captured IDs
INSERT INTO event_listener_config
    (event_listener_id, event_type, data, api_url, api_key, api_secret, other_attributes, cdate, mdate)
VALUES
	--ReportOrderStatus
    ((SELECT id FROM @temp_new_listener WHERE rownum = 1), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RPOS'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 2), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RPOS'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    -- FinishedGoodsChange
    ((SELECT id FROM @temp_new_listener WHERE rownum = 3), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and (ACTION1 = ''FGLOAD'' OR ACTION1 = ''FGQTY'') order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 4), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and (ACTION1 = ''FGLOAD'' OR ACTION1 = ''FGQTY'') order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    -- WorkInProgress
    ((SELECT id FROM @temp_new_listener WHERE rownum = 5), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and (ACTION1 = ''WPLOAD'' OR ACTION1 = ''WPQTY'') order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 6), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and (ACTION1 = ''WPLOAD'' OR ACTION1 = ''WPQTY'') order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    -- ConvertingSchedule
    ((SELECT id FROM @temp_new_listener WHERE rownum = 7), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCVS'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 8), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCVS'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    -- CorrugatorSchedule
    ((SELECT id FROM @temp_new_listener WHERE rownum = 9), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCSH'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 10), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCSH'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    -- ConvertingProduction
    ((SELECT id FROM @temp_new_listener WHERE rownum = 11), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCVA'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 12), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCVA'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    -- CorrugatorProduction
    ((SELECT id FROM @temp_new_listener WHERE rownum = 13), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCPA'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCPA'' order by TRANSACTIONINDEX', NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME());


-- 4. Insert into event_targets using the captured IDs
INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
VALUES
    ((SELECT id FROM @temp_new_listener WHERE rownum = 1), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.reportorderstatus'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 2), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.reportorderstatus'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 3), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.fgchanged'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 4), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.fgchanged'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 5), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.wip'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 6), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.wip'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 7), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.convschedule'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 8), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.convschedule'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 9), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.corrschedule'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 10), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.corrschedule'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 11), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.convprod'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 12), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.convprod'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 13), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.corrproduction'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'INTEG', 'eflow', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.corrproduction'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 15), 'AC4D', 'eflow', '{"topic": "BOD.DMI.AcknowledgeMachineTransactionCommand.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.machinetransactacknowledge'),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 16), 'AC4D', 'eflow', '{"topic": "BOD.DMI.AcknowledgeMaterialTransactionCommand.4", "schemeAgencyID" : "DMI"}', SYSDATETIME(), SYSDATETIME(), 'BOD', 'corr.export.materialtransactacknowledge');

-- 5. Insert into event_listener_query
INSERT INTO event_listener_query
    (event_listener_id, name, query, description, cdate, mdate)
VALUES
    ((SELECT id FROM @temp_new_listener WHERE rownum = 1), 'reportorderstatus', 'select * from ORDERSTATRPTTRAN with (nolock) where TRANSACTIONINDEX in @Indexes', 'Export of Report Order Status (RPOS)', SYSDATETIME(), SYSDATETIME()), 
	((SELECT id FROM @temp_new_listener WHERE rownum = 2), 'reportorderstatus', 'select * from ORDERSTATRPTTRAN with (nolock) where TRANSACTIONINDEX in @Indexes', 'Export of Report Order Status (RPOS)', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 3), 'fg', 'select CASE WHEN tr.ACTION1 = ''FGLOAD'' THEN ''Create'' WHEN tr.ACTION1 = ''FGQTY'' THEN ''Update'' ELSE tr.ACTION1 END as TransactionType, fg.* from FGLOAD fg with (nolock) left join PSTRANSACTION tr with (nolock) on tr.TRANSACTIONINDEX = fg.TRANSACTIONINDEX where (tr.ACTION1 = ''FGLOAD'' or tr.ACTION1 = ''FGQTY'') and tr.TRANSACTIONINDEX in @Indexes', 'Export of Finished Good change', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 4), 'fg', 'select CASE WHEN tr.ACTION1 = ''FGLOAD'' THEN ''Create'' WHEN tr.ACTION1 = ''FGQTY'' THEN ''Update'' ELSE tr.ACTION1 END as TransactionType, fg.* from FGLOAD fg with (nolock) left join PSTRANSACTION tr with (nolock) on tr.TRANSACTIONINDEX = fg.TRANSACTIONINDEX where (tr.ACTION1 = ''FGLOAD'' or tr.ACTION1 = ''FGQTY'') and tr.TRANSACTIONINDEX in @Indexes', 'Export of Finished Good change', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 5), 'wip', 'select CASE WHEN tr.ACTION1 = ''WPLOAD'' THEN ''Create'' WHEN tr.ACTION1 = ''WPQTY'' THEN ''Update'' ELSE tr.ACTION1 END as TransactionType, fg.* from FGLOAD fg with (nolock) left join PSTRANSACTION tr with (nolock) on tr.TRANSACTIONINDEX = fg.TRANSACTIONINDEX where (tr.ACTION1 = ''WPLOAD'' or tr.ACTION1 = ''WPQTY'') and tr.TRANSACTIONINDEX in @Indexes', 'Export of Work in Progress', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 6), 'wip', 'select CASE WHEN tr.ACTION1 = ''WPLOAD'' THEN ''Create'' WHEN tr.ACTION1 = ''WPQTY'' THEN ''Update'' ELSE tr.ACTION1 END as TransactionType, fg.* from FGLOAD fg with (nolock) left join PSTRANSACTION tr with (nolock) on tr.TRANSACTIONINDEX = fg.TRANSACTIONINDEX where (tr.ACTION1 = ''WPLOAD'' or tr.ACTION1 = ''WPQTY'') and tr.TRANSACTIONINDEX in @Indexes', 'Export of Work in Progress', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 7), 'convertingschedule', 'select * from CONVERTSCHEDULE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Schedules', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 8), 'convertingschedule', 'select * from CONVERTSCHEDULE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Schedules', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 9), 'corrugatorschedule', 'select * from CORRUGATORSCHEDULE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Corrugator Schedules', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 10), 'corrugatorschedule', 'select * from CORRUGATORSCHEDULE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Corrugator Schedules', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 11), 'convertingproduction', 'select * from CONVERTPROD with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Production', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 11), 'convertingdown', 'select * from CONVERTDOWN with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Down Time', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 11), 'convertingwaste', 'select * from CONVERTWASTE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Waste', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 12), 'convertingproduction', 'select * from CONVERTPROD with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Production', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 12), 'convertingdown', 'select * from CONVERTDOWN with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Down Time', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 12), 'convertingwaste', 'select * from CONVERTWASTE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Waste', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 13), 'corrproduction', 'select * from CORRUGATORPROD with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Corrugator Production', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 13), 'corrdown', 'select * from CORRUGATORDOWN with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Down Time', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 13), 'corrwaste', 'select * from CORRUGATORWASTE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Waste', SYSDATETIME(), SYSDATETIME()),
    ((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'corrproduction', 'select * from CORRUGATORPROD with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Corrugator Production', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'corrdown', 'select * from CORRUGATORDOWN with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Down Time', SYSDATETIME(), SYSDATETIME()),
	((SELECT id FROM @temp_new_listener WHERE rownum = 14), 'corrwaste', 'select * from CORRUGATORWASTE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX', 'Export of Converting Waste', SYSDATETIME(), SYSDATETIME());

   --updating productionorder query
   UPDATE event_listener_config SET data='WITH RankedOrders AS (
    SELECT 
        o.OrderLink,
        tr.DataInt2,
        tr.TransactionLink,
        ROW_NUMBER() OVER (PARTITION BY o.OrderLink ORDER BY tr.TransactionLink DESC) AS rn
    FROM transact tr WITH (NOLOCK)
    JOIN Orders o WITH (NOLOCK) ON o.OrderLink = tr.DataInt2
    WHERE 
        o.pbsordertype IN (1, 3)        
)
SELECT 
    OrderLink,
    DataInt2,
    TransactionLink
FROM RankedOrders
WHERE rn = 1
ORDER BY TransactionLink' WHERE id=( SELECT TOP 1 id FROM event_listener WHERE entity_name='Productionorder' AND destination='Bulk Export')
UPDATE event_listener_config SET data='WITH RankedOrders AS (
    SELECT
        o.OrderLink,
        tr.DataInt2,
        tr.TransactionLink,
        ROW_NUMBER() OVER (PARTITION BY o.OrderLink ORDER BY tr.TransactionLink DESC) AS rn
    FROM transact tr WITH (NOLOCK)
    JOIN Orders o WITH (NOLOCK) ON o.OrderLink = tr.DataInt2
    WHERE
        o.pbsordertype IN (1, 3)
        AND tr.TransactionLink > {CorrSuiteIntg;ExportProductionOrder}
)
SELECT
    OrderLink,
    DataInt2,
    TransactionLink
FROM RankedOrders
WHERE rn = 1
ORDER BY TransactionLink' where id=( SELECT TOP 1 id FROM event_listener WHERE entity_name='Productionorder' AND destination='Real time Export')
--end updating productionorder query

--CTI-24290 -Category Label is showing Wrong

UPDATE event_listener SET bulksync=1 WHERE destination='Bulk Export' AND entity_name='Itemspec'
UPDATE event_listener SET bulksync=1 WHERE destination='Bulk Export' AND entity_name='ProductionOrder'

--END CTI-24290 -Category Label is showing Wrong

 UPDATE event_listener_config SET data='select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.BillToLink is null) and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink' WHERE id=( SELECT TOP 1 id FROM event_listener WHERE entity_name='customer' AND destination='Bulksync Export')
UPDATE event_listener_config SET data='select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.BillToLink is null) and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink' where id=( SELECT TOP 1 id FROM event_listener WHERE entity_name='customer' AND destination='Realtime Export')

