using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("Operation")]
public class Operation
{
    [Key]
    [Column("OperationLink")]
    public int OperationLink { get; set; }

    [Column("CombinationLink")]
    public int? CombinationLink { get; set; }

    [Column("SpecLink")]
    public int SpecLink { get; set; }

    [Column("OrderLink")]
    public int OrderLink { get; set; }

    [Column("RoutingNo")]
    public Int16 RoutingNo { get; set; }

    [Column("OperationNo")]
    public int OperationNo { get; set; }

    [Column("SplitNumber")]
    public Int16 SplitNumber { get; set; }

    [Column("OPMachineLink")]
    public int OPMachineLink { get; set; }

    [Column("OPLineupItemID", TypeName = "varchar(20)")]
    public string? OPLineupItemID { get; set; }

    [Column("OPLineupIndex")]
    public int OPLineupIndex { get; set; }

    [Column("OPState")]
    public Int16 OPState { get; set; }

    [Column("OPStatus")]
    public Int16 OPStatus { get; set; }

    [Column("OPUploaded")]
    public Int16? OPUploaded { get; set; }

    [Column("OPHistoryComplete")]
    public Int16 OPHistoryComplete { get; set; }

    [Column("OPSetupStartDateTime")]
    public DateTime? OPSetupStartDateTime { get; set; }

    [Column("OPSetupStopDateTime")]
    public DateTime? OPSetupStopDateTime { get; set; }

    [Column("OPRunStartDateTime")]
    public DateTime? OPRunStartDateTime { get; set; }

    [Column("OPRunStopDateTime")]
    public DateTime? OPRunStopDateTime { get; set; }

    [Column("OPHistoryReviewed")]
    public Int16? OPHistoryReviewed { get; set; }

    [Column("OPSetupStartShiftLink")]
    public int? OPSetupStartShiftLink { get; set; }

    [Column("OPSetupStopShiftLink")]
    public int? OPSetupStopShiftLink { get; set; }

    [Column("OPRunStartShiftLink")]
    public int? OPRunStartShiftLink { get; set; }

    [Column("OPRunStopShiftLink")]
    public int? OPRunStopShiftLink { get; set; }

    [Column("OPSetupTeamLink")]
    public int? OPSetupTeamLink { get; set; }

    [Column("OPRunTeamLink")]
    public int? OPRunTeamLink { get; set; }

    [Column("OPSetupTeamSize")]
    public int? OPSetupTeamSize { get; set; }

    [Column("OPRunTeamSize")]
    public int? OPRunTeamSize { get; set; }

    [Column("CLevelIndex")]
    public Int16? CLevelIndex { get; set; }

    [Column("CPiecesGood")]
    public int? CPiecesGood { get; set; }

    [Column("CPiecesWaste")]
    public int? CPiecesWaste { get; set; }

    [Column("CPiecesProduced")]
    public int? CPiecesProduced { get; set; }

    [Column("DischargeDirection")]
    public int? DischargeDirection { get; set; }

    [Column("BundleCount")]
    public int? BundleCount { get; set; }

    [Column("StackCount")]
    public Int16? StackCount { get; set; }

    [Column("StackHeight")]
    public double? StackHeight { get; set; }

    [Column("ItemWidthOut")]
    public double? ItemWidthOut { get; set; }

    [Column("ItemLengthOut")]
    public double? ItemLengthOut { get; set; }

    [Column("NumberOut")]
    public Int16 NumberOut { get; set; }

    [Column("ShyAmount")]
    public double? ShyAmount { get; set; }

    [Column("FPiecesplannedin")]
    public int? FPiecesplannedin { get; set; }

    [Column("FPiecesavailablein")]
    public int? FPiecesavailablein { get; set; }

    [Column("FPiecesWasteout")]
    public int? FPiecesWasteout { get; set; }

    [Column("FPiecesCountedin")]
    public int? FPiecesCountedin { get; set; }

    [Column("FPiecesavailableAdjustmentin")]
    public int? FPiecesavailableAdjustmentin { get; set; }

    [Column("FPiecesCountedAdjustmentin")]
    public int? FPiecesCountedAdjustmentin { get; set; }

    [Column("FPiecesGoodout")]
    public int? FPiecesGoodout { get; set; }

    [Column("FItemWidthIn")]
    public double? FItemWidthIn { get; set; }

    [Column("FItemLengthIn")]
    public double? FItemLengthIn { get; set; }

    [Column("FNumberupLength")]
    public Int16? FNumberupLength { get; set; }

    [Column("FNumberupWidth")]
    public Int16? FNumberupWidth { get; set; }

    [Column("FDelayMin")]
    public int? FDelayMin { get; set; }

    [Column("FDelayMax")]
    public int? FDelayMax { get; set; }

    [Column("FNumberin")]
    public Int16? FNumberin { get; set; }

    [Column("FCuttingDieID", TypeName = "varchar(35)")]
    public string? FCuttingDieID { get; set; }

    [Column("FProjectedRunningRate")]
    public int? FProjectedRunningRate { get; set; }

    [Column("FProjectedSetupDuration")]
    public int? FProjectedSetupDuration { get; set; }

    [Column("FSetupCodes", TypeName = "varchar(121)")]
    public string FSetupCodes { get; set; }

    [Column("FColors1", TypeName = "varchar(25)")]
    public string? FColors1 { get; set; }

    [Column("FColors2", TypeName = "varchar(25)")]
    public string? FColors2 { get; set; }

    [Column("FColors3", TypeName = "varchar(25)")]
    public string? FColors3 { get; set; }

    [Column("FColors4", TypeName = "varchar(25)")]
    public string? FColors4 { get; set; }

    [Column("FColors5", TypeName = "varchar(25)")]
    public string? FColors5 { get; set; }

    [Column("FColors6", TypeName = "varchar(25)")]
    public string? FColors6 { get; set; }

    [Column("FColors7", TypeName = "varchar(25)")]
    public string? FColors7 { get; set; }

    [Column("FColors8", TypeName = "varchar(25)")]
    public string? FColors8 { get; set; }

    [Column("FPrintingDieID1", TypeName = "varchar(35)")]
    public string? FPrintingDieID1 { get; set; }

    [Column("FPrintingDieID2", TypeName = "varchar(35)")]
    public string? FPrintingDieID2 { get; set; }

    [Column("FPrintingDieID3", TypeName = "varchar(35)")]
    public string? FPrintingDieID3 { get; set; }

    [Column("FPrintingDieID4", TypeName = "varchar(35)")]
    public string? FPrintingDieID4 { get; set; }

    [Column("FPrintingDieID5", TypeName = "varchar(35)")]
    public string? FPrintingDieID5 { get; set; }

    [Column("FPrintingDieID6", TypeName = "varchar(35)")]
    public string? FPrintingDieID6 { get; set; }

    [Column("FPrintingDieID7", TypeName = "varchar(35)")]
    public string? FPrintingDieID7 { get; set; }

    [Column("FPrintingDieID8", TypeName = "varchar(35)")]
    public string? FPrintingDieID8 { get; set; }

    [Column("FDelayPost")]
    public int? FDelayPost { get; set; }

    [Column("OPWarningFlag")]
    public Int16? OPWarningFlag { get; set; }

    [Column("OPErrorFlag")]
    public Int16? OPErrorFlag { get; set; }

    [Column("ManufacturingInstructions")]
    public string? ManufacturingInstructions { get; set; }

    [Column("CPartialComplete", TypeName = "varchar(1)")]
    public string? CPartialComplete { get; set; }

    [Column("SetupSplitNumber")]
    public int? SetupSplitNumber { get; set; }

    [Column("ToolingStatus")]
    public int? ToolingStatus { get; set; }

    [Column("ToolAvailabilityStatus")]
    public int? ToolAvailabilityStatus { get; set; }

    [Column("ActualCrewSize")]
    public int? ActualCrewSize { get; set; }

    [Column("UpgradeReason", TypeName = "varchar(35)")]
    public string? UpgradeReason { get; set; }

    [Column("WarehouseReceiptOrderID", TypeName = "varchar(35)")]
    public string? WarehouseReceiptOrderID { get; set; }

    [Column("ActualCrewID", TypeName = "varchar(35)")]
    public string? ActualCrewID { get; set; }

    [Column("QtyTransferedOut")]
    public int? QtyTransferedOut { get; set; }

    [Column("QtyTransferedIn")]
    public int? QtyTransferedIn { get; set; }

    [Column("TransferedSourceOperationLink")]
    public int? TransferedSourceOperationLink { get; set; }

    [Column("FPiecesPreWaste")]
    public int? FPiecesPreWaste { get; set; }

    [Column("ArchiveFlag")]
    public int? ArchiveFlag { get; set; }

    [Column("DeletedFlag")]
    public int? DeletedFlag { get; set; }

    [Column("CrewLink")]
    public int? CrewLink { get; set; }

    [Column("ReservePeriodStartDateTime")]
    public DateTime? ReservePeriodStartDateTime { get; set; }

    [Column("ReservePeriodendDateTime")]
    public DateTime? ReservePeriodendDateTime { get; set; }

    [Column("FPiecesInFromStock")]
    public int? FPiecesInFromStock { get; set; }

    [Column("FPiecesGoodToStock")]
    public int? FPiecesGoodToStock { get; set; }

    [Column("CUpgradeReasonLink")]
    public int? CUpgradeReasonLink { get; set; }

    [Column("CUpgradeNotes", TypeName = "varchar(255)")]
    public string? CUpgradeNotes { get; set; }

    [Column("CPaperCostPerAreaAsRun")]
    public double? CPaperCostPerAreaAsRun { get; set; }

    [Column("CAddonCostPerAreaAsRun")]
    public double? CAddonCostPerAreaAsRun { get; set; }

    [Column("CLaborCostPerAreaAsRun")]
    public double? CLaborCostPerAreaAsRun { get; set; }

    [Column("ProjectedRunDuration")]
    public double? ProjectedRunDuration { get; set; }

    [Column("TargetSetupDuration")]
    public int? TargetSetupDuration { get; set; }

    [Column("EstimatedStartDateTime")]
    public int? EstimatedStartDateTime { get; set; }

    [Column("EstimatedEndDateTime")]
    public int? EstimatedEndDateTime { get; set; }

    [Column("OriginalOperationNo")]
    public int? OriginalOperationNo { get; set; }

    [Column("CActualLevelIndex")]
    public int? CActualLevelIndex { get; set; }

    [Column("OriginalWorkCenterID", TypeName = "varchar(255)")]
    public string? OriginalWorkCenterID { get; set; }

    [Column("SupplierCertificationCodes", TypeName = "varchar(255)")]
    public string? SupplierCertificationCodes { get; set; }

    [Column("CuttingDieID2", TypeName = "varchar(255)")]
    public string? CuttingDieID2 { get; set; }

    [Column("ProjectedRunningRateDownloaded", TypeName = "varchar(255)")]
    public string? ProjectedRunningRateDownloaded { get; set; }

    [Column("ProjectedSetupDurationDownloaded", TypeName = "varchar(255)")]
    public string? ProjectedSetupDurationDownloaded { get; set; }

    [Column("TargetRunRate")]
    public double? TargetRunRate { get; set; }

    [Column("StepNo")]
    public double? StepNo { get; set; }

    [Column("SetupPercent")]
    public double? SetupPercent { get; set; }

    [Column("RotatedFlag")]
    public double? RotatedFlag { get; set; }

    [Column("UnitCost")]
    public double? UnitCost { get; set; }

    [Column("SupplierLink")]
    public int? SupplierLink { get; set; }

    [Column("ReceiptUOM", TypeName = "varchar(100)")]
    public string? ReceiptUOM { get; set; }

    [Column("ReceiptID", TypeName = "varchar(100)")]
    public string? ReceiptID { get; set; }

    [Column("DemonstratedCapacitySetupDuration")]
    public double? DemonstratedCapacitySetupDuration { get; set; }

    [Column("DemonstratedCapacityRunDuration")]
    public double? DemonstratedCapacityRunDuration { get; set; }

    [Column("ReceiptInvoiceDate")]
    public DateTime? ReceiptInvoiceDate { get; set; }

    [Column("ReceiptDueDate")]
    public DateTime? ReceiptDueDate { get; set; }

    [Column("PickListDate")]
    public DateTime? PickListDate { get; set; }

    [Column("SupplierPODate")]
    public DateTime? SupplierPODate { get; set; }

    [Column("POApprovedDate")]
    public DateTime? POApprovedDate { get; set; }

    [Column("IsDropShipComplete")]
    public int? IsDropShipComplete { get; set; }

    [Column("MachineLinkUsedForTarget")]
    public double? MachineLinkUsedForTarget { get; set; }

    [Column("GoodPiecesAtCompletion")]
    public int? GoodPiecesAtCompletion { get; set; }

    [Column("WastePiecesAtCompletion")]
    public int? WastePiecesAtCompletion { get; set; }

    [Column("WastePiecesFromStacker")]
    public int? WastePiecesFromStacker { get; set; }

    [Column("ExcludeFromHistoryCalculationFlag")]
    public int? ExcludeFromHistoryCalculationFlag { get; set; }

    [Column("PartialReceipt")]
    public int? PartialReceipt { get; set; }

    [Column("PickListID")]
    public string? PickListID { get; set; }

    [Column("ConveyorLineNumber")]
    public string? ConveyorLineNumber { get; set; }

    [Column("HeaderNotes")]
    public string? HeaderNotes { get; set; }

    [Column("SupplierDueDate")]
    public DateTime? SupplierDueDate { get; set; }

    [Column("SuspendedJobID")]
    public string? SuspendedJobID { get; set; }

    [Column("DesiredScheduleBinDateTime")]
    public DateTime? DesiredScheduleBinDateTime { get; set; }

    [Column("ScheduleProperties")]
    public string? ScheduleProperties { get; set; }

    [Column("SheetBoardPOCreatedBy")]
    public string? SheetBoardPOCreatedBy { get; set; }

    [Column("TransportModeLink")]
    public int? TransportModeLink { get; set; }

    [Column("HostOperationID", TypeName = "varchar(255)")]
    public string? HostOperationID { get; set; }

    [Column("LotID", TypeName = "varchar(255)")]
    public string? LotID { get; set; }

    [Column("SupplierPO", TypeName = "varchar(255)")]
    public string? SupplierPO { get; set; }

    [Column("DataDT2301")]
    public DateTime? DataDT2301 { get; set; }

    [Column("DataDT2302")]
    public DateTime? DataDT2302 { get; set; }

    [Column("DataDT2303")]
    public DateTime? DataDT2303 { get; set; }

    [Column("DataDT2304")]
    public DateTime? DataDT2304 { get; set; }

    [Column("DataDT2305")]
    public DateTime? DataDT2305 { get; set; }

    [Column("DataFloat2301")]
    public Double? DataFloat2301 { get; set; }

    [Column("DataFloat2302")]
    public Double? DataFloat2302 { get; set; }

    [Column("DataFloat2303")]
    public Double? DataFloat2303 { get; set; }

    [Column("DataFloat2304")]
    public Double? DataFloat2304 { get; set; }

    [Column("DataFloat2305")]
    public Double? DataFloat2305 { get; set; }

    [Column("DataInt2301")]
    public int? DataInt2301 { get; set; }

    [Column("DataInt2302")]
    public int? DataInt2302 { get; set; }

    [Column("DataInt2303")]
    public int? DataInt2303 { get; set; }

    [Column("DataInt2304")]
    public int? DataInt2304 { get; set; }

    [Column("DataInt2305")]
    public int? DataInt2305 { get; set; }

    [Column("DataStr2301")]
    public string? DataStr2301 { get; set; }

    [Column("DataStr2302")]
    public string? DataStr2302 { get; set; }

    [Column("DataStr2303")]
    public string? DataStr2303 { get; set; }

    [Column("DataStr2304")]
    public string? DataStr2304 { get; set; }

    [Column("DataStr2305")]
    public string? DataStr2305 { get; set; }

    [Column("DataStr2315")]
    public string? DataStr2315 { get; set; }                      
    
    public Machine? Machine { get; set; }  

}
