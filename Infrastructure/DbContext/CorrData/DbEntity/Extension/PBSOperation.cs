namespace corr.integration.ctidb.model;

public partial class Pbsoperation
{
    public const int CustomOperationType = 0;

    public class StandardOperationTypes
    {
        public const int MAKE_BOARD = 10;
        public const int MOUNT_AND_UNWIND = 10;
        public const int SCORE_ACROSS_CORRUGATION = 11;
        public const int BUY_BOARD = 20;
        public const int APPLY_TEAR_TAPE = 30;
        public const int APPLY_COATING = 40;
        public const int DIE_CUT_SHEET = 50;
        public const int SCORE_WITH_CORRUGATION = 51;
        public const int MACHINE_STACK = 60;
        public const int PRINT = 70;
        public const int FOLD = 80;
        public const int JOINT = 85;
        public const int HOT_MELT_GLUE = 90;
        public const int HAND_STACK = 100;
        public const int BUNDLE = 101;
        public const int SLOT = 110;
        public const int SAUER_CUT = 120;
        public const int APPLY_TOOLING = 121; // similar to DIE_CUT_SHEET
        public const int GUILLOTINE = 130;
        public const int APPLY_BUNDLE_STRAPPING = 160;
        public const int SLIT = 190;
        public const int PURCHASE_PRODUCT = 200;
        public const int APPLY_LABEL = 210;
        public const int WAREHOUSE_TRANSFER = 220;
        public const int REWIND_AND_CUT = 26;
        public const int PRINT_DIGITAL = 72;
        public const int PRINT_VERSATILE = 74;
        public const int SPLIT_FORM = 500;
        public const int APPLY_BMC = 501;
    }

}
