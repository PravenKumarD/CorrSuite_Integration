-- -------------------------------------------------------------
-- TablePlus 6.2.1(578)
--
-- https://tableplus.com/
--
-- Database: ctiintg
-- Generation Time: 2025-02-05 14:35:43.1720
-- -------------------------------------------------------------


INSERT INTO "public"."event_listener" ("id", "event_name", "entity_name", "destination", "description", "frequency", "batch_size", "lastscantime", "status", "is_active", "cdate", "mdate", "groupname", "sequence", "run_status", "nap_time", "bulksync") VALUES
(1, 'schedule', 'schedule', 'PF4D', 'Export Schedule to PF4D', '0/10 * * * * ?', 10, 0, 0, 't', '2025-01-31 14:29:39.845024', '2025-01-31 14:29:39.845024', 'none', 0, 0, 0,'f'),
(2, 'flute', 'flute', 'corrdb', 'Import Flute to Corr DB', 'apiendpoint', 0, 0, 0, 't', '2025-02-03 08:40:26.718981', '2025-02-03 08:40:26.718981', 'none', 0, 0, 0,'f'),
(3, 'machines', 'machines', 'PF4D', 'Export Machines to PF4D', '0/20 * * * * ?', 10, 0, 0, 't', '2025-02-04 03:27:37.68281', '2025-02-04 03:27:37.68281', 'none', 0, 0, 0,'f'),
(4, 'plants', 'plants', 'bulksync', 'Bulk Sync Export for plants', '0/20 * * * * ?', 50, 0, 0, 't', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'Group1', 1, 0, 10,'t'),
(5, 'plants', 'plants', 'realtimesync', 'Real time Export for plants', '0/20 * * * * ?', 1, 0, 0, 't', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'none', 0, 0, 0,'f'),
(6, 'machines', 'machines', 'bulksync', 'Bulk Sync Export for machines', '0/20 * * * * ?', 50, 0, 0, 't','2025-03-11 12:42:52.026189','2025-03-11 12:42:52.026189', 'Group1', 2, 0,10,'t'),
(7, 'machines', 'machines', 'realtimesync', 'Real time Export for machines', '0/20 * * * * ?', 1, 0, 0, 't', '2025-03-11 12:45:06.424774', '2025-03-11 12:45:06.424774', 'none', 0, 0,0,'f');

INSERT INTO "public"."event_listener_config" ("id", "event_listener_id", "event_type", "data", "api_url", "api_key", "api_secret", "other_attributes", "cdate", "mdate") VALUES
(1, 1, 'query', 'with myComb as
(
select 
	o.OrderLink,
	cast(MAX(t.EstimatedStopTime) AS datetime) as StopTime,
	MAX(b.cblineupitemid) as SetupID
    from Orders o
    inner join Customer c on c.CustomerLink=o.CustomerLink
    inner join Grade g on g.GradeLink = o.GradeLink
    inner join Spec s on s.SpecLink = o.SpecLink
    inner join Operation p on p.OrderLink=o.OrderLink and p.CombinationLink>0
	inner join Combination b on b.CombinationLink=p.CombinationLink
	inner join CombinationEstimatedTime t on t.CombinationLink=b.CombinationLink
    inner join Machine m on m.AreaLink=p.OPMachineLink
	group by o.OrderLink
),
myOpenOrders as
(
    select 
    o.OrderID,
    o.OrderLink,
    c.CustID,
    c.CustomerLink,
    c.NameupPercase as CustomerName,
    c.CustomerShortName,
    o.TotalItemsRequired as Quantity,
    o.SpecialInstructions,
    s.SpecID,
    s.SpecLink,
    o.CustItemID,
    g.Flute,
    g.GradeID,
    s.StyleCode,
    o.BlankWidth,
    o.BlankLength,
    s.ItemWidth,
    s.ItemLength,
    s.ItemDepth,
    o.BlankWidth as SheetWidth,
    o.BlankLength as SheetLength,
    o.Station1,
    o.Station2,
    o.Station3,
    o.OrderType,
	dateadd(day, 1*1, o.DueDateTime) as DueDateTime,
    dateadd(day, 1*1, o.LateProductionDateTime) as LateProductionDateTime,
    getdate() as CurrentDateTime,
	dateadd(day, -2, b.StopTime) as CorrStopDateTime,
	(select dateadd(day, -2, cast(MAX(EstimatedStopTime) AS datetime)) from CombinationEstimatedTime) as CorrEndOfSchedule,
	b.SetupID
    from Orders o
    inner join Customer c on c.CustomerLink=o.CustomerLink
    inner join Grade g on g.GradeLink = o.GradeLink
    inner join Spec s on s.SpecLink = o.SpecLink
	left outer join myComb b on b.OrderLink=o.OrderLink

    	WHERE o.OrderLink>0
         AND o.TrackingStatus <= 50 
  AND o.OrderType IN (0, 4, 6) 
  AND PBSOrderType IN (1, 3)

    --where o.DueDateTime < ''2024-07-20''

    --where dateadd(day, -46, o.DueDateTime) > ''2024-06-07''
    --where o.TrackingStatus <= 60 and p.FProjectedRunningRate > 0 and isnull(o.Station3,'''')<>'''' and isnull(o.SplitNumber,0)=0 and o.DueDateTime > ''2024-03-31'' and o.OrderLink>=63877--and OrderType in (0,4) --and Station2 is null and p.FProjectedRunningRate > 0
    )

    select 
    *
    from myOpenOrders 
    order by DueDateTime, OrderLink
', NULL, NULL, NULL, NULL, '2025-01-31 14:30:47.339477', '2025-01-31 14:30:47.339477'),
(2, 2, 'in-api', '', NULL, NULL, NULL, NULL, '2025-02-03 08:42:12.557806', '2025-02-03 08:42:12.557806'),
(3, 3, 'pf4d', 'select
                m.AreaLink, 
                m.MachineID, 
                m.MachineType,
                m.MachineDescription, 
                m.MaxColors, 
                m.SetupAdjustment, 
                m.AverageRunningSpeed, 
                m.MaximumSetupDuration, 
                m.MaxKicks, 
                m.StationClass,
                s.StationClassDescription
                from Machine m
                left outer join StationClass s on s.StationClassLink = m.StationClass
                where m.MachineType <> 1 and isnull(m.DeletedFlag, 0) = 0 and m.MachineScheduled > 0 and m.StationClass > 0
                order by AreaLink desc', NULL, NULL, NULL, NULL, '2025-02-04 03:27:41.008215', '2025-02-04 03:27:41.008215'),
(4, 4, 'query', 'Select Plantlink, PlantID, PlantName, 
                (select 
                    case 
                    when setting is not null then IIF(setting = ''Metric'', ''true'', ''false'') 
                    else IIF(defaultvalue = ''Metric'', ''true'', ''false'')   
                    end UnitSetting 
                 from configsettingsrecdict rd 
                 left join configsettings cs on cs.item = rd.item 
                 where rd.item like ''%Units of Measure%''
                ) MetricIndicator
                from Plant where (plantlink > 0) order by Plant.Plantlink', NULL, NULL, NULL, NULL, '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281'),
(5, 5, 'query', 'Select Plantlink, PlantID, PlantName, 
                (select 
                    case 
                    when setting is not null then IIF(setting = ''Metric'', ''true'', ''false'') 
                    else IIF(defaultvalue = ''Metric'', ''true'', ''false'')   
                    end UnitSetting 
                 from configsettingsrecdict rd 
                 left join configsettings cs on cs.item = rd.item 
                 where rd.item like ''%Units of Measure%''
                ) MetricIndicator
                from Plant where (isnull(DataInt2302,0) = 0)  and (plantlink > 0) order by Plant.Plantlink', NULL, NULL, NULL, NULL, '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281'),
(6,6, 'query', 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription, (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType from machine m join Plant p on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) and (m.PlantLink > 0) and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1) order by m.AreaLink',
                NULL, NULL, NULL, NULL, '2025-03-11 14:12:08.230907', '2025-03-11 14:12:08.230907'),
(7,7, 'query', 'select p.PlantID,m.AreaLink,m.MachineID, m.MachineDescription, (m.MachineDescription + '' DefConfig'') Defconfig, m.RestrictedFeedBackFlag,m.DataInt2302,m.MachineType from machine m join Plant p on m.PlantLink = p.PlantLink where (m.RestrictedFeedBackFlag = 1) and (isnull(m.DataInt2302, 0) = 0) and (m.PlantLink > 0) and (m.arealink > 0) and (isnull(m.deletedflag,0) = 0) and (m.MachineType > 1) order by m.AreaLink',
                NULL, NULL, NULL, NULL, '2025-03-11 14:13:29.23529', '2025-03-11 14:13:29.23529');

INSERT INTO "public"."event_targets" ("id", "event_listener_id", "destination", "type", "attributes", "cdate", "mdate", "format", "eventclass") VALUES
(1, 1, 'PF4D', 'eflow', '{"topic": "raddius.demo.test.1"}', '2025-02-01 05:27:21.139152', '2025-02-01 05:27:21.139152', 'BOD', 'corr.schedules'),
(2, 1, 'AC4D', 'eflow', NULL, '2025-02-01 05:34:15.488459', '2025-02-01 05:34:15.488459', 'json', NULL),
(3, 2, 'CORR', 'db', NULL, '2025-02-03 08:44:10.414072', '2025-02-03 08:44:10.414072', 'table', ''),
(4, 3, 'PF4D', 'eflow', NULL, '2025-02-04 03:27:43.656098', '2025-02-04 03:27:43.656098', 'BOD', 'cti.integration.machines_export'),
(5, 4, 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'BOD', 'corr.export.plants'),
(6, 5, 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-10 11:05:37.68281', '2025-03-10 11:05:37.68281', 'BOD', 'corr.export.plants'),
(7, 6, 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-11 14:30:11.411595', '2025-03-11 14:30:11.411595', 'BOD', 'corr.export.machines'),
(8, 7, 'AC4D', 'eflow', '{"topic": "BOD.DMI.ProcessField.4", "schemeAgencyID" : "DMI"}', '2025-03-11 14:31:05.014097', '2025-03-11 14:31:05.014097', 'BOD', 'corr.export.machines');