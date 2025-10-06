namespace corr.integration.infrastructure.ctidbrepo;

public class CTIDBModelConst
{
    public const int INVALID_VALUE = -1;
    public const int DEFAULT_SCORE_LINK = -1;
    /// <summary>
    /// SupplierLink = -100. If BestPriceTypes is "UseDefaultSupplier", this 
    /// supplier will be selected.
    /// </summary>
    public const int DEFAULT_SUPPLIER_FOR_PRICE_LIST = -100;
    public const int ZERO_COST = 0;
    public const int CostDecimalPlace = 2;
    // EstimateRouteName, etc.
    public const int GENERAL_NAME_LEN = 100;

    public const int TOOL_ID_LEN = 50;

    public const int PRODUCTSTYLE_MATERIAL_TYPE_FILTER = 1000;

    public const int PRC_CODE_LEN = 4;
    public const int PRC_DESCRIPTION_LEN = 50;
    /// <summary>
    /// An entry in Machine table named "DUMMY_MACHINE" whose AreaLink = -1 --> 
    /// PrcCode.AreaLink = -1 indicates "Any Machine".
    /// </summary>
    public const int ANY_MACHINE = -1;

    public const int MAX_ADDER_BREAK_LIMIT = 99999999;

    public const int LINEUP_ITEM_MOVED_UNLOCK = 2;

    public const int SYNCED = 10;
    public const int WAITSYNCED = 11;
    public const int NOTSYNCED = 12;
    public const int UPDATESYNC = 13;

    //Purchase Orders for Materials, Tools, Orders in case of BOD Trans [since shared ctilibrary46,don't want to change in that project]
    public const int rPURCHASE_ORDERS_EXPORT_FLAG = 821;//Validated CTI.DB.Constants for using next number
}

public class CTIDBConstants
{

    public const int ADDRESS_DEFAULT_ADDRESSLINK_VALUE = 0;

    public const int AREASHFT_ACTIVESHIFT_DOWN = 0;

    public const int AREASHFT_ACTIVESHIFT_ACTIVE = 1;

    public const string CFG_UNITSYSTEM_METRIC = "Metric";

    public const string CFG_UNITSYSTEM_IMPERIAL = "Imperial";

    public const int CFG_EDITMETHOD_CUSTOM = 0;

    public const int CFG_EDITMETHOD_STANDARD = 1;

    public const string CFG_SETTING_VALUE_TRUE = "true";

    public const string CFG_SETTING_VALUE_FALSE = "false";

    public const int CFG_SCOPE_SYSTEM = 1;

    public const int CFG_SCOPE_APPLICATION = 2;

    public const int CFG_SCOPE_WORKSTATION = 4;

    public const int CFG_SCOPE_USER = 8;

    public const int CFG_SYSTEM_WORKSTATION_NODE = -100;

    public const string CFG_CREATE_OPERATION_FOR_PARENT_ORDER = "Create Operation For Parent Order";

    public const int COMPOBJ_Order = 1001;

    public const int COMPOBJ_LineupItem = 1002;

    public const int COMPOBJ_Specification = 1003;

    public const int COMPOBJ_Grade = 1004;

    public const int COMPOBJ_Area = 1005;

    public const int COMPOBJ_Routing = 1006;

    public const int COMPOBJ_Machine = 1007;

    public const int COMPOBJ_Combination = 1008;

    public const int COMPOBJ_Operation = 1009;

    public const int COMPOBJ_MachineDowntime = 1010;

    public const int COMPOBJ_Rollstock = 1014;

    public const int COMPOBJ_RollstockShipment = 1015;

    public const int COMPOBJ_PaperGrade = 1016;

    public const int COMPOBJ_StockQuantity = 1017;

    public const int COMPOBJ_Application = 1018;

    public const int COMPOBJ_BillOfLading = 1019;

    public const int COMPOBJ_Load = 1020;

    public const int COMPOBJ_Trailer = 1021;

    public const int COMPOBJ_ToolMaterial = 1022;

    public const int COMPOBJ_ConfigurationSetting = 1023;

    public const int COMPOBJ_CorrGradeScore = 1024;

    public const int COMPOBJ_Customer = 1025;

    public const int COMPOBJ_Material = 1026;

    public const int COMPOBJ_Product = 1027;

    public const int COMPOBJ_Quotation = 1028;

    public const int COMPOBJ_PalletType = 1029;

    public const int COMPOBJ_Plant = 1030;

    public const int COMPOBJ_Receipt = 1031;

    public const int COMPOBJ_Invoice = 1032;

    public const int COMPOBJ_OrderPromisingRuleTemplate = 1033;

    public const int COMPOBJ_OrderPromisingRuleMachine = 1034;

    public const int COMPOBJ_Tool = 1035;

    public const int CONTROLLER_UNDEFINED = 1;

    public const int CONTROLLER_NOT_IN_USE = 0;

    public const int CONTROLLER_NOT_PRESENT = 1;

    public const int CONTROLLER_PRESENT = 2;

    public const int CORRCOMBSEGMENT_SEGMENT_INDEX_FIRST_SHIFT = 1;

    public const int CORR_SHAFT_ASSIGN_PRIORITY_SLITTER = -1;

    public const int CORR_SHAFT_AUTOMATIC_SLITTER = -1;

    public const int CORR_SHAFT_AUTOMATIC_NO = 0;

    public const int CORR_SHAFT_AUTOMATIC_YES = 1;

    public const int CORR_SHAFT_LINK_NOT_ASSIGNED = -100;

    public const int CORR_SHAFT_OFFSET_PATTERN_ODD = 0;

    public const int CORR_SHAFT_OFFSET_PATTERN_EVEN = 1;

    public const int CORR_SHAFT_OFFSET_PATTERN_CHANGABLE = 2;

    public const int CORR_SHAFT_OFFSET_PATTERN_NONE = 3;

    public const int CORR_SHAFT_NOT_PAIRED_SCORING = 0;

    public const int CORR_SHAFT_PAIRED_SCORING = 1;

    public const int CORRUGAT_SAME_PATTERN_OUTS_NO = 0;

    public const int CORRUGAT_SAME_PATTERN_OUTS_YES = 1;

    public const int CREDITTERMS_DEFAULT_CREDITTERMSLINK_VALUE = 1;

    public const int CUSTOMER_DEFAULT_CUSTOMERLINK_VALUE = 1;

    public const int DISCHARGE_DIRECTION_NOT_DEFINED = -1;

    public const int DISCHARGE_DIRECTION_OPERATOR = 1;

    public const int DISCHARGE_DIRECTION_DRIVE = 2;

    public const int DISCHARGE_DIRECTION_FORWARD = 3;

    public const double FLUTE_SINGLEWALL_MINCALIPER = 0.0015;

    public const double FLUTE_SINGLEWALL_SMALLCALIPER = 0.003;

    public const double FLUTE_SINGLEWALL_BIGCALIPER = 0.015;

    public const double FLUTE_SINGLEWALL_MAXCALIPER = 0.03;

    public const double FLUTE_DOUBLEWALL_MINCALIPER = 0.003;

    public const double FLUTE_DOUBLEWALL_SMALLCALIPER = 0.006;

    public const double FLUTE_DOUBLEWALL_BIGCALIPER = 0.03;

    public const double FLUTE_DOUBLEWALL_MAXCALIPER = 0.06;

    public const double FLUTE_TRIPLEWALL_MINCALIPER = 0.0045000000000000005;

    public const double FLUTE_TRIPLEWALL_SMALLCALIPER = 0.009000000000000001;

    public const double FLUTE_TRIPLEWALL_BIGCALIPER = 0.045;

    public const double FLUTE_TRIPLEWALL_MAXCALIPER = 0.09;

    public const int GRADPAPR_LINER = 0;

    public const int GRADPAPR_MEDIUM = 1;

    public const int GRADE_DOES_NOT_EXIST = 0;

    public const int INTEGRATION_STATUS_UNRELEASED = 0;

    public const int INTEGRATION_STATUS_ON_HOLD = 5;

    public const int INTEGRATION_STATUS_RELEASED = 10;

    public const int INTEGRATION_STATUS_IN_TRIM_GROUP = 12;

    public const int INTEGRATION_STATUS_PARTIALLY_SCHEDULED = 15;

    public const int INTEGRATION_STATUS_FULLY_SCHEDULED = 20;

    public const int INTEGRATION_STATUS_CORRUGATING = 40;

    public const int INTEGRATION_STATUS_CORRUGATED = 45;

    public const int INTEGRATION_STATUS_CONVERTING = 50;

    public const int INTEGRATION_STATUS_CLOSED = 70;

    public const int INTEGRATION_STATUS_PARTIALLY_CONVERTED = 80;

    public const int INTEGRATION_STATUS_IN_SHIPPING = 90;

    public const int INTEGRATION_STATUS_LOADING = 110;

    public const int INTEGRATION_STATUS_SHIPPED = 120;

    public const int INTEGRATION_STATUS_CANCELED = 253;

    public const int INTEGRATION_STATUS_ARCHIVED = 254;

    public const int INTEGRATION_STATUS_UNRELEASED_WITH_WARNINGS = 255;

    public const int Importlog_Event_SummaryInformation = 1000;

    public const int ImportLog_Event_Order_Added = 1001;

    public const int ImportLog_Event_Order_Changed = 1002;

    public const int ImportLog_Event_Order_Deleted = 1003;

    public const int ImportLog_Event_Order_Not_Loaded = 1004;

    public const int ImportLog_Event_LineupItem_Added = 2001;

    public const int ImportLog_Event_LineupItem_Changed = 2002;

    public const int ImportLog_Event_LineupItem_Deleted = 2003;

    public const int ImportLog_Event_Specification_Added = 3001;

    public const int ImportLog_Event_Specification_Changed = 3002;

    public const int ImportLog_Event_Specification_Deleted = 3003;

    public const int ImportLog_Event_Grade_Added = 4001;

    public const int ImportLog_Event_Grade_Changed = 4002;

    public const int ImportLog_Event_Grade_Deleted = 4003;

    public const int ImportLog_Event_Area_Added = 5001;

    public const int ImportLog_Event_Area_Changed = 5002;

    public const int ImportLog_Event_Area_Deleted = 5003;

    public const int ImportLog_Event_Routing_Added = 6001;

    public const int ImportLog_Event_Routing_Changed = 6002;

    public const int ImportLog_Event_Routing_Deleted = 6003;

    public const int ImportLog_Event_Machine_Added = 7001;

    public const int ImportLog_Event_Machine_Changed = 7002;

    public const int ImportLog_Event_Machine_Deleted = 7003;

    public const int ImportLog_Event_Combination_Added = 8001;

    public const int ImportLog_Event_Combination_Changed = 8002;

    public const int ImportLog_Event_Combination_Deleted = 8003;

    public const int ImportLog_Event_Operation_Added = 9001;

    public const int ImportLog_Event_Operation_Changed = 9002;

    public const int ImportLog_Event_Operation_Deleted = 9003;

    public const int ImportLog_Event_Rollstock_Added = 14001;

    public const int ImportLog_Event_Rollstock_Changed = 14002;

    public const int ImportLog_Event_Rollstock_Deleted = 14003;

    public const int ImportLog_Event_RollstockShipment_Added = 15001;

    public const int ImportLog_Event_RollstockShipment_Changed = 15002;

    public const int ImportLog_Event_RollstockShipment_Deleted = 15003;

    public const int ImportLog_Event_PaperGrade_Added = 16001;

    public const int ImportLog_Event_PaperGrade_Changed = 16002;

    public const int ImportLog_Event_PaperGrade_Deleted = 16003;

    public const int ImportLog_Event_StockQuantity_Added = 17001;

    public const int ImportLog_Event_StockQuantity_Changed = 17002;

    public const int ImportLog_Event_StockQuantity_Deleted = 17003;

    public const int ImportLog_SubEvent_OK = 0;

    public const int ImportLog_SubEvent_NoGrade = 1;

    public const int ImportLog_SubEvent_InvalidWidth = 2;

    public const int ImportLog_SubEvent_InvalidLength = 3;

    public const int ImportLog_SubEvent_InvalidScore = 4;

    public const int ImportLog_SubEvent_InvalidQuantity = 5;

    public const int ImportLog_SubEvent_OrderInUse = 6;

    public const int ImportLog_SubEvent_GradeInUse = 7;

    public const int ImportLog_SubEvent_PaperInUse = 8;

    public const int ImportLog_SubEvent_SumScoresNotEqualBlankWidth = 9;

    public const int ImportLog_SubEvent_InvalidCorrugatorID = 10;

    public const int ImportLog_SubEvent_OrderChangeSentOrderNotInDB = 11;

    public const int ImportLog_SubEvent_OrderChangeSentButOrderIsScheduled = 12;

    public const int ImportLog_SubEvent_OrderNotLoadedAsExceptionRaisedOnInsert = 13;

    public const int ImportLog_SubEvent_OrderNotDeletedAsOrderDoesNotExist = 14;

    public const int ImportLog_SubEvent_OrderNotDeletedAsOrderIsScheduled = 15;

    public const int ImportLog_SubEvent_OrderNotInsertedAsOrderAlreadyExists = 16;

    public const int ImportLog_SubEvent_OrderLeadTimeShort = 17;

    public const int LABORCAT_DEFAULT_SYSTEMADMIN = -35;

    public const int LABORCAT_DEFAULT_PLANTEMPLOYEE = -100;

    public const int LABORCAT_DEFAULT_OPERATOR = 1;

    public const int LABORCAT_DEFAULT_DOUBLEBACKER = 2;

    public const int LABORCAT_DEFAULT_CONTROLROOM = 3;

    public const int LABORCAT_DEFAULT_STACKEROPERATOR = 4;

    public const int LABORCAT_DEFAULT_SHEET1 = 5;

    public const int LABORCAT_DEFAULT_SHEET2 = 6;

    public const int LABORCAT_DEFAULT_BANDER1 = 7;

    public const int LABORCAT_DEFAULT_BANDER2 = 8;

    public const int LABORCAT_DEFAULT_CLAMPTRUCK = 9;

    public const int LABORCAT_DEFAULT_SHIPPER = 10;

    public const int LABORCAT_DEFAULT_MAINTENANCE = 11;

    public const int LABORCAT_DEFAULT_ELECTRICAL = 12;

    public const int LEVEL_INDEX_NO_KNIFE = -1;

    public const int LEVEL_INDEX_TOP_KNIFE = 0;

    public const int LEVEL_INDEX_MIDDLE_KNIFE = 1;

    public const int LEVEL_INDEX_LOWER_KNIFE = 2;

    public const int LEVEL_INDEX_MAX_KNIVES = 2;

    public const string LOCK_TABLE_NAME_COMBINATION = "COMBINATION";

    public const string LOCK_TABLE_NAME_OPERATION = "OPERATION";

    public const int LOCK_TYPE_UNSCHEDULED = 1;

    public const int LOCK_TYPE_SCHEDULED = 2;

    public const int LUSTATUS_NEW = 0;

    public const int LUSTATUS_WAITING = 10;

    public const int LUSTATUS_SETUP = 20;

    public const int LUSTATUS_SETUP_PAUSED = 25;

    public const int LUSTATUS_RUNNING = 30;

    public const int LUSTATUS_STOPPED = 40;

    public const int LUSTATUS_COMPLETED = 50;

    public const int LUSTATUS_SPLIT = 60;

    public const int LUSTATUS_DISCARDED = 70;

    public const int LUSTATUS_FIELD_NOT_USED = -999;

    public const int LUISTATE_DELETED = -10;

    public const int LUISTATE_SCHEDULE_BRG_INSERT = -3;

    public const int LUISTATE_UNSCHEDULED = 0;

    public const int LUISTATE_NEW_STATE_5 = 5;

    public const int LUISTATE_DELETED_AT_CORRUGATOR = 5;

    public const int LUISTATE_SCHEDULED = 10;

    public const int LUISTATE_COMMITTED = 20;

    public const int LUISTATE_REQ_COMMITTED = 25;

    public const int LUISTATE_REQ_ACTIVE = 30;

    public const int LUISTATE_ACTIVE = 40;

    public const int LUISTATE_REQ_DELETE = 43;

    public const int LUISTATE_REQ_MOVE = 46;

    public const int LUISTATE_CURRENT = 50;

    public const int LUISTATE_HISTORY = 60;

    public const int LUISTATE_ARCHIVE = 70;

    public const int LUISTATE_FIELD_NOT_USED = -999;

    public const int LUPAPER_SPLITROLL_POSITION_UNDEFINED = 0;

    public const int LUPAPER_DEFAULT_WEIGHT_PER_AREA_VALUE = 110;

    public const int LUWEOP_NO_FLUTE_DEFINED = 1;

    public const int LUWEOP_NO_TAKEUP_FACTOR_DEFINED = 0;

    public const int MACHHIST_IDLE = 1000;

    public const int MACHHIST_REQUEST_SPLIT = 1085;

    public const int MACHHIST_REQUEST_COMPLETE = 1090;

    public const int MACHHIST_REQUEST_DISCARD = 1095;

    public const int MACHHIST_WAITING = 1100;

    public const int MACHHIST_REQUEST_ABORT = 1105;

    public const int MACHHIST_REQUEST_SETUP = 1195;

    public const int MACHHIST_SETUP = 1200;

    public const int MACHHIST_REQUEST_SETUP_PAUSE = 1295;

    public const int MACHHIST_SETUP_PAUSE = 1300;

    public const int MACHHIST_RUNNING = 1400;

    public const int MACHHIST_DOWN = 1500;

    public const int MACHINE_INTERFACE_STATE_UNUSED = 0;

    public const int MACHINE_INTERFACE_STATE_REQUEST_ENABLED = 10;

    public const int MACHINE_INTERFACE_STATE_REQUEST_DISABLED = 20;

    public const int MACHINE_INTERFACE_STATE_DISABLED = 30;

    public const int MACHINE_INTERFACE_STATE_LINKED = 40;

    public const int MACHINE_INTERFACE_STATE_DOWN = 50;

    public const int MACHINE_INTERFACE_STATE_PENDING = 60;

    public const int MACHINE_INTERFACE_STATE_RETRY_MODE = 70;

    public const int MACHSTAT_UNDEFINED = 10;

    public const int MACHSTAT_IDLE = 0;

    public const int MACHSTAT_IDLE_PAUSED = 10;

    public const int MACHSTAT_SETUP = 200;

    public const int MACHSTAT_SETUP_PAUSE = 300;

    public const int MACHSTAT_PRE_RUN = 390;

    public const int MACHSTAT_RUNNING = 400;

    public const int MACHSTAT_PRE_DOWN = 490;

    public const int MACHSTAT_DOWN = 500;

    public const int MACHTYPE_CORRUGATOR = 1;

    public const int MACHTYPE_FINISHING_MACHINE = 2;

    public const int MACHTYPE_CONVEYOR = 3;

    public const int MACHTYPE_UNITIZER = 4;

    public const int MACHTYPE_SLITTER = 5;

    public const int MACHTYPE_AUTO = 6;

    public const int MACHTYPE_FINMACH_NO_ROUTING = 255;

    public const int MILL_ORDER_TYPE_INTERNAL_SUPPLY = 0;

    public const int MILL_ORDER_TYPE_TRADE = 1;

    public const int MILL_ORDER_TYPE_CORPORATE_PURCHASE = 2;

    public const int MILL_ORDER_TYPE_LOCAL_PURCHASE = 3;

    public const int OBJ_ALERT = 1;

    public const int OBJ_ALRTHIST = 2;

    public const int OBJ_AREA = 3;

    public const int OBJ_AREACAT = 4;

    public const int OBJ_AREACREW = 5;

    public const int OBJ_AREASHFT = 6;

    public const int OBJ_COMBINAT = 7;

    public const int OBJ_COMMPARM = 8;

    public const int OBJ_CORCMOUT = 9;

    public const int OBJ_CORRCOMB = 10;

    public const int OBJ_CORREXCL = 11;

    public const int OBJ_CORRFLUT = 12;

    public const int OBJ_CORRLEVL = 13;

    public const int OBJ_CORROPER = 14;

    public const int OBJ_CORRSHFT = 15;

    public const int OBJ_CORRSTCK = 16;

    public const int OBJ_CORUGAT = 17;

    public const int OBJ_CORRXDET = 18;

    public const int OBJ_CTIUSER = 19;

    public const int OBJ_CUSTOMER = 20;

    public const int OBJ_DRIVER = 21;

    public const int OBJ_FINOPER = 22;

    public const int OBJ_FLUTE = 23;

    public const int OBJ_COPCOLOR = 24;

    public const int OBJ_GRADE = 25;

    public const int OBJ_GRADPAPR = 26;

    public const int OBJ_GRADPRC = 27;

    public const int OBJ_INKCOLOR = 28;

    public const int OBJ_LABORCAT = 29;

    public const int OBJ_LUABSSCR = 30;

    public const int OBJ_LUABSSLT = 31;

    public const int OBJ_LUBASE = 32;

    public const int OBJ_LUBOARD = 33;

    public const int OBJ_LUPAPER = 34;

    public const int OBJ_LUPRC = 35;

    public const int OBJ_LUSCSHFT = 36;

    public const int OBJ_LUSLSHFT = 37;

    public const int OBJ_LUSNGLFC = 38;

    public const int OBJ_MACHDNRS = 39;

    public const int OBJ_MACHDOWN = 40;

    public const int OBJ_MACHHIST = 41;

    public const int OBJ_MACHINE = 42;

    public const int OBJ_MACHPRC = 43;

    public const int OBJ_MACHSCHD = 44;

    public const int OBJ_MACHSECT = 45;

    public const int OBJ_MACHSTOP = 46;

    public const int OBJ_MACHWAST = 47;

    public const int OBJ_NODEDEF = 48;

    public const int OBJ_OPERAT = 49;

    public const int OBJ_OPERSECT = 50;

    public const int OBJ_OPERVALD = 51;

    public const int OBJ_OPERWAST = 52;

    public const int OBJ_OPWSTRES = 53;

    public const int OBJ_ORDMAS = 54;

    public const int OBJ_ORDSTK = 55;

    public const int OBJ_PLANT = 56;

    public const int OBJ_PRCCODE = 57;

    public const int OBJ_PRCEXCL = 58;

    public const int OBJ_RELSCORE = 59;

    public const int OBJ_ROLLSTCK = 60;

    public const int OBJ_ROLLSTND = 61;

    public const int OBJ_SCHEDCFG = 62;

    public const int OBJ_SCHEDEXP = 63;

    public const int OBJ_SCORE = 64;

    public const int OBJ_SCOREXCL = 65;

    public const int OBJ_SECTION = 66;

    public const int OBJ_SHFTSCOR = 67;

    public const int OBJ_SLITSCOR = 68;

    public const int OBJ_SPECCOLR = 69;

    public const int OBJ_SPECMAS = 70;

    public const int OBJ_SPECOPER = 71;

    public const int OBJ_SPECPRC = 72;

    public const int OBJ_SPECSCOR = 73;

    public const int OBJ_SPECSTCK = 74;

    public const int OBJ_SPECVALD = 75;

    public const int OBJ_STOCKQTY = 76;

    public const int OBJ_STOPREAS = 77;

    public const int OBJ_SYSCON = 78;

    public const int OBJ_TGSETUPS = 79;

    public const int OBJ_TRANSACT = 80;

    public const int OBJ_UNRESJOB = 81;

    public const int OBJ_USERFUNC = 82;

    public const int OBJ_USERLEVL = 83;

    public const int OBJ_WASTREAS = 84;

    public const int OBJ_WENDSTA = 85;

    public const int OBJ_WRKHIST = 86;

    public const int OBJ_WKRLACAT = 87;

    public const int OBJ_WKRLOGIN = 88;

    public const int OBJ_WORKER = 89;

    public const int OBJ_FORMAT = 90;

    public const int OBJ_ROWDET = 91;

    public const int OBJ_PAPERGRADE = 92;

    public const int OBJ_GRADCONV = 93;

    public const int OBJ_STACKCNT = 94;

    public const int OBJ_CORRGRADESCORE = 95;

    public const int TEST_123 = 123;

    public const int OPERAT_STAGE_NUMBER_CORRUGATOR = 1;

    public const int ORDERS_FLAGSPECIALINSTRUCTIONS_TRUE = 1;

    public const int ORDERS_FLAGSPECIALINSTRUCTIONS_FALSE = 0;

    public const int ORDERS_ORDER_TYPE_REGULAR = 0;

    public const int ORDERS_ORDER_TYPE_DUNNAGE = 1;

    public const int ORDERS_ORDER_TYPE_WASTE = 2;

    public const int ORDERS_ORDER_TYPE_FROMSTOCK = 3;

    public const int ORDERS_ORDER_TYPE_INSERTED_INTERNALLY = 4;

    public const int ORDERS_ORDER_TYPE_SAMPLE = 5;

    public const int ORDERS_ORDER_TYPE_STOCK_ORDER = 6;

    public const int ORDERS_ORDER_TYPE_SPEC = 7;

    public const int ORDERS_ORDER_TYPE_FARMOUT = 8;

    public const int ORDERS_ORDER_TYPE_FOAM = 9;

    public const int ORDERS_ORDER_TYPE_AUTOWASTE = 10;

    public const int ORDER_SHEETMANAGER_STATUSFLAG_SHIPPED = 1;

    public const int ORDER_SHEETMANAGER_STATUSFLAG_FULLYSHIPPED = 2;

    public const int ORDER_SHEETMANAGER_STATUSFLAG_INVOICED = 4;

    public const int PAPERGRADE_STOCKID_MAX_LENGTH = 12;

    public const int PASS_ASSIGN_LEFT = 0;

    public const int PASS_ASSIGN_MIDDLE = 1;

    public const int PASS_ASSIGN_RIGHT = 2;

    public const int PLANT_DEFAULTLINK = -1;

    public const int PRICELIST_ROUNDING_METHOD_NONE = 0;

    public const int PRICELIST_ROUNDING_METHOD_OFF = 1;

    public const int PRICELIST_ROUNDING_METHOD_DOWN = 2;

    public const int PRICELIST_ROUNDING_METHOD_UP = 3;

    public const int PROCESSTYPEFLAG_COMMENT = 0;

    public const int PROCESSTYPEFLAG_PERAREA = 1;

    public const int PROCESSTYPEFLAG_FLATCHARGE = 2;

    public const int PROCESSTYPEFLAG_PERCENTAGE = 4;

    public const int PROCESSTYPEFLAG_PERLINEAL = 8;

    public const int PROCESSTYPE_COMMENT = 0;

    public const int PROCESSTYPE_PRICEPERAREA = 1;

    public const int PROCESSTYPE_ADHESIVE = 2;

    public const int PROCESSTYPE_SETUPCHARGE = 3;

    public const int PROCESSTYPE_FLUTEUPCHARGE = 4;

    public const int PROCESSTYPE_MINLENGTH_UPCHARGE_PERAREA = 5;

    public const int PROCESSTYPE_MINWIDTH_UPCHARGE_PERAREA = 6;

    public const int PROCESSTYPE_SALESTAX = 7;

    public const int PROCESSTYPE_LARGEAREADISCOUNT = 8;

    public const int PROCESSTYPE_SMALLAREASETUPCHARGE = 9;

    public const int PROCESSTYPE_SETUP_AND_PERAREA = 10;

    public const int PROCESSTYPE_PO_DISCOUNT = 11;

    public const int PROCESSTYPE_SCORE_SETUP_CHARGE = 12;

    public const int PROCESSTYPE_CORRTAG_TAG_FORMAT = 13;

    public const int PROCESSTYPE_PRICEPERLINEAL = 14;

    public const int PROCESSTYPE_GRADE_ADDON = 15;

    public const int PROCESSTYPE_SETUP_AND_PERAREA_RANGE = 16;

    public const int PROCESSTYPE_ORDER_PRIORITY_ADJUSTMENT = 17;

    public const int PROCESSTYPE_ORDER_DATE_ADJUSTMENT = 18;

    public const int PROCESSTYPE_ADJUST_SETUP_CODES_ON_SPEC = 19;

    public const int PROCESSTYPE_ROLLSTOCK_CERTIFICATION = 20;

    public const int PROCESSTYPE_OTHERCHARGES = 22;

    public const int PROCESSTYPE_QUALITY_CHECK = 23;

    public const int PRCCATEGORY_PRICELIST = 1;

    public const int PRCCATEGORY_ORDERENTRY = 2;

    public const int PRCCATEGORY_SCHEDULING = 4;

    public const int PRCCATEGORY_DRYEND = 8;

    public const int PRCCATEGORY_WETEND = 16;

    public const int PRCCATEGORY_STRAPPING = 32;

    public const int PRCCATEGORY_SHIPPING = 64;

    public const int PRCCATEGORY_INVOICING = 128;

    public const int PRCCATEGORY_GRADES = 256;

    public const int PRCCATEGORY_SPECIALATTENTION = 512;

    public const int PRCCATEGORY_OUTSIDE_PURCHASES = 1024;

    public const double ROLL_MAX_ROLL_WIDTH = 5.0;

    public const double ROLL_MIN_ROLL_WIDTH = 0.51;

    public const double ROLL_MAX_LINEAL = 20000.0;

    public const double ROLL_MIN_LINEAL = 10.0;

    public const double ROLL_MAX_LINEAL_SHIP = 2000000.0;

    public const double ROLL_MIN_LINEAL_SHIP = 10.0;

    public const double ROLL_MIN_DIAMETER = 0.17948;

    public const double ROLL_MAX_DIAMETER = 2.15385;

    public const double ROLL_MIN_CORE_DIA = 0.02564;

    public const double ROLL_MAX_CORE_DIA = 0.30769;

    public const double ROLL_MIN_CALIPER = 2.54E-05;

    public const double ROLL_MAX_CALIPER = 0.0064102564;

    public const double ROLL_MAX_WEIGHT = 4535.9239;

    public const double ROLL_MIN_WEIGHT = 4.544;

    public const double ROLL_MAX_WEIGHT_SHIP = 400000.0;

    public const double ROLL_MIN_WEIGHT_SHIP = 4.544;

    public const double ROLL_MIN_MOISTURE = 0.0;

    public const double ROLL_MAX_MOISTURE = 0.15;

    public const double ROLL_MIN_CURRENCY = 1E-05;

    public const double ROLL_MAX_CURRENCY = 1000000.0;

    public const double ROLL_MIN_ROLL_COUNT = 0.0;

    public const double ROLL_MAX_ROLL_COUNT = 800.0;

    public const double ROLL_MIN_BASIS_WEIGHT = 20.0;

    public const double ROLL_MAX_BASIS_WEIGHT = 830.0;

    public const double ROLL_MAX_INTEGER100 = 100.0;

    public const double ROLL_MIN_INTEGER100 = 0.0;

    public const double ROLL_MIN_WEIGHT_TONS = 0.0;

    public const double ROLL_MAX_WEIGHT_TONS = 40000.0;

    public const int ROLL_DELETIONCODE_SET = 1;

    public const int ROLL_DELETIONCODE_CLEAR = 0;

    public const int RollStandIndex_Left = 0;

    public const int RollStandIndex_Right = 1;

    public const int ROLLSTATUS_NONE = 0;

    public const int ROLLSTATUS_CREATE = 1;

    public const int ROLLSTATUS_ONSTAND = 2;

    public const int ROLLSTATUS_USEDUP = 3;

    public const int ROLLSTATUS_INSTOCK = 4;

    public const int ROLLSTATUS_RUNNING = 5;

    public const int ROLLSTATUS_SOLD = 6;

    public const int ROLLSTATUS_DELETED = 8;

    public const int ROLLSTATUS_QUEUED = 9;

    public const int ROLLSTATUS_UNLOADING = 10;

    public const int ROLLSTATUS_DEQUEUING = 11;

    public const int ROLLSTATUS_QUEUEING = 12;

    public const int ROLLSTATUS_PARTIALCONS = 14;

    public const int ROLLSTATUS_TRANSFERRED = 15;

    public const int ROLLSTATUS_INCONSIGNMENT = 19;

    public const int ROLLSTATUS_INROUTE = 20;

    public const int REVHIST_APPLICATION_DB_CONNECTED = 1;

    public const int REVHIST_APPLICATION_DB_DISCONNECTED = 2;

    public const int REVHIST_BOL_CREATED = 1;

    public const int REVHIST_BOL_CHANGED = 2;

    public const int REVHIST_BOL_PRINTED = 3;

    public const int REVHIST_BOL_CLOSED = 4;

    public const int REVHIST_LOAD_SCAN = 0;

    public const int REVHIST_LOAD_MOVED = 1;

    public const int REVHIST_LOAD_QTY_CHANGE = 2;

    public const int REVHIST_LOAD_ADD_BOL = 3;

    public const int REVHIST_LOAD_REMOVE_BOL = 4;

    public const int REVHIST_TRAILER_ADD = 1;

    public const int REVHIST_TRAILER_MOVE = 2;

    public const int REVHIST_TRAILER_CLOSE = 3;

    public const int REVHIST_TRAILER_CHANGE = 4;

    public const int REVHIST_CONV_OP_JOB_MOVE_WITHIN_LINEUP = 4;

    public const int REVHIST_CONV_OP_JOB_MOVE_TO_ANOTHER_MACHINE = 5;

    public const int REVHIST_CONV_OP_SETUP_STARTED = 6;

    public const int REVHIST_CONV_OP_RUN_START = 7;

    public const int REVHIST_CONV_OP_RUN_TO_DOWN = 8;

    public const int REVHIST_CONV_OP_DOWN_TO_RUN = 9;

    public const int REVHIST_CONV_OP_JOB_COMPLETED = 10;

    public const int REVHIST_CONV_OP_JOB_SPLIT_NEXT = 11;

    public const int REVHIST_CONV_OP_JOB_SPLIT_UNSCHEDULED = 12;

    public const int REVHIST_CONV_OP_CORRECT_PRODUCTION_HISTORY_SWAPPED_TO_THIS_OPERATION = 16;

    public const int REVHIST_CONV_OP_CORRECT_PRODUCTION_HISTORY_SWAPPED_FROM_THIS_OPERATION = 17;

    public const int REVHIST_CONV_OP_CORRECT_PRODUCTION_CURRENT_SWAPPED_TO_THIS_OPERATION = 18;

    public const int REVHIST_CONV_OP_CORRECT_PRODUCTION_CURRENT_SWAPPED_FROM_THIS_OPERATION = 19;

    public const int REVHIST_CONV_OP_JOB_SPLIT_AND_MOVED_TO_ANOTHER_MACHINE = 20;

    public const int REVHIST_CONV_OP_JOB_COMPLETION_CANCELLED = 21;

    public const int REVHIST_CONV_OP_JOB_RESET = 22;

    public const int REVHIST_CONV_OP_OPERATION_ARCHIEVED = 23;

    public const int REVHIST_CONV_OP_COMMITTED = 24;

    public const int REVHIST_CONV_OP_BOARD_RECEIPTED = 25;

    public const int REVHIST_ORDER_ADD = 1;

    public const int REVHIST_ORDER_CHANGED = 2;

    public const int REVHIST_ORDER_ADD_WITH_WARNINGS = 3;

    public const int REVHIST_ORDER_ADD_WITH_ERRORS = 4;

    public const int REVHIST_ORDER_CHANGED_WITH_WARNINGS = 5;

    public const int REVHIST_ORDER_CHANGED_WITH_ERRORS = 6;

    public const int REVHIST_ORDER_DELETED = 7;

    public const int REVHIST_ROLLSTOCK_ADD = 1;

    public const int REVHIST_ROLLSTOCK_RECEIVED = 2;

    public const int REVHIST_ROLLSTOCK_HOLD_PLACED = 4;

    public const int REVHIST_ROLLSTOCK_HOLD_REMOVED = 5;

    public const int REVHIST_ROLLSTOCK_EDIT = 6;

    public const int REVHIST_ROLLSTOCK_DELETE = 7;

    public const int REVHIST_ROLLSTOCK_MOVE = 8;

    public const int REVHIST_ROLLSTOCK_MOUNT = 9;

    public const int REVHIST_ROLLSTOCK_DISMOUNT = 10;

    public const int REVHIST_ROLLSTOCK_START_OF_RUNNING = 11;

    public const int REVHIST_ROLLSTOCK_END_OF_RUNNING = 12;

    public const int REVHIST_ROLLSTOCK_FULLY_CONSUMED = 13;

    public const int REVHIST_ROLLSTOCK_ROLL_TAG_PRINTED = 15;

    public const int REVHIST_ROLLSTOCK_ROLL_SOLD = 16;

    public const int REVHIST_ROLLSTOCK_CANCELLED = 17;

    public const int REVHIST_ROLLSTOCK_EXPORTED = 18;

    public const int REVHIST_ROLLSTOCK_SUBMITACR = 19;

    public const int REVHIST_ROLLSTOCK_SUBMITQIR = 20;

    public const int REVHIST_ROLLSTOCK_ROLLINGPRICECHANGE = 21;

    public const int REVHIST_ROLLSTOCK_USAGE_CREATED = 22;

    public const int REVHIST_ROLLSTOCK_UNARCHIVED = 23;

    public const int REVHIST_ROLLSTOCK_MANUALLYADJUSTED_AFTER_DISMOUNT = 24;

    public const int REVHIST_ROLLSTOCK_AUTOMATICSPLICECANCELLED = 25;

    public const int REVHIST_ROLLSTOCK_USAGE_DELETED = 26;

    public const ushort SHIPMENT_STATUS_RECEIVED = 1;

    public const ushort SHIPMENT_STATUS_UNLOADING = 2;

    public const ushort SHIPMENT_UPLOADED_ZYTEK_TRANSIT = 1;

    public const ushort SHIPMENT_UPLOADED_MERCIA = 2;

    public const ushort SHIPMENT_UPLOADED_CORRCHAIN = 4;

    public const ushort SHIPMENT_UPLOADED_ZYTEK_RECEIVED = 8;

    public const int ROLLPOHEAD_STATUS_OPEN = 0;

    public const int ROLLPOHEAD_STATUS_CLOSED = 10;

    public const ushort ROLLPOHEAD_UPLOADED_MAS90 = 1;

    public const ushort ROLLPOHEAD_UPLOADED_PRODUCTIONSYSTEM = 2;

    public const ushort ROLLPOHEAD_UPLOADED_CORRCHAIN = 4;

    public const int ROLLPOTYPE_SALESORDER = 0;

    public const int ROLLPOTYPE_PRODUCTIONORDER = 1;

    public const int ROLLPOTYPE_RFQ = 2;

    public const int ROLLPOTYPE_PLANTORDER = 3;

    public const int ROLLUSAGE_UPLOADED_ZYTEK = 1;

    public const int rPRODUCTION_UPLOAD_HISTORY_BRIDGE = 1;

    public const int rPRODUCTION_UPLOAD_CORRUGATOR_PRODUCTION_MODULE = 2;

    public const int rPRODUCTION_UPLOAD_CORRUGATOR_PRODUCTION_DSS_FORMAT = 4;

    public const int rPRODUCTION_UPLOAD_HRMS_FORMAT = 8;

    public const int rPRODUCTION_UPLOAD_CORRUGATOR_SCHEDULE_EXPORT = 16;

    public const int rPRODUCTION_UPLOAD_CONVERTING_HISTORY_RS = 32;

    public const int rPRODUCTION_UPLOAD_CONVERTING_PRODUCTION_MODULES = 64;

    public const int rPRODUCTION_UPLOAD_CORRUGATOR_PRODUCTION_CONVEYORSYSTEM = 128;

    public const int rPRODUCTION_UPLOAD_CORRUGATOR_PRODUCTION_ROLLCERTIFICATION = 256;

    public const int rPRODUCTION_UPLOAD_CORRUGATOR_PRODUCTION_GROUPORDERS = 8192;

    public const int rPRODUCTION_ORDER_SENT_TO_AC4D = 16384;

    public const int rORDERS_EXPORT_FLAG_TO_CORRTRIM = 1;

    public const int rORDERS_EXPORT_FLAG_TO_CONVEYOR = 2;

    public const int rLOADTAG_UPLOAD_ORDER = 4;

    public const int rORDERS_EXPORT_FLAG_BAAN_PROD_COMPLETED = 8;

    public const int rORDERS_EXPORT_PECOM_UPLOADED = 16;

    public const int rORDERS_EXPORT_TARGET_SPEED_CALCULATED = 32;

    public const int rORDERS_EXPORT_PROJECTED_SPEED_CALCULATED = 64;

    public const int rORDERS_EXPORT_FLAG_SHEETBOARDPO_EDI = 128;

    public const int rLOADTAG_UPLOAD_CORRUGATOR_SETUP = 256;

    public const int rORDERS_EXPORT_FLAG_SENDTOGP = 256;

    public const int rORDERS_EXPORT_FLAG_512 = 512;

    public const int rORDERS_EXPORT_FLAG_1024 = 1024;

    public const int rORDERS_EXPORT_FLAG_2048 = 2048;

    public const int rORDERS_EXPORT_FLAG_4096 = 4096;

    public const int REORDER_FREQUENCY_WEEKLY = 1;

    public const int REORDER_FREQUENCY_FORTNIGHTLY = 2;

    public const int REORDER_FREQUENCY_BIWEEKLY = 3;

    public const int REORDER_FREQUENCY_MONTHLY = 4;

    public const int REPORT_NAMING_CORPORATE_NUMBER_CHARACTERS = 5;

    public const int REPORT_NAMING_NUMBER_OF_REPORT_IDENTIFICATION_CHARACTERS = 7;

    public const int REPORT_NAMING_MINIMUM_CHARACTERS = 11;

    public const string REPORT_EXTENSION = "*.rpt";

    public const string REPORT_SAMPLE_FILE_EXTENSION = ".pdf";

    public const int ScheduledFlag_Unscheduled = 0;

    public const int ScheduledFlag_Partialled = 10;

    public const int ScheduledFlag_Remake = 15;

    public const int ScheduledFlag_Scheduled = 20;

    public const string SCORE_CODE_NOT_ASSIGNED = "";

    public const int SCORE_DEFAULT_SCORE_SCORELINK_VALUE = -1;

    public const int SCORE_GAP_SHALLOW = -1;

    public const int SCORE_GAP_NORMAL = 0;

    public const int SCORE_GAP_DEEP = 1;

    public const double SCORE_GAP_DEFAULT_FLUTE_NOT_SPECIFIED = 0.00368;

    public const int SCORE_LINK_NOT_ASSIGNED = -100;

    public const string SCORE_POLARITY_CHR_UNASSIGNED = "?";

    public const string SCORE_POLARITY_CHR_NEGATIVE = "-";

    public const string SCORE_POLARITY_CHR_NONE = "0";

    public const string SCORE_POLARITY_CHR_POSITIVE = "+";

    public const int SCORE_POLARITY_INT_NEGATIVE = -1;

    public const int SCORE_POLARITY_INT_NONE = 0;

    public const int SCORE_POLARITY_INT_POSITIVE = 1;

    public const int SCORE_SLITTER_SCORE_LINK = -2;

    public const int SERVICES_PERIOD_CONTINUOUS = 0;

    public const int SERVICES_PERIOD_NA = -1;

    public const int SERVICES_PERIOD_MANUAL = -2;

    public const int SPCOPER_DEFAULT_ALT_ROUTE_NUMBER = 0;

    public const int SPCOPER_DEFAULT_STACK_COUNT = 0;

    public const int SPCOPER_DEFAULT_RUNNING_RATE = 10;

    public const int SPCOPER_CORRUGATED_OPERATION_NO = 10;

    public const int SPEC_DEFAULT_MAX_OVER = 105;

    public const int SPEC_DEFAULT_MIN_UNDER = 104;

    public const int SPEC_DEFAULT_PREF_OVER = 100;

    public const int SPEC_DEFAULT_CUST_WASTE = 0;

    public const int SPEC_DEFAULT_PROJ_WASTE = 0;

    public const int SPEC_DEFAULT_MIN_LINEAL = 0;

    public const int SPEC_DEFAULT_TRIM_PRIORITY = 0;

    public const int SPEC_DEFAULT_NUMBER_UP_WIDTH = 1;

    public const int SPEC_DEFAULT_NUMBER_UP_LENGTH = 1;

    public const int SPEC_DEFAULT_NUMBER_OUT = 1;

    public const int SPEC_DEFAULT_MIN_OUT = 1;

    public const int SPEC_DEFAULT_MAX_OUT = 1;

    public const int SPEC_DEFAULT_PART_FACTOR = 1;

    public const int SPEC_DEFAULT_MAX_SETUPS = 1;

    public const int SPEC_PRIMARY_ROUTING_NO = 0;

    public const int SPEC_NO_AREALINK_DEFINED = -1;

    public const int SPLIT_CONTROL_NO_PREFERENCE = 0;

    public const int SPLIT_CONTROL_ONE_WIDTH = 2;

    public const int SPLIT_CONTROL_ONE_SETUP = 4;

    public const int SPLIT_CONTROL_ONE_WIDTH_SAME_OUT = 3;

    public const int SPLIT_CONTROL_TWO_WIDTHS = -2;

    public const int SPLIT_CONTROL_THREE_WIDTHS = -3;

    public const int SPLIT_CONTROL_FOUR_WIDTHS = -4;

    public const int SPLIT_CONTROL_FIVE_WIDTHS = -5;

    public const int SPCROUT_DEFAULT_STAGE_NUMBER = 1;

    public const int SPCSCOR_DEFAULT_SCORE_OFFSET = 0;

    public const int SPCSCOR_DEFAULT_PRC_CODE_LINK = 1;

    public const int SPCSCOR_DIMENSIONS_DOWNLOADED_16ths_INCHES = 1;

    public const int SPCSCOR_NO_OPERATION_INDEX_DEFINED = 1;

    public const int SPCSCOR_NO_ALT_ROUTE_NUMBER_DEFINED = 1;

    public const int SPCSCOR_NO_SPEC_OP_LINK_DEFINED = 1;

    public const int SPCSCOR_NO_SEQ_NUMBER_DEFINED = 1;

    public const int SPCSCOR_ONE_SCORE_IN_LIST = 1;

    public const int SPCPRNT_NO_COLOR_INDEX_DEFINED = 1;

    public const int SPCSTCK_STACKSPERPALLET_DEFAULT_VALUE = 1;

    public const int STOCKQTY_TYPE_MANUAL = 1;

    public const int STOCKQTY_TYPE_IMPORTED = 0;

    public const int TRAKSTAT_INSERTED = 0;

    public const int TRAKSTAT_NEW = 10;

    public const int TRAKSTAT_UNSCHEDULED = 20;

    public const int TRAKSTAT_IN_TRIM_GROUP = 25;

    public const int TRAKSTAT_COMBINED = 30;

    public const int TRAKSTAT_CORRUGATING = 40;

    public const int TRAKSTAT_CORRUGATED = 50;

    public const int TRAKSTAT_PRODUCING = 60;

    public const int TRAKSTAT_COMPLETED = 70;

    public const int TRAKSTAT_PARTIALLED = 80;

    public const int TRAKSTAT_CANCELLED = 253;

    public const int TRAKSTAT_ARCHIVED = 254;

    public const int TRAKSTAT_INSERTEDWITHERRORS = 255;

    public const int TRAKSTAT_DUMMY_SHIPPED = 90;

    public const int TRAKSTAT_DUMMY_INVOICED = 100;

    public const int TRAKSTAT_DUMMY_NEVER = 1;

    public const int TRANSPORTMODE_RAIL = 1;

    public const int TRANSPORTMODE_SHIP = 2;

    public const int TRANSPORTMODE_TRUCK = 3;

    public const int TRANSPORTMODE_RAILTRUCK = 4;

    public const int TRANSPORTMODE_PIGGYBACK = 5;

    public const int TRANSPORTMODE_TRIPLECROWN = 6;

    public const int TRX_CAT_System = 1000;

    public const int TRX_CAT_ScheduleUpdate = 2000;

    public const int TRX_CAT_Bridge = 3000;

    public const int TRX_CAT_FaultTolerance = 4000;

    public const int TRX_CAT_LinkStatus = 5000;

    public const int TRX_CAT_ObjectUpdate = 6000;

    public const int TRX_CAT_StatusChange = 7000;

    public const int TRX_CAT_CompositeObject = 8000;

    public const int TRX_CAT_PrintRequestTransactions = 9000;

    public const int TRX_CAT_WetendControllerTransactions = 10000;

    public const int TRX_SystemShutdown = 100;

    public const int TRX_SystemReset = 101;

    public const int TRX_CancelShutdown = 102;

    public const int TRX_CancelReset = 103;

    public const int TRX_SystemTimeCheck = 104;

    public const int TRX_SystemShutdownImminent = 105;

    public const int TRX_TransactionResponse = 106;

    public const int TRX_WorkstationMessage = 107;

    public const int TRX_ScheduleModified = 200;

    public const int TRX_MachineLineupModified = 201;

    public const int TRX_ScheduleExported = 202;

    public const int TRX_LineupItemAdded = 203;

    public const int TRX_LineupItemMoved = 204;

    public const int TRX_LineupItemDeleted = 205;

    public const int TRX_MachineShiftsModified = 206;

    public const int TRX_AreaShiftChange = 207;

    public const int TRX_AreaShiftChangePostpone = 208;

    public const int TRX_LineupItemSplit = 209;

    public const int TRX_AreaShiftUpcomingShiftChange = 210;

    public const int TRX_AreaShiftNoShiftDefined = 211;

    public const int TRX_UnScheduledLineupItemMoved = 212;

    public const int TRX_PlantFloorLoadTagPrinted = 213;

    public const int TRX_AreaShiftChangeBringForward = 214;

    public const int TRX_LineupItemIDModified = 215;

    public const int TRX_StackerDischarge = 217;

    public const int TRX_LineupEstimatedTimesAvailable = 218;

    public const int TRX_LoadAdded = 250;

    public const int TRX_LoadModified = 251;

    public const int TRX_LoadReassigned = 252;

    public const int TRX_LoadMoved = 253;

    public const int TRX_LoadConfirmed = 254;

    public const int TRX_OrderInstantiated = 300;

    public const int TRX_OrderModified = 302;

    public const int TRX_OrderDeleted = 301;

    public const int TRX_OrderInstantiatedComplete = 303;

    public const int TRX_OrderHoldStatus = 304;

    public const int TRX_InkColorsAdded = 305;

    public const int TRX_ORDERSTATUS_CHANGED_AND_CHANGE_HAS_TO_BE_REPORTED_TO_HOST_SYSTEM = 306;

    public const int TRX_OrderBoardTransfer = 307;

    public const int TRX_BeginFaultTolerant = 400;

    public const int TRX_EnableLink = 500;

    public const int TRX_DisableLink = 501;

    public const int TRX_LinkEnabled = 502;

    public const int TRX_LinkDisabled = 503;

    public const int TRX_RequestLinkStatus = 504;

    public const int TRX_LinkNotInUse = 505;

    public const int TRX_LinkPending = 506;

    public const int TRX_LinkRetryMode = 507;

    public const int TRX_ActiveMoveRequest = 520;

    public const int TRX_ActiveMoveSuccessful = 521;

    public const int TRX_ActiveMoveFailed = 522;

    public const int TRX_ActiveMoveMessage = 523;

    public const int TRX_DriverError = 530;

    public const int TRX_SystemError = 531;

    public const int TRX_ObjectAdded = 600;

    public const int TRX_ObjectModified = 601;

    public const int TRX_ObjectDeleted = 602;

    public const int TRX_ChangeOrderStatus = 700;

    public const int TRX_ChangeLUStatus = 701;

    public const int TRX_ChangeLUItemState = 702;

    public const int TRX_ChangeMachineStatus = 703;

    public const int TRX_NewMachineStatusAvailable = 704;

    public const int TRX_ASN_StatusChange = 705;

    public const int TRX_ProductionSegmentSplit = 706;

    public const int TRX_CompositeObjectAdded = 800;

    public const int TRX_CompositeObjectModified = 801;

    public const int TRX_CompositeObjectDeleted = 802;

    public const int TRX_CompositeObjectRead = 803;

    public const int TRX_RequestInterLinkReportPrinting = 900;

    public const int TRX_RequestCorrugatorScheduleExport = 901;

    public const int TRX_RequestSimpleRollstockImport = 902;

    public const int TRX_RequestTrimGroup = 903;

    public const int TRX_RollstandUsageAvailable = 1000;

    public const int TRX_CorrGradeScoreInstantiated = 1100;

    public const int TRX_CorrGradeScoreModified = 1101;

    public const int TRX_CorrGradeScoreDeleted = 1102;

    public const int TRX_Table_Alert = 1;

    public const int UnitLocation_Corrugator = 10;

    public const int UnitLocation_InTransit = 15;

    public const int UnitLocation_Strapper = 20;

    public const int UnitLocation_Bay = 30;

    public const int UnitLocation_Storage = 35;

    public const int UnitLocation_StorageQuarantine = 36;

    public const int UnitLocation_StorageFG = 37;

    public const int UnitLocation_Shipped = 40;

    public const int UnitLocation_Waste = 50;

    public const int UnitLocation_History = 60;

    public const int UnitLocation_ConsumedAtConverting = 70;

    public const int UnitLocation_AvailableAtConverting = 75;

    public const int UnitLocation_WIPAtConverting = 77;

    public const int UnitLocation_ProducedAtConverting = 80;

    public const int UnitLocation_ConsignmentWarehouse = 90;

    public const int UnitLocation_Reconciliation = 100;

    public const int USERS_FLAG_DELETEDUSER = -100;

    public const int WASTE_CATEGORY_PRE_SETUP = 1;

    public const int WASTE_CATEGORY_SETUP = 2;

    public const int WASTE_CATEGORY_RUN = 3;

    public const string WASTE_CATEGORY_PRE_SETUP_DEFAULT_CODE = "DFPR";

    public const string WASTE_CATEGORY_SETUP_DEFAULT_CODE = "DFS";

    public const string WASTE_CATEGORY_RUN_DEFAULT_CODE = "DFR";

    public const int WIDTHCONVERSION_TYPE_VALUECONVERSION = 0;

    public const int WIDTHCONVERSION_TYPE_RANGECONVERSION = 1;

    public const int WIDTHCONVERSION_TYPE_ADJUSTMENT = 2;

    public const int WETEND_STATION_SINGLEFACER = 0;

    public const int WETEND_STATION_DOUBLEBACKER = 1;

    public const int SCANTYPE_FULL_ROLLS = 0;

    public const int SCANTYPE_BUTT_ROLLS = 1;

    public const int SCANTYPE_ANY_ROLLS = 2;

    public const int SCANTYPE_OTHER = 3;

    public const int SCANTYPE_COUNT = 4;

    public const int PBSOPERATION_BUY_BOARD = 20;

    public const int PBSOPERATION_SHIP = 170;

    public const int PBSOrderNotSpecified = 0;

    public const int PBSOrderTypeManufacturing = 1;

    public const int PBSOrderTypeDelivery = 2;

    public const int PBSOrderTypeManufacturingAndDelivery = 3;

    public const int PBSOrderTypeConsignment = 4;

    public const int LIMIT_TYPE_SHEET_LENGTH = 1;

    public const int LIMIT_TYPE_SHEET_WIDTH = 2;

    public const int LIMIT_TYPE_NUM_OF_SCORES = 20;

    public const int LIMIT_TYPE_DISTANCE_BETWEEN_SCORES = 21;

    public const int LIMIT_TYPE_SCORE_TYPE = 22;

    public const int LIMIT_TYPE_TEAR_TAPES = 30;

    public const int LIMIT_TYPE_TYPE_OF_COATING = 40;

    public const int LIMIT_TYPE_TOOL_TYPE_USED = 50;

    public const int LIMIT_TYPE_FLUTE = 60;

    public const int LIMIT_TYPE_NUMBER_OUT = 70;

    public const int LIMIT_TYPE_NUMBER_IN = 71;

    public const int LIMIT_TYPE_NUMBER_UP = 72;

    public const int LIMIT_TYPE_NUM_OF_COLORS = 80;

    public const int LIMIT_TYPE_COLOR_SHADE = 81;

    public const int LIMIT_TYPE_COLOR_MAINTENANCE = 82;

    public const int LIMIT_TYPE_NUM_OF_SPECIAL_COLORS = 83;

    public const int LIMIT_TYPE_TYPE_OF_PRINT = 84;

    public const int LIMIT_TYPE_INFOLD_SHEET_LENGTH = 90;

    public const int LIMIT_TYPE_INFOLD_SHEET_WIDTH = 91;

    public const int LIMIT_TYPE_BODY_DEPTH = 92;

    public const int LIMIT_TYPE_FLAP_LENGTH = 93;

    public const int LIMIT_TYPE_BODY_WIDTH = 94;

    public const int LIMIT_TYPE_ITEM_WIDTH = 95;

    public const int LIMIT_TYPE_ITEM_LENGTH = 96;

    public const int LIMIT_TYPE_ITEM_HEIGHT = 97;

    public const int LIMIT_TYPE_TAB_WIDTH = 98;

    public const int LIMIT_TYPE_TAB_LENGTH = 99;

    public const int LIMIT_TYPE_PANEL_TYPE = 110;

    public const int LIMIT_TYPE_PANEL_SIZE = 111;

    public const int LIMIT_TYPE_BUNDLE_COUNT = 120;

    public const int LIMIT_TYPE_ITEMS_PER_BUNDLE = 121;

    public const int LIMIT_TYPE_BUNDLE_PER_TIER = 122;

    public const int LIMIT_TYPE_TIERS_PER_LAYER = 123;

    public const int LIMIT_TYPE_LAYERS_PER_UNIT = 124;

    public const int LIMIT_TYPE_PALLET_TYPE = 125;

    public const int LIMIT_TYPE_STACK_HEIGHT = 126;

    public const int LIMIT_TYPE_TYPE_OF_FOLD = 140;

    public const int LIMIT_TYPE_GLUE_TAB = 150;

    public const int LIMIT_TYPE_SLOT = 160;

    public const int LIMIT_TYPE_JOINT_TYPE = 170;

    public const int MACHINE_COST_DIRECT = 1;

    public const int MACHINE_COST_INDIRECT = 2;

    public const int MACHINE_COST_SUPPORT = 3;

    public const int MACHINE_COST_INDIRECT_SUPPORT = 4;

    public const int ORDER_DEFAULT_ORDERLINK_FOR_ASN_UNITS_HAVE_INVALID_ORDER = -5;

    public const int RULE_VERB_MATCH_PREVIOUS = 1;

    public const int RULE_VERB_MATCH_VALUE = 2;

    public const int RULE_VERB_MATCH_PPO = 3;

    public const int RULE_VERB_NOT_MATCH_REVIOUS = 4;

    public const int RULE_VERB_NOT_MATCH_VALUE = 5;

    public const int RULE_VERB_NOT_MATCH_PPO = 6;

    public const int RULE_VERB_GREATEST = 7;

    public const int RULE_VERB_GREATER_PREVIOUS = 8;

    public const int RULE_VERB_GREATER_PPO = 9;

    public const int RULE_VERB_GREATER_VALUE = 10;

    public const int RULE_VERB_LEAST = 11;

    public const int RULE_VERB_LESS_PREVIOUS = 12;

    public const int RULE_VERB_LESS_PPO = 13;

    public const int RULE_VERB_LESS_VALUE = 14;

    public const int RULE_VERB_HAS = 15;

    public const int RULE_VERB_DARKEST = 16;

    public const int RULE_VERB_DARKER_PREVIOUS = 17;

    public const int RULE_VERB_DARKER_PPO = 18;

    public const int RULE_VERB_LIGHTEST = 19;

    public const int RULE_VERB_LIGHTER_PREVIOUS = 20;

    public const int RULE_VERB_LIGHTER_PPO = 21;

    public const int RULE_VERB_CLOSEST_PREVIOUS = 22;

    public const int RULE_VERB_CLOSEST_PPO = 23;

    public const int RULE_VERB_CLOSEST_VALUE = 24;

    public const int SCHEDUL_EXPORT_TYPE_COMMITTED_ONLY = 0;

    public const int SCHEDUL_EXPORT_TYPE_COMMITTED_AND_ALL_THEIR_ROUTINGS = 1;

    public const int SCHEDUL_EXPORT_TYPE_ALL_OPERATIONS = 2;
}