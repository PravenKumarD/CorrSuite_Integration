INSERT INTO event_listener
    (event_name, entity_name, destination, description, frequency, batch_size, lastscantime, status, is_active, cdate, mdate, groupname, sequence, run_status, nap_time, bulksync, tag, color)
VALUES
    ('CreateOrUpdate', 'Receipt', 'Bulksync Export', 'Bulk Sync Export for Receipt data', '0/20 * * * * ?', 100, 0, 0, TRUE, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 16, 0, 10, TRUE, 'ReceiptExport', '#0088DD'),
    ('CreateOrUpdate', 'Receipt', 'Realtime Export', 'Realtime Export for Receipt data', '0/20 * * * * ?', 20, 0, 0, TRUE, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0, FALSE, 'ReceiptExport', '#0088DD'),
    ('CreateOrUpdate', 'RollstockReceipt', 'Bulksync Export', 'Bulk Sync Export for Rollstock Receipt data', '0/20 * * * * ?', 50, 0, 0, TRUE, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 17, 0, 10, TRUE, 'ReceiptExport', '#0088DD'),
    ('CreateOrUpdate', 'RollstockReceipt', 'Realtime Export', 'Realtime Export for Rollstock Receipt data', '0/20 * * * * ?', 10, 0, 0, TRUE, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0, FALSE, 'ReceiptExport', '#0088DD'),
    ('CreateOrUpdate', 'PayableReceipt', 'Bulksync Export', 'Bulk Sync Export for Payable Receipt data', '0/20 * * * * ?', 100, 0, 0, TRUE, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'Group1', 18, 0, 10, TRUE, 'PayableInvoiceExport', '#00DD88'),
    ('CreateOrUpdate', 'PayableReceipt', 'Realtime Export', 'Realtime Export for Payable Receipt data', '0/20 * * * * ?', 20, 0, 0, TRUE, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'none', 0, 0, 0, FALSE, 'PayableInvoiceExport', '#00DD88');
    
-- Insert event_listener_config
INSERT INTO event_listener_config 
(event_listener_id, event_type, data, api_url, api_key, api_secret, other_attributes, cdate, mdate)
VALUES
    ((SELECT id FROM event_listener WHERE entity_name = 'Receipt' AND bulksync = TRUE AND tag = 'ReceiptExport' LIMIT 1),
     'query',
     'SELECT o.OrderLink, o.OrderID, o.PartID, o.SpecID, o.CustPO, o.CustItemID, o.DateTimeEntered, s.SupplierLink, s.SupplierID as SupplierCode, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact,c.CurrType, o.PricePerArea, o.BlanksRequired, o.BlankLength, o.BlankWidth, op.OperationLink, op.ReceiptID, op.ReceiptUOM, op.ReceiptInvoiceDate, op.ReceiptDueDate, op.UnitCost, op.PartialReceipt, op.SupplierPODate, op.OPRunStartDateTime as ReceiptRunStartDate, op.OPRunStopDateTime as ReceiptRunStopDate, op.FPiecesGoodout as ReceiptQuantity, op.HostOperationID as OperationHostID, op.OPLineupItemID as OperationLineupItemID, o.ProductDescription, o.HostProductID, o.SheetBoardSupplierOrderID, ii.UnitCount as InvoiceUnitCount, ii.PricePerUnit as InvoicePricePerUnit, ii.CostPerUnit as InvoiceCostPerUnit, ii.UnitName as InvoiceUnitName, ii.Description as InvoiceDescription, ii.HostCode as InvoiceHostCode, o.PlantLink, ii.PCFlag, o.TrackingStatus, m.ReceivingMachineFlag, m.OutsideProcessingFlag, op.OPUploaded FROM Orders o LEFT JOIN Supplier s ON o.SheetSupplierLink = s.SupplierLink LEFT JOIN Operation op ON o.OrderLink = op.OrderLink LEFT JOIN Machine m ON op.OPMachineLink = m.AreaLink LEFT JOIN Currency c ON o.CurrencyLink=c.CurrencyLink LEFT JOIN InvoiceItem ii ON o.OrderLink = ii.OrderLink WHERE m.ReceivingMachineFlag = 1 AND op.OPState >= 60 AND o.SheetSupplierLink IS NOT NULL AND (o.DeletedFlag IS NULL OR o.DeletedFlag = 0) AND (s.DeletedFlag IS NULL OR s.DeletedFlag = 0) AND (op.OPUploaded IS NULL OR (op.OPUploaded & 1) = 0) ORDER BY op.OrderLink, op.SplitNumber', 
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    ((SELECT id FROM event_listener WHERE entity_name = 'Receipt' AND bulksync = FALSE AND tag = 'ReceiptExport' LIMIT 1),
     'query',
     'SELECT o.OrderLink, o.OrderID, o.PartID, o.SpecID, o.CustPO, o.CustItemID, o.DateTimeEntered, s.SupplierLink, s.SupplierID as SupplierCode, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact,c.CurrType, o.PricePerArea, o.BlanksRequired, o.BlankLength, o.BlankWidth, op.OperationLink, op.ReceiptID, op.ReceiptUOM, op.ReceiptInvoiceDate, op.ReceiptDueDate, op.UnitCost, op.PartialReceipt, op.SupplierPODate, op.OPRunStartDateTime as ReceiptRunStartDate, op.OPRunStopDateTime as ReceiptRunStopDate, op.FPiecesGoodout as ReceiptQuantity, op.HostOperationID as OperationHostID, op.OPLineupItemID as OperationLineupItemID, o.ProductDescription, o.HostProductID, o.SheetBoardSupplierOrderID, ii.UnitCount as InvoiceUnitCount, ii.PricePerUnit as InvoicePricePerUnit, ii.CostPerUnit as InvoiceCostPerUnit, ii.UnitName as InvoiceUnitName, ii.Description as InvoiceDescription, ii.HostCode as InvoiceHostCode, o.PlantLink, ii.PCFlag, o.TrackingStatus, m.ReceivingMachineFlag, m.OutsideProcessingFlag, op.OPUploaded FROM Orders o LEFT JOIN Supplier s ON o.SheetSupplierLink = s.SupplierLink LEFT JOIN Operation op ON o.OrderLink = op.OrderLink LEFT JOIN Machine m ON op.OPMachineLink = m.AreaLink LEFT JOIN Currency c ON o.CurrencyLink=c.CurrencyLink LEFT JOIN InvoiceItem ii ON o.OrderLink = ii.OrderLink WHERE m.ReceivingMachineFlag = 1 AND op.OPState >= 60 AND o.SheetSupplierLink IS NOT NULL AND (o.DeletedFlag IS NULL OR o.DeletedFlag = 0) AND (s.DeletedFlag IS NULL OR s.DeletedFlag = 0) AND (op.OPUploaded IS NULL OR (op.OPUploaded & 1) = 0) ORDER BY op.OrderLink, op.SplitNumber',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    ((SELECT id FROM event_listener WHERE entity_name = 'RollstockReceipt' AND bulksync = TRUE AND tag = 'ReceiptExport' LIMIT 1),
     'query',
     'SELECT rrh.RollRcptLink, rrh.ShipmentID, s.SupplierLink, s.SupplierID as SupplierCode, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact, rrh.ShipDate, rrh.RcvdDate, rrh.PlantLink, ri.SuppIdent, ri.LinealInit, ri.MillWidth, ri.Width, ri.CostOfRoll1, pg.PaperGradeID, rph.PoIdent FROM RollRcptHead rrh LEFT JOIN Supplier s ON rrh.SupplierLink = s.SupplierLink LEFT JOIN RollInventory ri ON rrh.ShipmentID = ri.ShipmentID LEFT JOIN PaperGrade pg ON ri.PaperGradeLink = pg.PaperGradeLink LEFT JOIN RollPOHead rph ON ri.RollPOLink = rph.RollPOLink WHERE rrh.RcptStatus = 1 AND rrh.RemoteShipFlag = 0 AND (rrh.Uploaded IS NULL OR rrh.Uploaded = 0) AND (s.DeletedFlag IS NULL OR s.DeletedFlag = 0) ORDER BY rrh.RcvdDate',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    ((SELECT id FROM event_listener WHERE entity_name = 'RollstockReceipt' AND bulksync = FALSE AND tag = 'ReceiptExport' LIMIT 1),
     'query',
     'SELECT rrh.RollRcptLink, rrh.ShipmentID, s.SupplierLink, s.SupplierID as SupplierCode, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact, rrh.ShipDate, rrh.RcvdDate, rrh.PlantLink, ri.SuppIdent, ri.LinealInit, ri.MillWidth, ri.Width, ri.CostOfRoll1, pg.PaperGradeID, rph.PoIdent FROM RollRcptHead rrh LEFT JOIN Supplier s ON rrh.SupplierLink = s.SupplierLink LEFT JOIN RollInventory ri ON rrh.ShipmentID = ri.ShipmentID LEFT JOIN PaperGrade pg ON ri.PaperGradeLink = pg.PaperGradeLink LEFT JOIN RollPOHead rph ON ri.RollPOLink = rph.RollPOLink WHERE rrh.RcptStatus = 1 AND rrh.RemoteShipFlag = 0 AND (rrh.Uploaded IS NULL OR rrh.Uploaded = 0) AND (s.DeletedFlag IS NULL OR s.DeletedFlag = 0) ORDER BY rrh.RcvdDate',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    ((SELECT id FROM event_listener WHERE entity_name = 'PayableReceipt' AND bulksync = TRUE AND tag = 'PayableInvoiceExport' LIMIT 1),
     'query',
     'SELECT mil.MaterialInvoiceLineLink, mil.MaterialInvoiceHeadLink, mil.MaterialLink, mil.QtyInCostUOM, mil.UnitCost, mil.Description_Temp, mil.GLCode_Temp, mil.OrderID_Temp, mil.PONumber_Temp, mil.UOM, mil.MaterialRcptLineLink, mih.MaterialInvoiceHeadLink as InvoiceHeadLink, mih.SupplierInvoiceID, mih.BatchId, mih.InvoiceID, mih.InvoiceDate, mih.DueDate, mih.ShipDate, mih.RcvdDate, mih.SupplierLink, mih.PlantLink, mih.Uploaded, mih.InvoiceStatus, s.SupplierID, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact, p.PlantID,  d.DiscountID FROM MaterialInvoiceLine mil INNER JOIN MaterialInvoiceHead mih ON mil.MaterialInvoiceHeadLink = mih.MaterialInvoiceHeadLink LEFT JOIN Supplier s ON mih.SupplierLink = s.SupplierLink LEFT JOIN Plant p ON mih.PlantLink = p.PlantLink LEFT JOIN Discount d ON mih.DiscountLink = d.DiscountLink WHERE (mih.SupplierInvoiceID IS NOT NULL) AND (mih.SupplierInvoiceID != '''' AND mih.BatchId IS NOT NULL) AND (mih.Uploaded IS NULL OR mih.Uploaded = 0) ORDER BY mih.SupplierInvoiceID, mil.MaterialInvoiceLineLink',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    ((SELECT id FROM event_listener WHERE entity_name = 'PayableReceipt' AND bulksync = FALSE AND tag = 'PayableInvoiceExport' LIMIT 1),
     'query',
     'SELECT mil.MaterialInvoiceLineLink, mil.MaterialInvoiceHeadLink, mil.MaterialLink, mil.QtyInCostUOM, mil.UnitCost, mil.Description_Temp, mil.GLCode_Temp, mil.OrderID_Temp, mil.PONumber_Temp, mil.UOM, mil.MaterialRcptLineLink, mih.MaterialInvoiceHeadLink as InvoiceHeadLink, mih.SupplierInvoiceID, mih.BatchId, mih.InvoiceID, mih.InvoiceDate, mih.DueDate, mih.ShipDate, mih.RcvdDate, mih.SupplierLink, mih.PlantLink, mih.Uploaded, mih.InvoiceStatus, s.SupplierID, s.Name as SupplierName, s.Address1 as SupplierAddress1, s.Address2 as SupplierAddress2, s.City as SupplierCity, s.State as SupplierState, s.Zip as SupplierZip, s.Phone as SupplierPhone, s.Contact as SupplierContact, p.PlantID,  d.DiscountID FROM MaterialInvoiceLine mil INNER JOIN MaterialInvoiceHead mih ON mil.MaterialInvoiceHeadLink = mih.MaterialInvoiceHeadLink LEFT JOIN Supplier s ON mih.SupplierLink = s.SupplierLink LEFT JOIN Plant p ON mih.PlantLink = p.PlantLink LEFT JOIN Discount d ON mih.DiscountLink = d.DiscountLink WHERE (mih.SupplierInvoiceID IS NOT NULL) AND (mih.SupplierInvoiceID != '''' AND mih.BatchId IS NOT NULL) AND (mih.Uploaded IS NULL OR mih.Uploaded = 0) ORDER BY mih.SupplierInvoiceID, mil.MaterialInvoiceLineLink',
     NULL, NULL, NULL, NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

-- Insert into event_targets
INSERT INTO event_targets
    (event_listener_id, destination, type, attributes, cdate, mdate, format, eventclass)
VALUES
    ((SELECT id FROM event_listener WHERE entity_name = 'Receipt' AND bulksync = TRUE AND tag = 'ReceiptExport' LIMIT 1), 'INTEG', 'BCD', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.receipt'),
    ((SELECT id FROM event_listener WHERE entity_name = 'Receipt' AND bulksync = FALSE AND tag = 'ReceiptExport' LIMIT 1), 'INTEG', 'BCD', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.receipt'),
    ((SELECT id FROM event_listener WHERE entity_name = 'RollstockReceipt' AND bulksync = TRUE AND tag = 'ReceiptExport' LIMIT 1), 'INTEG', 'BCD', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.rollstockreceipt'),
    ((SELECT id FROM event_listener WHERE entity_name = 'RollstockReceipt' AND bulksync = FALSE AND tag = 'ReceiptExport' LIMIT 1), 'INTEG', 'BCD', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.rollstockreceipt'),
    ((SELECT id FROM event_listener WHERE entity_name = 'PayableReceipt' AND bulksync = TRUE AND tag = 'PayableInvoiceExport' LIMIT 1), 'INTEG', 'BCD', '{"topic": "corr.integration.bcd.payablereceipt.acknowledge", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.payableinvoice'),
    ((SELECT id FROM event_listener WHERE entity_name = 'PayableReceipt' AND bulksync = FALSE AND tag = 'PayableInvoiceExport' LIMIT 1), 'INTEG', 'BCD', '{"topic": "corr.integration.bcd.payablereceipt.acknowledge", "schemeAgencyID" : "DMI"}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.update.payableinvoice'),
    ((SELECT id FROM event_listener WHERE entity_name = 'Itemspec' AND bulksync = FALSE LIMIT 1), 'INTEG', 'BCD', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.createupdate.bcditemspec'),
    ((SELECT id FROM event_listener WHERE entity_name = 'Itemspec' AND bulksync = TRUE LIMIT 1), 'INTEG', 'BCD', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.createupdate.bcditemspec'),
    ((SELECT id FROM event_listener WHERE entity_name = 'Supplier' AND bulksync = FALSE LIMIT 1), 'INTEG', 'BCD', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.createupdate.bcdvendor'),
    ((SELECT id FROM event_listener WHERE entity_name = 'Supplier' AND bulksync = TRUE LIMIT 1), 'INTEG', 'BCD', '{}', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 'JSON', 'corr.createupdate.bcdvendor');

-- -------------------------------------------------------------
-- Import Seeder for BCD Acknowledgement Handlers
-- -------------------------------------------------------------

CREATE TEMP TABLE temp_new_listener_ack(id INT);

WITH new_ids AS(
INSERT INTO "import_event_listener" 
    ("id", "name", "description", "topic_name", "is_acknowledgement", "is_active", "tag", "color", "cdate", "mdate") 
    VALUES
    (nextval('import_event_listener_id_seq'), 'AcknowledgePayableReceipt', 'Acknowledgement of PayableReceipt export', 'corr.integration.bcd.payablereceipt.acknowledge', 't', 't', 'BCDIntegration', '#00DD88', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    (nextval('import_event_listener_id_seq'), 'AcknowledgeReceipt', 'Acknowledgement of Receipt export', 'corr.integration.bcd.receipt.acknowledge', 't', 't', 'BCDIntegration', '#0088DD', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    (nextval('import_event_listener_id_seq'), 'AcknowledgeRollStockReceipt', 'Acknowledgement of RollStockReceipt export', 'corr.integration.bcd.rollstockreceipt.acknowledge', 't', 't', 'BCDIntegration', '#0088DD', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    (nextval('import_event_listener_id_seq'), 'AcknowledgeItem', 'Acknowledgement of Item export', 'corr.integration.bcd.item.acknowledge', 't', 't', 'BCDIntegration', '#FF8800', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
    (nextval('import_event_listener_id_seq'), 'AcknowledgeSupplier', 'Acknowledgement of Supplier export', 'corr.integration.bcd.supplier.acknowledge', 't', 't', 'BCDIntegration', '#88FF00', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
RETURNING id
)
INSERT INTO temp_new_listener_ack(id)
SELECT id FROM new_ids;

-- Insert import_event_handler entries for each acknowledgement
INSERT INTO "import_event_handler" 
("id", "import_event_listener_id", "event_name", "entity_name", "source", "description", "topic_name", "cdate", "mdate") 
VALUES 
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener_ack LIMIT 1), 'Acknowledge', 'PayableReceipt', 'eflow', 'Acknowledgement of PayableReceipt export', 'corr.integration.bcd.payablereceipt.acknowledge', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener_ack OFFSET 1 LIMIT 1), 'Acknowledge', 'Receipt', 'eflow', 'Acknowledgement of Receipt export', 'corr.integration.bcd.receipt.acknowledge', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
(nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener_ack OFFSET 2 LIMIT 1), 'Acknowledge', 'RollStockReceipt', 'eflow', 'Acknowledgement of RollStockReceipt export', 'corr.integration.bcd.rollstockreceipt.acknowledge', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
 (nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener_ack OFFSET 3 LIMIT 1), 'Acknowledge', 'Item', 'eflow', 'Acknowledgement of Item export', 'corr.integration.bcd.item.acknowledge', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
 (nextval('import_event_handler_id_seq'), (SELECT id FROM temp_new_listener_ack OFFSET 4 LIMIT 1), 'Acknowledge', 'Supplier', 'eflow', 'Acknowledgement of Supplier export', 'corr.integration.bcd.supplier.acknowledge', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

DROP TABLE temp_new_listener_ack;
-- -------------------------------------------------------------
-- End Import Seeder for BCD Acknowledgement Handlers
-- -------------------------------------------------------------
-- -------------------------------------------------------------
-- start https://epssw.atlassian.net/browse/CTI-24724
-- -------------------------------------------------------------
UPDATE event_listener_config SET data = $$
select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0)  and (isnull(customer.deletedflag,0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink
$$
WHERE id = (
    SELECT id FROM event_listener WHERE entity_name = 'Customer' AND destination = 'Bulksync Export' LIMIT 1
);

UPDATE event_listener_config SET data = $$
select Customer.CustomerLink, Customer.CustID, Customer.Name, Customer.CustomerShortName, Customer.CreditLimit, 
     Plant.PlantId, case when ISNULL(customer.deletedflag,0) = 0 then 1 else 0 end as isActive, customer.* from customer with (nolock)  
     cross join Plant with (nolock)  
     where (customer.CustomerLink > 0)  and (isnull(customer.DataInt2305, 0) = 0) and (Plant.plantlink > 0) and (isnull(plant.deletedflag,0) = 0)
     order by customer.CustomerLink
$$
WHERE id = (
    SELECT id FROM event_listener WHERE entity_name = 'Customer' AND destination = 'Realtime Export' LIMIT 1
);

-- -------------------------------------------------------------
-- end https://epssw.atlassian.net/browse/CTI-24724
-- -------------------------------------------------------------