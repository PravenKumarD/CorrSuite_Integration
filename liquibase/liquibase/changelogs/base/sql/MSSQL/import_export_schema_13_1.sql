-- Add lastscantime if missing
IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = N'lastscantime'
      AND Object_ID = Object_ID(N'dbo.import_event_listener')
)
BEGIN
    ALTER TABLE dbo.import_event_listener
    ADD lastscantime BIGINT NOT NULL DEFAULT (0);
END;

-- Add lastscanstatus if missing
IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = N'lastscanstatus'
      AND Object_ID = Object_ID(N'dbo.import_event_listener')
)
BEGIN
    ALTER TABLE dbo.import_event_listener
    ADD lastscanstatus INT NOT NULL DEFAULT (0);
END;

-- Add errorMsg if missing
IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = N'errorMsg'
      AND Object_ID = Object_ID(N'dbo.import_event_listener')
)
BEGIN
    ALTER TABLE dbo.import_event_listener
    ADD errorMsg TEXT;
END;
