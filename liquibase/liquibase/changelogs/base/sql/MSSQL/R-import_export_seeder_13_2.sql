-- Rollback for Receipt Export Event Listeners (SQL Server)

-- Delete event_targets
DELETE FROM event_targets
WHERE event_listener_id IN (
    SELECT id FROM event_listener
    WHERE (entity_name IN ('Receipt', 'RollstockReceipt', 'PayableReceipt'))
      AND (tag IN ('ReceiptExport', 'PayableInvoiceExport'))
);

-- Delete event_listener_config
DELETE FROM event_listener_config
WHERE event_listener_id IN (
    SELECT id FROM event_listener
    WHERE (entity_name IN ('Receipt', 'RollstockReceipt', 'PayableReceipt'))
      AND (tag IN ('ReceiptExport', 'PayableInvoiceExport'))
);

-- Delete event_listener
DELETE FROM event_listener
WHERE (entity_name IN ('Receipt', 'RollstockReceipt', 'PayableReceipt'))
  AND (tag IN ('ReceiptExport', 'PayableInvoiceExport'));