-- SQL Server Seeder for Receipt Export Event Listeners (Version 13.2)
-- This adds Receipt Export event listeners to the existing CorrSuiteIntegration system
-- Receipts will be exported to the standard integration endpoint alongside other entity data
-- Updated to include Payable Receipts and Drop Ship Invoice export for Business Central integration

-- Table variable to capture inserted event_listener IDs
DECLARE @temp_receipt_listeners TABLE (
    rownum INT IDENTITY(1,1) PRIMARY KEY,
    id INT
);

-- Insert Receipt Export event listeners using standard integration pattern
INSERT INTO event_listener
    (event_name, entity_name, destination, description, frequency, batch_size, lastscantime, status, is_active, cdate, mdate, groupname, sequence, run_status, nap_time, bulksync, tag, color)
OUTPUT INSERTED.id INTO @temp_receipt_listeners(id)
VALUES
    ('CreateOrUpdate', 'Receipt', 'Bulksync Export', 'Bulk Sync Export for Receipt data', '0/20 * * * * ?', 100, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 16, 0, 10, 1, 'ReceiptExport', '#0088DD'),
    ('CreateOrUpdate', 'Receipt', 'Realtime Export', 'Real time Export for Receipt data', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0, 'ReceiptExport', '#0088DD'),
    ('CreateOrUpdate', 'RollstockReceipt', 'Bulksync Export', 'Bulk Sync Export for Rollstock Receipt data', '0/20 * * * * ?', 50, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 17, 0, 10, 1, 'ReceiptExport', '#0088DD'),
    ('CreateOrUpdate', 'RollstockReceipt', 'Realtime Export', 'Real time Export for Rollstock Receipt data', '0/20 * * * * ?', 10, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0, 'ReceiptExport', '#0088DD'),
    ('CreateOrUpdate', 'PayableReceipt', 'Bulksync Export', 'Bulk Sync Export for Payable Receipt data', '0/20 * * * * ?', 100, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'Group1', 18, 0, 10, 1, 'PayableInvoiceExport', '#00DD88'),
    ('CreateOrUpdate', 'PayableReceipt', 'Realtime Export', 'Real time Export for Payable Receipt data', '0/20 * * * * ?', 20, 0, 0, 0, SYSDATETIME(), SYSDATETIME(), 'none', 0, 0, 0, 0, 'PayableInvoiceExport', '#00DD88');

-- Insert event listener configurations
INSERT INTO event_listener_config 
(event_listener_id, event_type, data, api_url, api_key, api_secret, other_attributes, cdate, mdate) 
VALUES 
-- Receipt Bulk Sync Configuration
((SELECT id FROM event_listener WHERE entity_name = 'Receipt' AND bulksync = 1 AND tag = 'ReceiptExport'),
 'query', 
 'SELECT o.OrderLink, o.OrderID, o.PartID, o.SpecID,o.SpecLink, o.CustPO, o.CustItemID, o.DateTimeEntered, s.SupplierLink, s.SupplierID as SupplierCode, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact,c.CurrType, o.PricePerArea, o.BlanksRequired, o.BlankLength, o.BlankWidth, op.OperationLink, op.ReceiptID, op.ReceiptUOM, op.ReceiptInvoiceDate, op.ReceiptDueDate, op.UnitCost, op.PartialReceipt, op.SupplierPODate, op.OPRunStartDateTime as ReceiptRunStartDate, op.OPRunStopDateTime as ReceiptRunStopDate, op.FPiecesGoodout as ReceiptQuantity, op.HostOperationID as OperationHostID, op.OPLineupItemID as OperationLineupItemID, o.ProductDescription, o.HostProductID, o.SheetBoardSupplierOrderID, ii.UnitCount as InvoiceUnitCount, ii.PricePerUnit as InvoicePricePerUnit, ii.CostPerUnit as InvoiceCostPerUnit, ii.UnitName as InvoiceUnitName, ii.Description as InvoiceDescription, ii.HostCode as InvoiceHostCode, o.PlantLink, ii.PCFlag, o.TrackingStatus, m.ReceivingMachineFlag, m.OutsideProcessingFlag, op.OPUploaded FROM [Orders] o LEFT JOIN Supplier s ON o.SheetSupplierLink = s.SupplierLink LEFT JOIN Operation op ON o.OrderLink = op.OrderLink LEFT JOIN Machine m ON op.OPMachineLink = m.AreaLink LEFT JOIN Currency c ON o.CurrencyLink=c.CurrencyLink LEFT JOIN InvoiceItem ii ON o.OrderLink = ii.OrderLink WHERE m.ReceivingMachineFlag = 1 AND op.OPState >= 60 AND o.SheetSupplierLink IS NOT NULL AND (o.DeletedFlag IS NULL OR o.DeletedFlag = 0) AND (s.DeletedFlag IS NULL OR s.DeletedFlag = 0) AND (op.OPUploaded IS NULL OR (op.OPUploaded & 1) = 0) ORDER BY op.OrderLink, op.SplitNumber', 
 NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

-- Receipt Real-time Configuration  
((SELECT id FROM event_listener WHERE entity_name = 'Receipt' AND bulksync = 0 AND tag = 'ReceiptExport'),
 'query', 
 'SELECT o.OrderLink, o.OrderID, o.PartID, o.SpecID,o.SpecLink, o.CustPO, o.CustItemID, o.DateTimeEntered, s.SupplierLink, s.SupplierID as SupplierCode, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact,c.CurrType, o.PricePerArea, o.BlanksRequired, o.BlankLength, o.BlankWidth, op.OperationLink, op.ReceiptID, op.ReceiptUOM, op.ReceiptInvoiceDate, op.ReceiptDueDate, op.UnitCost, op.PartialReceipt, op.SupplierPODate, op.OPRunStartDateTime as ReceiptRunStartDate, op.OPRunStopDateTime as ReceiptRunStopDate, op.FPiecesGoodout as ReceiptQuantity, op.HostOperationID as OperationHostID, op.OPLineupItemID as OperationLineupItemID, o.ProductDescription, o.HostProductID, o.SheetBoardSupplierOrderID, ii.UnitCount as InvoiceUnitCount, ii.PricePerUnit as InvoicePricePerUnit, ii.CostPerUnit as InvoiceCostPerUnit, ii.UnitName as InvoiceUnitName, ii.Description as InvoiceDescription, ii.HostCode as InvoiceHostCode, o.PlantLink, ii.PCFlag, o.TrackingStatus, m.ReceivingMachineFlag, m.OutsideProcessingFlag, op.OPUploaded FROM [Orders] o LEFT JOIN Supplier s ON o.SheetSupplierLink = s.SupplierLink LEFT JOIN Operation op ON o.OrderLink = op.OrderLink LEFT JOIN Machine m ON op.OPMachineLink = m.AreaLink LEFT JOIN Currency c ON o.CurrencyLink=c.CurrencyLink LEFT JOIN InvoiceItem ii ON o.OrderLink = ii.OrderLink WHERE m.ReceivingMachineFlag = 1 AND op.OPState >= 60 AND o.SheetSupplierLink IS NOT NULL AND (o.DeletedFlag IS NULL OR o.DeletedFlag = 0) AND (s.DeletedFlag IS NULL OR s.DeletedFlag = 0) AND (op.OPUploaded IS NULL OR (op.OPUploaded & 1) = 0) ORDER BY op.OrderLink, op.SplitNumber', 
 NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

 ((SELECT id FROM event_listener WHERE entity_name = 'RollstockReceipt' AND bulksync = 1 AND tag = 'ReceiptExport'),
 'query', 
 'SELECT rrh.RollRcptLink, rrh.ShipmentID, s.SupplierLink, s.SupplierID as SupplierCode, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact, rrh.ShipDate, rrh.RcvdDate, rrh.PlantLink, ri.SuppIdent, ri.LinealInit, ri.MillWidth, ri.Width, ri.CostOfRoll1, pg.PaperGradeID, rph.PoIdent FROM RollRcptHead rrh LEFT JOIN Supplier s ON rrh.SupplierLink = s.SupplierLink LEFT JOIN RollInventory ri ON rrh.ShipmentID = ri.ShipmentID LEFT JOIN PaperGrade pg ON ri.PaperGradeLink = pg.PaperGradeLink LEFT JOIN RollPOHead rph ON ri.RollPOLink = rph.RollPOLink WHERE rrh.RcptStatus = 1 AND rrh.RemoteShipFlag = 0 AND (rrh.Uploaded IS NULL OR rrh.Uploaded = 0) AND (s.DeletedFlag IS NULL OR s.DeletedFlag = 0) ORDER BY rrh.RcvdDate', 
 NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

-- Rollstock Receipt Real-time Configuration
((SELECT id FROM event_listener WHERE entity_name = 'RollstockReceipt' AND bulksync = 0 AND tag = 'ReceiptExport'),
 'query', 
 'SELECT rrh.RollRcptLink, rrh.ShipmentID, s.SupplierLink, s.SupplierID as SupplierCode, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact, rrh.ShipDate, rrh.RcvdDate, rrh.PlantLink, ri.SuppIdent, ri.LinealInit, ri.MillWidth, ri.Width, ri.CostOfRoll1, pg.PaperGradeID, rph.PoIdent FROM RollRcptHead rrh LEFT JOIN Supplier s ON rrh.SupplierLink = s.SupplierLink LEFT JOIN RollInventory ri ON rrh.ShipmentID = ri.ShipmentID LEFT JOIN PaperGrade pg ON ri.PaperGradeLink = pg.PaperGradeLink LEFT JOIN RollPOHead rph ON ri.RollPOLink = rph.RollPOLink WHERE rrh.RcptStatus = 1 AND rrh.RemoteShipFlag = 0 AND (rrh.Uploaded IS NULL OR rrh.Uploaded = 0) AND (s.DeletedFlag IS NULL OR s.DeletedFlag = 0) ORDER BY rrh.RcvdDate', 
 NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

-- Payable Receipt Bulk Sync Configuration
((SELECT id FROM event_listener WHERE entity_name = 'PayableReceipt' AND bulksync = 1 AND tag = 'PayableInvoiceExport'),
 'query', 
 'SELECT mil.MaterialInvoiceLineLink, mil.MaterialInvoiceHeadLink, mil.MaterialLink, mil.QtyInCostUOM, mil.UnitCost, mil.Description_Temp, mil.GLCode_Temp, mil.OrderID_Temp, mil.PONumber_Temp, mil.UOM,  mil.MaterialRcptLineLink, mih.MaterialInvoiceHeadLink as InvoiceHeadLink, mih.SupplierInvoiceID, mih.BatchId, mih.InvoiceID, mih.InvoiceDate, mih.DueDate, mih.ShipDate, mih.RcvdDate, mih.SupplierLink, mih.PlantLink, mih.Uploaded, mih.InvoiceStatus, s.SupplierID, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact, p.PlantID,  d.DiscountID FROM MaterialInvoiceLine mil INNER JOIN MaterialInvoiceHead mih ON mil.MaterialInvoiceHeadLink = mih.MaterialInvoiceHeadLink LEFT JOIN Supplier s ON mih.SupplierLink = s.SupplierLink LEFT JOIN Plant p ON mih.PlantLink = p.PlantLink LEFT JOIN Discount d ON mih.DiscountLink = d.DiscountLink WHERE (mih.SupplierInvoiceID IS NOT NULL) AND (mih.SupplierInvoiceID != '''' AND mih.BatchId IS NOT NULL) AND (mih.Uploaded IS NULL OR mih.Uploaded = 0) ORDER BY mih.SupplierInvoiceID, mil.MaterialInvoiceLineLink', 
 NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME()),

-- Payable Receipt Real-time Configuration
((SELECT id FROM event_listener WHERE entity_name = 'PayableReceipt' AND bulksync = 0 AND tag = 'PayableInvoiceExport'),
 'query', 
 'SELECT mil.MaterialInvoiceLineLink, mil.MaterialInvoiceHeadLink, mil.MaterialLink, mil.QtyInCostUOM, mil.UnitCost, mil.Description_Temp, mil.GLCode_Temp, mil.OrderID_Temp, mil.PONumber_Temp, mil.UOM, mil.MaterialRcptLineLink, mih.MaterialInvoiceHeadLink as InvoiceHeadLink, mih.SupplierInvoiceID, mih.BatchId, mih.InvoiceID, mih.InvoiceDate, mih.DueDate, mih.ShipDate, mih.RcvdDate, mih.SupplierLink, mih.PlantLink, mih.Uploaded, mih.InvoiceStatus, s.SupplierID, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact, p.PlantID,  d.DiscountID FROM MaterialInvoiceLine mil INNER JOIN MaterialInvoiceHead mih ON mil.MaterialInvoiceHeadLink = mih.MaterialInvoiceHeadLink LEFT JOIN Supplier s ON mih.SupplierLink = s.SupplierLink LEFT JOIN Plant p ON mih.PlantLink = p.PlantLink LEFT JOIN Discount d ON mih.DiscountLink = d.DiscountLink WHERE (mih.SupplierInvoiceID IS NOT NULL) AND (mih.SupplierInvoiceID != '''' AND mih.BatchId IS NOT NULL) AND (mih.Uploaded IS NULL OR mih.Uploaded = 0) ORDER BY mih.SupplierInvoiceID, mil.MaterialInvoiceLineLink', 
 NULL, NULL, NULL, NULL, SYSDATETIME(), SYSDATETIME());

 
-- Insert into event_targets using the captured IDs
INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.receipt'
FROM event_listener el
WHERE el.entity_name = 'Receipt' AND el.bulksync = 1 AND el.tag = 'ReceiptExport'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.receipt'
FROM event_listener el
WHERE el.entity_name = 'Receipt' AND el.bulksync = 0 AND el.tag = 'ReceiptExport'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.rollstockreceipt'
FROM event_listener el
WHERE el.entity_name = 'RollstockReceipt' AND el.bulksync = 1 AND el.tag = 'ReceiptExport'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.rollstockreceipt'
FROM event_listener el
WHERE el.entity_name = 'RollstockReceipt' AND el.bulksync = 0 AND el.tag = 'ReceiptExport'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.payableinvoice'
FROM event_listener el
WHERE el.entity_name = 'PayableReceipt' AND el.bulksync = 1 AND el.tag = 'PayableInvoiceExport'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.update.payableinvoice'
FROM event_listener el
WHERE el.entity_name = 'PayableReceipt' AND el.bulksync = 0 AND el.tag = 'PayableInvoiceExport'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.createupdate.bcditemspec'
FROM event_listener el
WHERE el.entity_name = 'ItemSpec' AND el.bulksync = 0 AND el.destination = 'Realtime Export'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.createupdate.bcditemspec'
FROM event_listener el
WHERE el.entity_name = 'ItemSpec' AND el.bulksync = 1 AND el.destination = 'Bulksync Export'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.createupdate.bcdvendor'
FROM event_listener el
WHERE el.entity_name = 'Supplier' AND el.bulksync = 0 AND el.destination = 'Realtime Export'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
SELECT el.id, 'INTEG', 'BCD', '{}', SYSDATETIME(), SYSDATETIME(), 'JSON', 'corr.createupdate.bcdvendor'
FROM event_listener el
WHERE el.entity_name = 'Supplier' AND el.bulksync = 1 AND el.destination = 'Bulksync Export'
  AND NOT EXISTS (SELECT 1 FROM event_targets et WHERE et.event_listener_id = el.id AND et.destination = 'INTEG' AND et.type = 'BCD');

    -- -------------------------------------------------------------
-- Import Seeder for BCD Acknowledgement Handlers (MSSQL)
-- -------------------------------------------------------------

-- Insert import_event_listener entries
INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
SELECT 'AcknowledgePayableReceipt', 'Acknowledgement of PayableReceipt export', 'corr.integration.bcd.payablereceipt.acknowledge', 1, 1, 'BCDIntegration', '#00DD88', GETDATE(), GETDATE()
WHERE NOT EXISTS (SELECT 1 FROM import_event_listener WHERE name = 'AcknowledgePayableReceipt');

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
SELECT 'AcknowledgeReceipt', 'Acknowledgement of Receipt export', 'corr.integration.bcd.receipt.acknowledge', 1, 1, 'BCDIntegration', '#0088DD', GETDATE(), GETDATE()
WHERE NOT EXISTS (SELECT 1 FROM import_event_listener WHERE name = 'AcknowledgeReceipt');

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
SELECT 'AcknowledgeRollStockReceipt', 'Acknowledgement of RollStockReceipt export', 'corr.integration.bcd.rollstockreceipt.acknowledge', 1, 1, 'BCDIntegration', '#0088DD', GETDATE(), GETDATE()
WHERE NOT EXISTS (SELECT 1 FROM import_event_listener WHERE name = 'AcknowledgeRollStockReceipt');

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
SELECT 'AcknowledgeItem', 'Acknowledgement of Item export', 'corr.integration.bcd.item.acknowledge', 1, 1, 'BCDIntegration', '#FF8800', GETDATE(), GETDATE()
WHERE NOT EXISTS (SELECT 1 FROM import_event_listener WHERE name = 'AcknowledgeItem');

INSERT INTO import_event_listener
    (name, description, topic_name, is_acknowledgement, is_active, tag, color, cdate, mdate)
SELECT 'AcknowledgeSupplier', 'Acknowledgement of Supplier export', 'corr.integration.bcd.supplier.acknowledge', 1, 1, 'BCDIntegration', '#88FF00', GETDATE(), GETDATE()
WHERE NOT EXISTS (SELECT 1 FROM import_event_listener WHERE name = 'AcknowledgeSupplier');

-- Insert import_event_handler entries for each acknowledgement
INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT id, 'Acknowledge', 'PayableReceipt', 'eflow', 'Acknowledgement of PayableReceipt export', 'corr.integration.bcd.payablereceipt.acknowledge', GETDATE(), GETDATE()
FROM import_event_listener 
WHERE name = 'AcknowledgePayableReceipt'
  AND NOT EXISTS (SELECT 1 FROM import_event_handler ieh 
                  WHERE ieh.import_event_listener_id = import_event_listener.id 
                    AND ieh.event_name = 'Acknowledge' 
                    AND ieh.entity_name = 'PayableReceipt');

INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT id, 'Acknowledge', 'Receipt', 'eflow', 'Acknowledgement of Receipt export', 'corr.integration.bcd.receipt.acknowledge', GETDATE(), GETDATE()
FROM import_event_listener 
WHERE name = 'AcknowledgeReceipt'
  AND NOT EXISTS (SELECT 1 FROM import_event_handler ieh 
                  WHERE ieh.import_event_listener_id = import_event_listener.id 
                    AND ieh.event_name = 'Acknowledge' 
                    AND ieh.entity_name = 'Receipt');

INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT id, 'Acknowledge', 'RollStockReceipt', 'eflow', 'Acknowledgement of RollStockReceipt export', 'corr.integration.bcd.rollstockreceipt.acknowledge', GETDATE(), GETDATE()
FROM import_event_listener 
WHERE name = 'AcknowledgeRollStockReceipt'
  AND NOT EXISTS (SELECT 1 FROM import_event_handler ieh 
                  WHERE ieh.import_event_listener_id = import_event_listener.id 
                    AND ieh.event_name = 'Acknowledge' 
                    AND ieh.entity_name = 'RollStockReceipt');

INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT id, 'Acknowledge', 'Item', 'eflow', 'Acknowledgement of Item export', 'corr.integration.bcd.item.acknowledge', GETDATE(), GETDATE()
FROM import_event_listener 
WHERE name = 'AcknowledgeItem'
  AND NOT EXISTS (SELECT 1 FROM import_event_handler ieh 
                  WHERE ieh.import_event_listener_id = import_event_listener.id 
                    AND ieh.event_name = 'Acknowledge' 
                    AND ieh.entity_name = 'Item');

INSERT INTO import_event_handler
    (import_event_listener_id, event_name, entity_name, source, description, topic_name, cdate, mdate)
SELECT id, 'Acknowledge', 'Supplier', 'eflow', 'Acknowledgement of Supplier export', 'corr.integration.bcd.supplier.acknowledge', GETDATE(), GETDATE()
FROM import_event_listener 
WHERE name = 'AcknowledgeSupplier'
  AND NOT EXISTS (SELECT 1 FROM import_event_handler ieh 
                  WHERE ieh.import_event_listener_id = import_event_listener.id 
                    AND ieh.event_name = 'Acknowledge' 
                    AND ieh.entity_name = 'Supplier');

-- -------------------------------------------------------------
-- End Import Seeder for BCD Acknowledgement Handlers (MSSQL)
-- -------------------------------------------------------------

-- -------------------------------------------------------------
-- start https://epssw.atlassian.net/browse/CTI-24724
-- -------------------------------------------------------------
 UPDATE event_listener_config SET data='select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0)  and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink' WHERE id=( SELECT TOP 1 id FROM event_listener WHERE entity_name='customer' AND destination='Bulksync Export');
UPDATE event_listener_config SET data='select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0)  and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink' where id=( SELECT TOP 1 id FROM event_listener WHERE entity_name='customer' AND destination='Realtime Export');
-----------------------------------------------------------
-- end https://epssw.atlassian.net/browse/CTI-24724
-- -------------------------------------------------------------