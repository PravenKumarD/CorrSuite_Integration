ALTER TABLE import_event_listener
  ADD COLUMN IF NOT EXISTS lastscantime bigint NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS lastscanstatus integer NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS errorMsg text;