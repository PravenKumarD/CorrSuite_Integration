IF NOT EXISTS (
    SELECT * FROM sysobjects 
    WHERE name = 'schema_change_log' AND xtype = 'U'
)
BEGIN
    CREATE TABLE schema_change_log (
        id INT IDENTITY(1,1) PRIMARY KEY,
        tag NVARCHAR(40) NOT NULL,
        author NVARCHAR(100) NOT NULL,
        sqlfile NVARCHAR(255) NOT NULL,
        version NVARCHAR(10) NOT NULL,
        status NVARCHAR(20) NOT NULL,
        error NVARCHAR(MAX),
        cdate DATETIME NOT NULL DEFAULT SYSDATETIME()
    );
END
