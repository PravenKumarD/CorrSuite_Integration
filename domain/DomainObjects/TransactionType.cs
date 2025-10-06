namespace corr.integration.domain;

public class TransactionType
{
    public static readonly string PAPER_GRADE_INFO = "APPRGD  ";
    public static readonly string DELETE_ORDER = "DELO";
    public static readonly string CANCEL_ORDER = "CANO";
    public static readonly string HOLD_ORDER = "HLDO";
    public static readonly string RELEASE_HOLD_ORDER = "RELO";
    public static readonly string CONFIRM_SHEET_BOARD_PURCHASE = "CSBP";
    public static readonly string SHEETBOARD_RECEIVED = "SBRCVD";
    public static readonly string SET_PARENT_ORDER_ID = "SPOID";
    public static readonly string ADD_ORDER = "AORS";
    public static readonly string CHANGE_ORDER_WITH_SPEC = "CORS";
    public static readonly string CHANGE_ORDER_SPLIT = "SPOID";
    public static readonly string ASSEMBLY_ORDER = "ASMORD";
    public static readonly string COMPLETE_ORDER = "CMPORD";
    public static readonly string CREATE_INK_COLOR_DEF = "AICD";
    public static readonly string ADD_BOARDGRADE = "AGRD";
    public static readonly string DELETE_BOARDGRADE = "DGRD";
    public static readonly string DELETE_INK_COLOR_DEF = "DICD";

    public static readonly string CREATE_BOARDGRADE = "Create";
    public static readonly string DELETE_BOARDGRADE_ = "Delete";
    public static readonly string CREATE_INK = "Create";
    public static readonly string DELETE_INK = "Delete";
    public static readonly string CREATE_PO = "Create";
    public static readonly string UPDATE_PO = "Update";
    public static readonly string DELETE = "Delete";
    public static readonly string HOLD = "Hold";
    public static readonly string RELEASE = "Release";
    public static readonly string CANCEL = "Cancel";
    public static readonly string SPLIT = "Split";
    public static readonly string ASSEMBLE = "Assemble";
    public static readonly string PURCHASESHEETS = "PurchaseSheets";
    public static readonly string RECEIVESHEETS = "ReceiveSheets";
    
    public const string Accepted = "ACCEPTED";
    public const string Rejected = "REJECTED";
}
