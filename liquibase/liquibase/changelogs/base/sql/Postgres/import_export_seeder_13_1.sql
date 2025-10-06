-- Begin event_listener
INSERT INTO "event_listener" 
    ("id", "event_name", "entity_name", "destination", "description", "frequency", "batch_size", "lastscantime", "status", "is_active", "cdate", "mdate", "groupname", "sequence", "run_status", "nap_time", "bulksync", "tag", "color") 
    VALUES 
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ReportOrderStatus', 'Bulksync Export', 'Bulk Sync Export for Order status change', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 10,'t', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ReportOrderStatus', 'Realtime Export', 'Real time Export for Order status change', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00'),
	
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'FinishedGoodsChange', 'Bulksync Export', 'Bulk Sync Export for Finished Goods', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 10,'t', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'FinishedGoodsChange', 'Realtime Export', 'Real time Export for Finished Goods', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00'),	
    
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'WorkInProgress', 'Bulksync Export', 'Bulk Sync Export for WorkInProgress', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 10,'t', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'WorkInProgress', 'Realtime Export', 'Real time Export for WorkInProgress', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00'),
	
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ConvertingSchedule', 'Bulksync Export', 'Bulk Sync Export for ConvertingSchedule', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 10,'t', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ConvertingSchedule', 'Realtime Export', 'Real time Export for ConvertingSchedule', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00'),

    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'CorrugatorSchedule', 'Bulksync Export', 'Bulk Sync Export for CorrugatorSchedule', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 10,'t', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'CorrugatorSchedule', 'Realtime Export', 'Real time Export for CorrugatorSchedule', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00'),

    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ConvertingProduction', 'Bulksync Export', 'Bulk Sync Export for ConvertingProduction', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 10,'t', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'ConvertingProduction', 'Realtime Export', 'Real time Export for ConvertingProduction', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00'),

    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'CorrugatorProduction', 'Bulksync Export', 'Bulk Sync Export for CorrugatorProduction', '0/20 * * * * ?', 20, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 10,'t', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'CreateOrUpdate', 'CorrugatorProduction', 'Realtime Export', 'Real time Export for CorrugatorProduction', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'Acknowledge', 'MachineTransaction', 'Realtime Export', 'Real time Export for MachineTransaction Acknowledgement', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00'),
    (nextval('event_listener_id_seq'), 'Acknowledge', 'MaterialTransaction', 'Realtime Export', 'Real time Export for MaterialTransaction Acknowledgement', '0/20 * * * * ?', 1, 0, 0, 'f', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0,'f', 'InitialSeed', '#00DD00');
	

--End event_listener

--Begin event_listener_config

INSERT INTO "event_listener_config" 
("id", "event_listener_id", "event_type", "data", "api_url", "api_key", "api_secret", "other_attributes", "cdate", "mdate") 
VALUES 
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'ReportOrderStatus' AND bulksync = 't' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RPOS'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'ReportOrderStatus' AND bulksync = 'f' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RPOS'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	 
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'FinishedGoodsChange' AND bulksync = 't' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and (ACTION1 = ''FGLOAD'' OR ACTION1 = ''FGQTY'') order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'FinishedGoodsChange' AND bulksync = 'f' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and (ACTION1 = ''FGLOAD'' OR ACTION1 = ''FGQTY'') order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	 
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'WorkInProgress' AND bulksync = 't' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and (ACTION1 = ''WPLOAD'' OR ACTION1 = ''WPQTY'') order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'WorkInProgress' AND bulksync = 'f' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and (ACTION1 = ''WPLOAD'' OR ACTION1 = ''WPQTY'') order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	 
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'ConvertingSchedule' AND bulksync = 't' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCVS'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'ConvertingSchedule' AND bulksync = 'f' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCVS'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	 
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorSchedule' AND bulksync = 't' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCSH'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorSchedule' AND bulksync = 'f' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCSH'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	 
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 't' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCVA'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 'f' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCVA'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	 
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 't' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCPA'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_config_id_seq'), 
     (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 'f' LIMIT 1), 
	 'query', 'select TRANSACTIONINDEX from PSTRANSACTION with (nolock) where (PROCESSED = 0 or PROCESSED is null) and ACTION1 = ''RCPA'' order by TRANSACTIONINDEX', 
	 NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);   
	 
--End event_listener_config

--Begin event_targets
	 
INSERT INTO "event_targets" 
("id", "event_listener_id", "destination", "type", "attributes", "cdate", "mdate", "format", "eventclass") 
VALUES 
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ReportOrderStatus' AND bulksync = 't' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.reportorderstatus'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ReportOrderStatus' AND bulksync = 'f' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.reportorderstatus'),

(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'FinishedGoodsChange' AND bulksync = 't' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.fgchanged'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'FinishedGoodsChange' AND bulksync = 'f' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.fgchanged'),

(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'WorkInProgress' AND bulksync = 't' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.wip'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'WorkInProgress' AND bulksync = 'f' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.wip'),

(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingSchedule' AND bulksync = 't' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.convschedule'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingSchedule' AND bulksync = 'f' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.convschedule'),

(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorSchedule' AND bulksync = 't' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.corrschedule'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorSchedule' AND bulksync = 'f' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.corrschedule'),

(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 't' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.convprod'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 'f' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.convprod'),

(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 't' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.corrproduction'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 'f' LIMIT 1), 'INTEG', 'eflow', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.corrproduction'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'MachineTransaction' AND event_name = 'Acknowledge' AND bulksync = 'f' LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.AcknowledgeMachineTransactionCommand.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.machinetransactacknowledge'),
(nextval('event_targets_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'MaterialTransaction' AND event_name = 'Acknowledge' AND bulksync = 'f' LIMIT 1), 'AC4D', 'eflow', '{"topic": "BOD.DMI.AcknowledgeMaterialTransactionCommand.4", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'BOD', 'corr.export.materialtransactacknowledge');

-- End event_targets

--Begin event_listener_query

INSERT INTO "event_listener_query" 
("id", "event_listener_id", "name", "query", "description", "cdate", "mdate") 
VALUES 
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ReportOrderStatus' AND bulksync = 't' LIMIT 1), 
	'reportorderstatus', 'select * from ORDERSTATRPTTRAN with (nolock) where TRANSACTIONINDEX in @Indexes',
    'Export of Report Order Status (RPOS)', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ReportOrderStatus' AND bulksync = 'f' LIMIT 1), 
	'reportorderstatus', 'select * from ORDERSTATRPTTRAN with (nolock) where TRANSACTIONINDEX in @Indexes',
    'Export of Report Order Status (RPOS)', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'FinishedGoodsChange' AND bulksync = 't' LIMIT 1), 
	'fg', 'select 
    CASE 
        WHEN tr.ACTION1 = ''FGLOAD'' THEN ''Create'' 
        WHEN tr.ACTION1 = ''FGQTY'' THEN ''Update'' 
        ELSE tr.ACTION1 
    END as TransactionType, 
    fg.* 
	from FGLOAD fg with (nolock)
	left join PSTRANSACTION tr with (nolock) on tr.TRANSACTIONINDEX = fg.TRANSACTIONINDEX 
	where (tr.ACTION1 = ''FGLOAD'' or tr.ACTION1 = ''FGQTY'') and tr.TRANSACTIONINDEX in @Indexes',
    'Export of Finshed Good change', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'FinishedGoodsChange' AND bulksync = 'f' LIMIT 1), 
	'fg', 'select 
    CASE 
        WHEN tr.ACTION1 = ''FGLOAD'' THEN ''Create'' 
        WHEN tr.ACTION1 = ''FGQTY'' THEN ''Update'' 
        ELSE tr.ACTION1 
    END as TransactionType, 
    fg.* 
	from FGLOAD fg with (nolock) 
	left join PSTRANSACTION tr with (nolock) on tr.TRANSACTIONINDEX = fg.TRANSACTIONINDEX 
	where (tr.ACTION1 = ''FGLOAD'' or tr.ACTION1 = ''FGQTY'') and tr.TRANSACTIONINDEX in @Indexes',
    'Export of Finshed Good change', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'WorkInProgress' AND bulksync = 't' LIMIT 1), 
	'wip', 'select 
    CASE 
        WHEN tr.ACTION1 = ''WPLOAD'' THEN ''Create'' 
        WHEN tr.ACTION1 = ''WPQTY'' THEN ''Update'' 
        ELSE tr.ACTION1 
    END as TransactionType, 
    fg.* 
	from FGLOAD fg with (nolock) 
	left join PSTRANSACTION tr with (nolock) on tr.TRANSACTIONINDEX = fg.TRANSACTIONINDEX 
	where (tr.ACTION1 = ''WPLOAD'' or tr.ACTION1 = ''WPQTY'') and tr.TRANSACTIONINDEX in @Indexes',
    'Export of Work in Progress', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'WorkInProgress' AND bulksync = 'f' LIMIT 1), 
	'wip', 'select 
    CASE 
        WHEN tr.ACTION1 = ''WPLOAD'' THEN ''Create'' 
        WHEN tr.ACTION1 = ''WPQTY'' THEN ''Update'' 
        ELSE tr.ACTION1 
    END as TransactionType, 
    fg.* 
	from FGLOAD fg with (nolock) 
	left join PSTRANSACTION tr with (nolock) on tr.TRANSACTIONINDEX = fg.TRANSACTIONINDEX 
	where (tr.ACTION1 = ''WPLOAD'' or tr.ACTION1 = ''WPQTY'') and tr.TRANSACTIONINDEX in @Indexes',
    'Export of Work in Progress', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingSchedule' AND bulksync = 't' LIMIT 1), 
	'convertingschedule', 'select * from CONVERTSCHEDULE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Schedules', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingSchedule' AND bulksync = 'f' LIMIT 1), 
	'convertingschedule', 'select * from CONVERTSCHEDULE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Schedules', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorSchedule' AND bulksync = 't' LIMIT 1), 
	'corrugatorschedule', 'select * from CORRUGATORSCHEDULE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Corrugator Schedules', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorSchedule' AND bulksync = 'f' LIMIT 1), 
	'corrugatorschedule', 'select * from CORRUGATORSCHEDULE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Corrugator Schedules', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 't' LIMIT 1), 
	'convertingproduction', 'select * from CONVERTPROD with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Production', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 't' LIMIT 1), 
	'convertingdown', 'select * from CONVERTDOWN with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Down Time', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 't' LIMIT 1), 
	'convertingwaste', 'select * from CONVERTWASTE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Waste', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 'f' LIMIT 1), 
	'convertingproduction', 'select * from CONVERTPROD with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Production', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 'f' LIMIT 1), 
	'convertingdown', 'select * from CONVERTDOWN with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Down Time', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'ConvertingProduction' AND bulksync = 'f' LIMIT 1), 
	'convertingwaste', 'select * from CONVERTWASTE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Waste', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
	
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 't' LIMIT 1), 
	'corrproduction', 'select * from CORRUGATORPROD with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Production', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 't' LIMIT 1), 
	'corrdown', 'select * from CORRUGATORDOWN with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Down Time', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 't' LIMIT 1), 
	'corrwaste', 'select * from CORRUGATORWASTE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Waste', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 'f' LIMIT 1), 
	'corrproduction', 'select * from CORRUGATORPROD with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Production', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 'f' LIMIT 1), 
	'corrdown', 'select * from CORRUGATORDOWN with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Down Time', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('event_listener_query_id_seq'), (SELECT id FROM event_listener WHERE entity_name = 'CorrugatorProduction' AND bulksync = 'f' LIMIT 1), 
	'corrwaste', 'select * from CORRUGATORWASTE with (nolock) where TRANSACTIONINDEX in @Indexes order by TRANSACTIONINDEX',
    'Export of Converting Waste', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

--End event_listener_query


--updating productionorder query

UPDATE event_listener_config SET data = $$
WITH RankedOrders AS (
    SELECT 
        o."OrderLink",
        tr."DataInt2",
        tr."TransactionLink",
        ROW_NUMBER() OVER (PARTITION BY o."OrderLink" ORDER BY tr."TransactionLink" DESC) AS rn
    FROM transact tr
    JOIN Orders o ON o."OrderLink" = tr."DataInt2"
    WHERE 
        o."pbsordertype" IN (1, 3)
)
SELECT 
    "OrderLink",
    "DataInt2",
    "TransactionLink"
FROM RankedOrders
WHERE rn = 1
ORDER BY "TransactionLink"
$$
WHERE id = (
    SELECT id FROM event_listener WHERE entity_name = 'Productionorder' AND destination = 'Bulk Export' LIMIT 1
);

UPDATE event_listener_config SET data = $$
WITH RankedOrders AS (
    SELECT
        o."OrderLink",
        tr."DataInt2",
        tr."TransactionLink",
        ROW_NUMBER() OVER (PARTITION BY o."OrderLink" ORDER BY tr."TransactionLink" DESC) AS rn
    FROM transact tr
    JOIN Orders o ON o."OrderLink" = tr."DataInt2"
    WHERE
        o."pbsordertype" IN (1, 3)
        AND tr."TransactionLink" > $1 -- Replace $1 with your parameter or value
)
SELECT
    "OrderLink",
    "DataInt2",
    "TransactionLink"
FROM RankedOrders
WHERE rn = 1
ORDER BY "TransactionLink"
$$
WHERE id = (
    SELECT id FROM event_listener WHERE entity_name = 'Productionorder' AND destination = 'Real time Export' LIMIT 1
);
--end updating productionorder query

--CTI-24290 -Category Label is showing Wrong

UPDATE event_listener SET bulksync = 't' WHERE destination = 'Bulk Export' AND entity_name = 'Itemspec';
UPDATE event_listener SET bulksync = 't' WHERE destination = 'Bulk Export' AND entity_name = 'Productionorder';

--END CTI-24290 -Category Label is showing Wrong

UPDATE event_listener_config SET data = $$
select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.BillToLink is null) and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink
$$
WHERE id = (
    SELECT id FROM event_listener WHERE entity_name = 'Customer' AND destination = 'Bulksync Export' LIMIT 1
);

UPDATE event_listener_config SET data = $$
select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0) and (customer.BillToLink is null) and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink
$$
WHERE id = (
    SELECT id FROM event_listener WHERE entity_name = 'Customer' AND destination = 'Realtime Export' LIMIT 1
);