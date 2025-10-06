using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.ObjectPool;
using Newtonsoft.Json;

namespace domain.DomainObjects.IntgEntity;

public class DbConnectionConfigDto
{
    public string? ConnectionString { get; set; }
    public string? eFlowUrl { get; set; }
}

public class AppConfigDto
{
    [JsonProperty("Id")]
    public long Id { get; set; }

    [JsonProperty("Order")]
    public long Order { get; set; }

    [JsonProperty("Key")]
    public string Key { get; set; }

    [JsonProperty("Value")]
    public string Value { get; set; }

    [JsonProperty("Secret")]
    public Boolean Secret { get; set; }

    [JsonProperty("CDate")]
    public DateTime? CDate { get; set; }

    [JsonProperty("MDate")]
    public DateTime? MDate { get; set; }

    [JsonProperty("CreatedBy")]
    public string? CreatedBy { get; set; }

    [JsonProperty("ModifiedBy")]
    public string? ModifiedBy { get; set; }
}

public class SetupConstants {
    public static string AUTOMATOR_URL = "Automator:Server";
    public static string AUTOMATOR_PORT = "Automator:Port";
    public static string AUTOMATOR_TIMEOUT = "Automator:DefaultTimeout";
    public static string EFLOW_URL = "eFlow:Server";
    public static string EFLOW_PORT = "eFlow:Port";
    public static string CLIENT_NAME = "eFlow:ClientName";
    public static string CLIENT_ID = "eFlow:ClientID";
    public static string CORR_DB_CONN_STR = "ConnectionStrings:CorrDBConnectionString";
    public static string CORR_BIZ_DB_CONN_STR = "ConnectionStrings:CorrBizDBConnectionString";
    public static string CONFIG_DONE = "ConfigDone";
    public static string MULTI_PLANT_ENABLED = "MultiPlantEnabled";
    public static string CBS_API_URL = "CBSAPIURL";
    public static string AUTOMATOR_API_KEY = "Automator:ApiKey";
    public static string PRINTQUEUE_API_URL = "PrintQueueAPIURL";

    public static string[] AllConfigs = [
        AUTOMATOR_URL,
        AUTOMATOR_TIMEOUT,
        AUTOMATOR_API_KEY,
        EFLOW_URL,
        CLIENT_NAME,
        CLIENT_ID,
        CORR_DB_CONN_STR,
        CORR_BIZ_DB_CONN_STR,
        CONFIG_DONE,
        MULTI_PLANT_ENABLED,
        CBS_API_URL,
        PRINTQUEUE_API_URL
    ];
}
