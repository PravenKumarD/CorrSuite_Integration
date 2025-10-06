using Grpc.Core;

namespace corr.integration.domain;

public class AllConstants {
    public static readonly string DESTINATION_TYPE_EFLOW = "eflow";

    public static readonly string DEFAULT_TOPIC = "corr.integration.default.1";

    public static readonly string DEFAULT_schemeAgencyID = "DMI";

    public static readonly string LISTENER_GROUP_NONE = "none";
    public static int LISTENER_MAX_RETRY_COUNT = 3;
    public static bool BULK_SYNC = true;
}

public class ListenerRunStatus {
    public static readonly int NOT_RUNNING = 0;
    public static readonly int CAN_RUN = 3;
    public static readonly int CURRENTLY_RUNNING = 5;
    public static readonly int BULK_RUNNING = 6;
    public static readonly int WAIT_FOR_DEPENDENCY = 7;
    public static readonly int BULK_COMPLETED = 10;
    public static readonly int BULK_ARCHIEVED_AFTER_SUCCESS = 20;
}

public class ListenerStatus {
    public static readonly short NOT_RUNNING = 0;
    public static readonly short CURRENTLY_RUNNING = 5;
}

public class ExportStatusCodes
{
    public static readonly int UNKNOWN = -1;
    public static readonly int ALREADY_RUNNING = 1;
    public static readonly int SUCCESS = 2;
    public static readonly int BULK_COMPLETED = 4;
    public static readonly int ERROR = 9;
    public static readonly int CRITICAL_ERROR = 11;
    public static readonly int STOPPED = -10;    
}

public class ExportListenerTag
{
    public static readonly string EXPORT_TAG_INITIAL_SEED = "InitialSeed";
}

public class ChangedEntityName
{
    public static readonly string ENT_NAME_LISTENER = "EventListener";
    public static readonly string ENT_NAME_LISTENER_CONFIG = "ListenerConfig";
    public static readonly string ENT_NAME_EVENT_ADDNL_QUERY = "AdditionalQuery";
    public static readonly string ENT_NAME_EVENT_TARGET = "EventTarget";
    public static readonly string ENT_NAME_IMPORT_LISTENER = "ImportEventListener";
}

public class SupportedDbTypes
{
    public static string DB_TYPE_SQL = "sql";
    public static string DB_TYPE_PG = "pg";
}