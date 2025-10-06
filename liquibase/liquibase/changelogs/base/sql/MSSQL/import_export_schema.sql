-- TABLE: event_listener
CREATE TABLE event_listener (
    id INT IDENTITY(1,1) PRIMARY KEY,
    event_name NVARCHAR(50) NOT NULL DEFAULT 'none',
    entity_name NVARCHAR(50) NOT NULL,
    destination NVARCHAR(20) NOT NULL,
    description NVARCHAR(100),
    frequency NVARCHAR(100) NOT NULL,
    batch_size INT NOT NULL DEFAULT 10,
    lastscantime BIGINT NOT NULL DEFAULT 0,
    status SMALLINT NOT NULL DEFAULT 0,
    is_active BIT NOT NULL DEFAULT 1,
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    groupname NVARCHAR(20) NOT NULL DEFAULT 'none',
    sequence INT NOT NULL DEFAULT 1,
    run_status INT NOT NULL DEFAULT 0,
    nap_time INT NOT NULL DEFAULT 0,
    bulksync BIT NOT NULL DEFAULT 0,
    tag NVARCHAR(20) DEFAULT 'InitialSeed',
    color NVARCHAR(20) DEFAULT '#00DD00',
    CONSTRAINT unique_event_entity_destination_1 UNIQUE (event_name, entity_name, destination, tag)
);

-- TABLE: event_listener_config
CREATE TABLE event_listener_config (
    id INT IDENTITY(1,1) PRIMARY KEY,
    event_listener_id INT NOT NULL,
    event_type NVARCHAR(50) NOT NULL,
    data NVARCHAR(MAX) NOT NULL,
    api_url NVARCHAR(200),
    api_key NVARCHAR(200),
    api_secret NVARCHAR(200),
    other_attributes NVARCHAR(MAX),
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT fk_event_listener_config_event_listener FOREIGN KEY (event_listener_id)
        REFERENCES event_listener(id)
);

-- TABLE: event_listener_query
CREATE TABLE event_listener_query (
    id INT IDENTITY(1,1) PRIMARY KEY,
    event_listener_id INT NOT NULL,
    name NVARCHAR(50) NOT NULL,
    query NVARCHAR(MAX),
    description NVARCHAR(50),
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT fk_event_listener_query_event_listener FOREIGN KEY (event_listener_id)
        REFERENCES event_listener(id)
);

-- TABLE: event_targets
CREATE TABLE event_targets (
    id INT IDENTITY(1,1) PRIMARY KEY,
    event_listener_id INT NOT NULL,
    destination NVARCHAR(50) NOT NULL,
    type NVARCHAR(50) NOT NULL,
    format NVARCHAR(50) NOT NULL,
    eventclass NVARCHAR(50),
    is_active BIT NOT NULL DEFAULT 1,
    attributes NVARCHAR(MAX),
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT fk_event_targets_event_listener FOREIGN KEY (event_listener_id)
        REFERENCES event_listener(id)
);

-- TABLE: import_event_listener
CREATE TABLE import_event_listener (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(50) NOT NULL,
    description NVARCHAR(100),
    topic_name NVARCHAR(50) NOT NULL,
    is_acknowledgement BIT NOT NULL DEFAULT 0,
    is_active BIT NOT NULL DEFAULT 1,
    tag NVARCHAR(20) DEFAULT 'InitialSeed',
    color NVARCHAR(20) DEFAULT '#00DD00',
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

-- TABLE: import_event_handler
CREATE TABLE import_event_handler (
    id INT IDENTITY(1,1) PRIMARY KEY,
    event_name NVARCHAR(50) NOT NULL DEFAULT 'none',
    entity_name NVARCHAR(50) NOT NULL,
    source NVARCHAR(40) NOT NULL,
    description NVARCHAR(100),
    topic_name NVARCHAR(50) NOT NULL,
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    import_event_listener_id INT NOT NULL,
    CONSTRAINT fk_import_event_handler_import_event_listener FOREIGN KEY (import_event_listener_id)
        REFERENCES import_event_listener(id) ON DELETE CASCADE
);

-- TABLE: import_event_handler_status
CREATE TABLE import_event_handler_status (
    id INT IDENTITY(1,1) PRIMARY KEY,
    import_event_handler_id INT NOT NULL,
    status SMALLINT NOT NULL DEFAULT 0,
    records_processed BIGINT NOT NULL DEFAULT 0,
    last_msg_received BIGINT NOT NULL DEFAULT 0,
    error NVARCHAR(500),
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT fk_import_event_handler_status_import_event_handler FOREIGN KEY (import_event_handler_id)
        REFERENCES import_event_handler(id) ON DELETE CASCADE
);

-- TABLE: acknoledgement_message
CREATE TABLE acknoledgement_message (
    id INT IDENTITY(1,1) PRIMARY KEY,
    payload NVARCHAR(MAX),
    source NVARCHAR(255),
    attributes NVARCHAR(MAX),
    destination NVARCHAR(100),
    status INT NOT NULL DEFAULT 0,
    msg_type INT NOT NULL DEFAULT 0,
    retry_count INT NOT NULL DEFAULT 0,
    error NVARCHAR(MAX),
    correlationid NVARCHAR(60),
    bodid NVARCHAR(60),
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    import_event_handler_id INT NOT NULL,
    acknowledgestatus INT NOT NULL DEFAULT 0,
    acknowledgeerrormsg NVARCHAR(MAX),
    CONSTRAINT fk_acknoledgement_message_import_event_handler FOREIGN KEY (import_event_handler_id)
        REFERENCES import_event_handler(id)
);

-- TABLE: app_config
CREATE TABLE app_config (
    id INT IDENTITY(1,1) PRIMARY KEY,
    [key] NVARCHAR(100) NOT NULL,
    [value] NVARCHAR(MAX) NOT NULL,
    secret BIT DEFAULT 0,
    [order] INT NOT NULL DEFAULT 1,
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2,
    created_by NVARCHAR(50),
    modified_by NVARCHAR(50)
);
CREATE UNIQUE INDEX idx_key ON app_config([key]);

-- TABLE: event_listener_status
CREATE TABLE event_listener_status (
    id INT IDENTITY(1,1) PRIMARY KEY,
    event_listener_id INT NOT NULL,
    lastscantime BIGINT NOT NULL DEFAULT 0,
    count INT NOT NULL DEFAULT 0,
    pointer INT NOT NULL DEFAULT 0,
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    status INT NOT NULL DEFAULT 0,
    retry INT NOT NULL DEFAULT 0,
    error NVARCHAR(MAX),
    lastreadindex INT NOT NULL DEFAULT 0,
    CONSTRAINT fk_event_listener_status_event_listener FOREIGN KEY (event_listener_id)
        REFERENCES event_listener(id)
);

-- TABLE: import_integration_message
CREATE TABLE import_integration_message (
    id INT IDENTITY(1,1) PRIMARY KEY,
    import_event_handler_id INT NOT NULL,
    payload NVARCHAR(MAX),
    source_attributes NVARCHAR(MAX),
    source NVARCHAR(255),
    status INT NOT NULL DEFAULT 0,
    msg_type INT NOT NULL DEFAULT 0,
    retry_count INT NOT NULL DEFAULT 0,
    error NVARCHAR(MAX),
    correlationid NVARCHAR(60),
    bodid NVARCHAR(60),
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ack_data NVARCHAR(MAX),
    CONSTRAINT fk_import_integration_message_import_event_handler FOREIGN KEY (import_event_handler_id)
        REFERENCES import_event_handler(id)
);

-- TABLE: integration_message
CREATE TABLE integration_message (
    id INT IDENTITY(1,1) PRIMARY KEY,
    event_listener_id INT NOT NULL,
    payload NVARCHAR(MAX),
    destination NVARCHAR(100),
    destination_attributes NVARCHAR(MAX),
    source NVARCHAR(255),
    status INT NOT NULL DEFAULT 0,
    msg_type INT NOT NULL DEFAULT 0,
    retry_count INT NOT NULL DEFAULT 0,
    error NVARCHAR(MAX),
    correlationid NVARCHAR(60),
    bodid NVARCHAR(60),
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT fk_integration_message_event_listener FOREIGN KEY (event_listener_id)
        REFERENCES event_listener(id)
);

-- TABLE: topic_map
CREATE TABLE topic_map (
    id INT IDENTITY(1,1) PRIMARY KEY,
    plant_id NVARCHAR(50) NOT NULL,
    topic_name NVARCHAR(100) NOT NULL,
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    mdate DATETIME2,
    created_by NVARCHAR(50),
    modified_by NVARCHAR(50),
    CONSTRAINT unique_topi_plant_map UNIQUE (plant_id, topic_name)
);

CREATE TABLE reload_listener_event (
    id INT IDENTITY(1,1) PRIMARY KEY,
    event_name NVARCHAR(50) NOT NULL,
    entity_name NVARCHAR(50) NOT NULL,
    changed_entity NVARCHAR(50) NOT NULL, 
    prevvalues NVARCHAR(MAX),
    created_by NVARCHAR(50),
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = N'lastreadindex'
      AND Object_ID = Object_ID(N'event_listener_status')
)
BEGIN
    ALTER TABLE event_listener_status
    ADD lastreadindex INT NOT NULL DEFAULT 0;
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[reload_listener_event]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[reload_listener_event] (
        id INT IDENTITY(1,1) PRIMARY KEY,
        event_name VARCHAR(50) NOT NULL,
        entity_name VARCHAR(50) NOT NULL,
        changed_entity VARCHAR(50) NOT NULL,
        prevvalues TEXT,
        created_by VARCHAR(50),
        cdate DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[app_version]') AND type in (N'U'))
BEGIN
CREATE TABLE app_version (
    id INT IDENTITY(1,1) PRIMARY KEY,
    module NVARCHAR(255) NOT NULL,
    version NVARCHAR(255) NOT NULL,
    major INT NOT NULL,
    minor INT NOT NULL,
    patch INT NOT NULL,
    active BIT NOT NULL DEFAULT 1,
    cdate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    CONSTRAINT unique_module_version UNIQUE (module, version)
);
END

