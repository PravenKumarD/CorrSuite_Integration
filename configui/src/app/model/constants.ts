export enum CONSTANTS {
    ERR_UNAUTHORIZEZD = 210,
}

export enum ROLES {
    admin = "admin",
    pkgadmin = "pkgadmin",
    consadmin = "consadmin",
    broker = "broker",
    user = "user",
    any = "any"
}

export enum TABLE_NAMES_FOR_USER_PREFERENCES {
    ITEM = "item",
    CUSTOMER_SALES_ORDER= "customer_sales_order",
    SALES_ORDER= "sales_order"
}

export enum COMPANY_TYPE {
    TYPE_PKG = 0,
    TYPE_CONS = 1
}

export const DEBUNCING_TIME_FOR_REST_API = 500;
export const SEEDING_EL_TAG = "InitialSeed";


export const API_ENDPOINTS = {
    //global config APIs
    GET_CORR_APP_CONFIGURATIONS: () => "/api/corr/config",
    SAVE_CORR_APP_CONFIGURATIONS: () => "/api/corr/config/save",
    GET_CORR_EVENT_LISTENERS: () => "/api/corr/config/eventlistener",
    GET_CORR_EVENT_LISTENERS_WITH_TAG: (tag: string) => `/api/corr/config/eventlistener?tag=${tag}`,
    GET_CORR_EVENT_CONFIGS: (listenerid: number) => `/api/corr/config/eventlistener/${listenerid}`,
    GET_CORR_EVENT_TARGETS: (listenerid: number) => `/api/corr/config/eventlistener/${listenerid}/targets`,
    GET_CORR_EVENT_TARGETS_BY_TAG: (tag: string) => `/api/corr/config/eventlistener/bytag/${tag}/targets`,
    GET_ALL_CORR_EVENT_TARGETS: () => `/api/corr/config/eventlistener/targets`,
    CREATE_CORR_EVENT_LISTENER: () => `/api/corr/config/eventlistener`,
    UPDATE_CORR_EVENT_LISTENER: (listenerid: number) => `/api/corr/config/eventlistener`,
    UPDATE_CORR_EVENT_TARGET: () => `/api/corr/config/eventlistener/target`,
    UPDATE_CORR_EVENT_CONFIG: (listenerid: number) => `/api/corr/config/eventlistener/config/${listenerid}`,
    CREATE_CORR_TARGET: () => `/api/corr/config/eventlistener/target`,
    GET_CORR_EVENT_QUERIES: (listenerid: number) => `/api/corr/config/eventlistener/${listenerid}/queries`,
    CREATE_CORR_EVENT_QUERY: () => `/api/corr/config/eventlistener/query`,
    UPDATE_CORR_EVENT_QUERY: () => `/api/corr/config/eventlistener/query`,
    CREATE_BULK_SYNC: () => `/api/corr/config/eventlistener/bulk`,
    ADD_EDIT_TOPICMAP: () => `/api/corr/config/topicmaps`,
    GET_TOPICMAPS: () => `/api/corr/config/topicmaps`,
    DELETE_TOPICMAPS: (id: number) => `/api/corr/config/topicmaps/${id}`,
    DATA_SCANNER_HEALTH: () => `/api/corr/datascanner/health`,
    DATA_SCANNER_RESTART: () => `/api/corr/datascanner/restart`,
    RESET_ERROR_STATE: (listenerId: number) => `api/corr/config/eventlistener/reset/${listenerId}`,
    ACTIVATE_DEACTIVATE_LISTENER: (status: boolean) => `api/corr/config/eventlistener/activate/${status}`,
    GET_APP_CONFIGURATIONS: "/api/global/appconfigurations",
    ACTIVATE_DEACTIVATE_TARGETS: (status: boolean) => `api/corr/config/eventlistener/target/changestatus/${status}`,
    GET_VERSIONS: () => `/api/corr/config/appversions`,
    GET_LOG_FILES: () => `/api/corr/config/listlogfiles`,
    DOWNLOAD_LOG_FILE: () => `/api/corr/config/logdownload/multiple`,
    GET_LOG_FILE_CONTENT: (lines: number) => `/api/corr/config/logdownload/${lines}`,
    TEST_CONNECTION: () => `/api/corr/config/testconnection`,
    TEST_EFLOW_CONNECTION: () => `/api/corr/config/testeflow`,
    GET_CORR_IMPORT_EVENT_LISTENERS: () => `/api/corr/config/importeventlistener`,
    ACTIVATE_DEACTIVATE_IMPORT_LISTENER: (status: boolean) => `api/corr/config/importeventlistener/activate/${status}`
}

export enum SearchOperation {
    EQUAL = "eq",
    NOT_EQUAL = "ne",
    GREATER_THAN = "gt",
    LESS_THAN = "lt",
    GREATER_THAN_EQUAL = "ge",
    LESS_THAN_EQUAL = "le",
    //IN = "in",
    //NOT_IN = "ni",
    CONTAINS = "cn",
    NOT_CONTAINS = "nc",
    STARTS_WITH = "sw",
    NOT_STARTS_WITH = "ns",
    ENDS_WITH = "ew",
    NOT_ENDS_WITH = "new",
    BETWEEN = "bw",
    NOT_BETWEEN = "nb"
}

//used in p-table to support column filter support.
export const COLUMN_FILTERS_MATCH_MODES_FOR_STRING = [
    { labelKey: 'common.equals', value: SearchOperation.EQUAL },
    { labelKey: 'common.not_equals', value: SearchOperation.NOT_EQUAL },
    { labelKey: 'common.contains', value: SearchOperation.CONTAINS },
    { labelKey: 'common.not_contains', value: SearchOperation.NOT_CONTAINS },
    { labelKey: 'common.starts_with', value: SearchOperation.STARTS_WITH },
    { labelKey: 'common.not_starts_with', value: SearchOperation.NOT_STARTS_WITH },
    { labelKey: 'common.ends_with', value: SearchOperation.ENDS_WITH },
    { labelKey: 'common.not_ends_with', value: SearchOperation.NOT_ENDS_WITH },
];

export const COLUMN_FILTERS_MATCH_MODES_FOR_CURRENCY = [
    { labelKey: 'common.equals', value: SearchOperation.EQUAL },
    { labelKey: 'common.not_equals', value: SearchOperation.NOT_EQUAL },
    { labelKey: 'common.greater_than', value: SearchOperation.GREATER_THAN },
    { labelKey: 'common.less_than', value: SearchOperation.LESS_THAN },
    { labelKey: 'common.greater_than_or_equals', value: SearchOperation.GREATER_THAN_EQUAL },
    { labelKey: 'common.less_than_or_equals', value: SearchOperation.LESS_THAN_EQUAL },
    // { labelKey: 'Between', value: SearchOperation.BETWEEN },
    // { labelKey: 'Not Between', value: SearchOperation.NOT_BETWEEN }
];
export const COLUMN_FILTERS_MATCH_MODES_FOR_NUMBER = [
    { labelKey: 'common.equals', value: SearchOperation.EQUAL },
    { labelKey: 'common.not_equals', value: SearchOperation.NOT_EQUAL },
    { labelKey: 'common.greater_than', value: SearchOperation.GREATER_THAN },
    { labelKey: 'common.less_than', value: SearchOperation.LESS_THAN },
    { labelKey: 'common.greater_than_or_equals', value: SearchOperation.GREATER_THAN_EQUAL },
    { labelKey: 'common.less_than_or_equals', value: SearchOperation.LESS_THAN_EQUAL },
    // { labelKey: 'Between', value: SearchOperation.BETWEEN },
    // { labelKey: 'Not Between', value: SearchOperation.NOT_BETWEEN }
];

export const DEFAULT_FILTER_MATCH_MODES = {
    string: SearchOperation.CONTAINS,
    currency: SearchOperation.EQUAL,
    int : SearchOperation.EQUAL
};