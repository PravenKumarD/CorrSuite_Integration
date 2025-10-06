namespace corr.integration.common;

public class Constants
{
    public const string DB_CONNECTION_STRING_NAME = "CorrDBConnectionString";
    //public const string DB_CONNECTION_INTG_DB = "CorrIntegrationDbConnectionString";
    public const string DB_CONNECTION_INTG_DB_PG = "CorrIntegrationDbConnectionStringPg";
    public const string DB_CONNECTION_INTG_DB_SQL = "CorrIntegrationDbConnectionStringSQL";
    public const string DB_CONNECTION_BIZ_DB = "CorrBizDBConnectionString";

    public const string CTI_CONFIG_SETTING_ITEM_NAME = "Enhanced Score Gaps Flute List";

    public static int ENTITY_EXPORT_MAX_RETRY = 3;
    public static string APP_VERSION_ENV_VARIABLE = "CORR_APP_VERSION";
}

public class ModuleNames
{
    public static string MODULE_API = "API";
    public static string MODULE_DATA_SCANNER = "DataScanner";
    public static string MODULE_CONFIG_APP = "ConfigApp";
}