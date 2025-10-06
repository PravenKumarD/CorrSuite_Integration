using corr.integration.common;
using EFI.COM.OAGIS.V4;

namespace corr.integration.domain;

public class MachineTransactionDto: IPlantEntity 
{
    public System.String MachineID { get; set; }
    public System.Double GrossCount { get; set; }
    public System.DateTime StartDateTime { get; set; }
    public System.DateTime EndDateTime { get; set; }
    public System.String OpCode { get; set; }
    public System.String NotesInformation { get; set; }
    public System.String OperationLink { get; set; }
    public System.Int32 MachineStatus { get; set; }
    public System.String OrderID { get; set; }
    public System.String PartID { get; set; }
    public System.Int32 SplitNumber { get; set; }
    public System.Int32 OPSplitNumber { get; set; }  
    public System.String OperationID { get; set; }
    public System.Double NetCount { get; set; }
    public System.String EmployeeId { get; set; }
    public System.String ShiftId { get; set; }
    public System.Double GrossCounter { get; set; }
    public System.Double Speed { get; set; }
    public System.String JobId { get; set; }
    public System.String TaskId { get; set; }
    public System.String Description { get; set; }
    public string SuspendedJobID { get; set; }
    public string ControlerOrderId { get; set; }
    public int OrderSplitNumber { get; set; }
    public int OperationNo { get; set; }
    public int OperationSplitNo { get; set; }
    public int OrderLink { get; set; }
    public int TotalDowntimeInSecond { get; }
    public bool IsStartDownTime { get; }
    public bool IsCompleteDownTime { get; }
    public string StopReasonLinkCombination { get; }
    public int NetCounter => (_machineDetails?.Count > 0) ? (int)(_machineDetails.FirstOrDefault()?.netCounter ?? 0) : 0;
    public int DmiCategory { get; }
    public bool IsCommandInProcess { get; }
    public bool IsSwappedJob { get; set; } = false;
    public long MachineSummaryId => (_machineSummaries?.Count > 0) ? (_machineSummaries.FirstOrDefault()?.machineSummaryId ?? 0) : 0;
    public bool InProcess => (_machineSummaries.Count > 0) ? (_machineSummaries.FirstOrDefault()?.inProcess ?? false): false;
    public bool IsStopSuspend { get; }
    public bool IsStopFrozen { get; }
    public bool HasSwapEvent { get; }
    public bool IsMachineEndShiftCommand { get; }
    public DateTime? MachineEndShiftDateTime { get; set; }
    public bool IsStopCompleted { get; }
    public bool IsStopCompletedOverrun { get; }
    public bool IsStopCompletedWhenMachineDown { get; }
    public bool IsStopCompletedWhenJobInSetup { get; }
    public bool IsStopRegular { get; }
    public List<MachineSummaryTypeEFI> MachineSummaries => _machineSummaries;
    public List<MachineDetailTypeEFI> MachineDetails => _machineDetails;
    public List<MachineEventTypeEFI> MachineEvents => _machineEvents;
    public List<MachineWaste> MachineWastes => getMachineWastes();
    public List<MachineEvent> MachineWasteEvents => getMachineEvents();
    List<MachineSummaryTypeEFI> _machineSummaries;
    List<MachineDetailTypeEFI> _machineDetails;
    List<MachineEventTypeEFI> _machineEvents;
    List<MachineWasteTypeEFI> _machineWastes;
    public ProcessMachineTransactionCommandTypeEFI CurrentCommand => _bodType;
    ProcessMachineTransactionCommandTypeEFI _bodType;
    public ProcessMachineTransactionCommandTypeEFI ProcessMachineTransactionCommand => _bodType;
    public int RunWaste { get; set; }   
    public int SetupWaste { get; set; }  
    public string WasteComments { get; set; } = string.Empty;
    public bool IsWasteAvailableInRequest { get; set; }
    public int MSGrossCounter { get; set; }
    public MachineTransactionDto(ProcessMachineTransactionCommandTypeEFI pmtCommand)
    {
        _bodType = pmtCommand;

        _machineSummaries = (from mt in _bodType.DataArea.MachineTransactionCommand
                            let machineSummary = mt.MachineSummary != null ? mt.MachineSummary.ToList() : new List<MachineSummaryTypeEFI>()
                            from ms in mt.MachineSummary
                            select ms).ToList();

        _machineDetails = (from ms in _machineSummaries
                        let machineDetails = ms.MachineDetail != null ? ms.MachineDetail.ToList() : new List<MachineDetailTypeEFI>()
                        from md in machineDetails
                        select md).ToList();



        _machineEvents = (from ms in _machineSummaries
                        let machineEvents = ms.MachineEvent != null ? ms.MachineEvent.ToList() : new List<MachineEventTypeEFI>()
                        from me in machineEvents
                        select me).ToList();


        _machineWastes = _machineSummaries.Count == 0 ? new List<MachineWasteTypeEFI>() :  (from ms in _machineSummaries 
                                                                                            let machineDetails = ms.MachineDetail != null ? ms.MachineDetail.ToList() : new List<MachineDetailTypeEFI>() 
                                                                                            from md in machineDetails 
                                                                                            let machineWastes = md.MachineWaste != null ? md.MachineWaste.ToList() : new List<MachineWasteTypeEFI>() 
                                                                                            from mw in machineWastes 
                                                                                            select mw).ToList();

        var query = (from data in _machineSummaries
                    let startDownTime = ((DateTime.Compare(DateTimeOffset.Parse(data.startDateTime).DateTime, DateTimeOffset.Parse(data.endDateTime).DateTime) == 0) && (data.inProcess))
                    let endDownTime = (DateTime.Compare(DateTimeOffset.Parse(data.startDateTime).DateTime, DateTimeOffset.Parse(data.endDateTime).DateTime) < 0) && (!data.inProcess)
                    let totalDowntime = data.elapsedSeconds
                    let opcodeId = data.opcodeId
                    let dmiCategory = data.dmiCategoryId
                    let commandInProcess = data.inProcess
                    select new
                    {
                        IsDowntimeStart = startDownTime,
                        TotalDowntime = totalDowntime,
                        OpCodeId = data.opcodeId,
                        IsDowntimeEnd = endDownTime,
                        DmiCategory = dmiCategory,
                        CommandInProcess = commandInProcess

                    }).FirstOrDefault();

        if (query != null)
        {
            IsStartDownTime = query.IsDowntimeStart;
            TotalDowntimeInSecond = query.TotalDowntime;
            StopReasonLinkCombination = query.OpCodeId;
            IsCompleteDownTime = query.IsDowntimeEnd;
            DmiCategory = query.DmiCategory;
            IsCommandInProcess = query.CommandInProcess;
        }

        NetCount = (_machineDetails.Count > 0) ? (int)(_machineDetails.FirstOrDefault()?.netCount ?? 0) : 0;
        GrossCounter = (_machineSummaries.Count > 0) ? (int)(_machineSummaries.FirstOrDefault()?.grossCounter ?? 0) : 0;
        GrossCount = (_machineSummaries.Count > 0) ? (int)(_machineSummaries.FirstOrDefault()?.grossCount ?? 0) : 0;

        SuspendedJobID = _machineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.StopSuspend || mEvent.eventCode == MachineConstant.StopFrozen) && (IsCommandInProcess == false) ? (_machineDetails.FirstOrDefault()?.taskId ?? string.Empty): string.Empty;
        //IsStopSuspend = _machineEvents.Any(mEvent => mEvent.eventCode == Constant.StopSuspend) && (IsCommandInProcess == false);
        IsStopSuspend = _machineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.StopSuspend) && (IsCommandInProcess == false);

        IsMachineEndShiftCommand = (MachineSummaries.FirstOrDefault().inProcess == false) && (MachineEvents.Any(e => e.eventCode == Constant.MachineEndShiftEventCode));
        
        MachineEndShiftDateTime =   MachineEvents.Any(e => e.eventCode == Constant.MachineEndShiftEventCode)
                                    ? DateTimeOffset.Parse(MachineEvents.Where(e => e.eventCode == Constant.MachineEndShiftEventCode).FirstOrDefault().machineEventDateTime).DateTime
                                    : DateTime.Now;

        IsStopFrozen = _machineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.StopFrozen) 
                    && (IsCommandInProcess == false) 
                    && (!_machineEvents.Any(e => e.eventCode == MachineConstant.MachineEndShiftEventCode));

        HasSwapEvent = _machineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.SwapOfRun);

        IsStopCompleted = (!_machineEvents.Any(mEvent => mEvent.eventCode == Constant.StopFrozen || mEvent.eventCode == Constant.StopSuspend)) && (IsCommandInProcess == false);

        IsStopCompleted = _machineSummaries.Any() 
                    ? 
                    _machineSummaries.FirstOrDefault().acState == (int)AutoCountStates.Production 
                    && (_machineEvents.Any(mEvent => mEvent.eventCode == Constant.EndOfRun || mEvent.eventCode == Constant.TaskComplete))
                    && (IsCommandInProcess == false)
                    && (!_machineEvents.Any(e => e.eventCode == Constant.MachineEndShiftEventCode))
                    : false;


        IsStopCompletedOverrun = _machineSummaries.Any()
                                ?
                                _machineSummaries.FirstOrDefault()?.acState == (int)AutoCountStates.OverRun 
                                && (_machineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.EndOfRun || mEvent.eventCode == MachineConstant.TaskComplete))
                                && (IsCommandInProcess == false)
                                && (!_machineEvents.Any(e => e.eventCode == MachineConstant.MachineEndShiftEventCode))
                                : false;


        IsStopCompletedWhenMachineDown = _machineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.EndOfRun || mEvent.eventCode == MachineConstant.TaskComplete)
                                        && (IsCommandInProcess == false)
                                        && (!_machineEvents.Any(e => e.eventCode == MachineConstant.MachineEndShiftEventCode));


        IsStopCompletedWhenJobInSetup = _machineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.EndOfRun || mEvent.eventCode == MachineConstant.TaskComplete)
                                        && (IsCommandInProcess == false)
                                        && (!_machineEvents.Any(e => e.eventCode == MachineConstant.MachineEndShiftEventCode));

        IsStopRegular = (_machineEvents.All(me => !MachineConstant.StopEventCodes.Contains(me.eventCode))) 
                        && (IsCommandInProcess == false) 
                        && (!_machineEvents.Any(e => e.eventCode == MachineConstant.MachineEndShiftEventCode));


        RunWaste = ((!IsCommandInProcess) && (MachineSummaries.FirstOrDefault().dmiCategoryId == (int)AutoCountDmiCategory.Run))
                               ? (int) (MachineSummaries.FirstOrDefault().grossCount - MachineDetails.FirstOrDefault().netCount) 
                               : 0; 

        SetupWaste = ((!IsCommandInProcess) && (MachineSummaries.FirstOrDefault().dmiCategoryId == (int)AutoCountDmiCategory.Setup))
                        ? (int)(MachineSummaries.FirstOrDefault().grossCount - MachineDetails.FirstOrDefault().netCount)
                        : 0;      

        WasteComments = (!IsCommandInProcess)
                                            && MachineEvents.Any(e => e.eventCode == (int)AutoCountEventCode.UserManuallyAddWaste)
                                            ? "user manually add waste from AC4D"
                                            : "automatically entered by AC4D on completion.";
        mappingFields();

        IsWasteAvailableInRequest = MachineWastes.Count > 0;

        MSGrossCounter = (MachineSummaries.Count > 0) ? (int)MachineSummaries.FirstOrDefault().grossCounter : 0;
    }

    void mappingFields()
    {

        Func<AllExtensionTypeEFI[], string> getOperationLink = (extensions) =>
        {

            return extensions == null ? ""
                                    : (from ex in extensions
                                        from idset in ex.IDSet
                                        from id in idset.ID
                                        where idset.idSetType == IDSetEnumerationTypeEFI.Operation && id.schemeAgencyID == SchemeAgencyEnumerationTypeEFI.TEC
                                        select id.Value).FirstOrDefault();
        };

        var machineSummaryQuery = (from ms in _machineSummaries
                                let operationLink = getOperationLink(ms.Extension)
                                select new
                                {
                                    PlantId = String.IsNullOrEmpty(ms.plantId) ? string.Empty : ms.plantId,
                                    MachineId = String.IsNullOrEmpty(ms.autoCountId) ? string.Empty : ms.autoCountId,
                                    StartDateTime = ms.startDateTime == null ? DateTime.Now : DateTimeOffset.Parse(ms.startDateTime).DateTime,
                                    EndDateTime = ms.endDateTime == null ? DateTime.Now : DateTimeOffset.Parse(ms.endDateTime).DateTime,
                                    OpCode = string.IsNullOrEmpty(ms.opcodeId) ? string.Empty : ms.opcodeId,
                                    Note = string.IsNullOrEmpty(ms.noteText) ? string.Empty : ms.noteText,
                                    MachineStatus =  ms.acState,
                                    Employee = string.IsNullOrEmpty(ms.employeeId) ? string.Empty : ms.employeeId,
                                    ShiftId = string.IsNullOrEmpty(ms.employeeShiftId) ? string.Empty : ms.employeeShiftId,
                                    Speed = ms.speed,
                                    OperationLink = String.IsNullOrEmpty(operationLink) ? "0" : operationLink
                                }
                                ).FirstOrDefault();

        if (machineSummaryQuery != null)
        {
            PlantId = machineSummaryQuery.PlantId;
            MachineID = machineSummaryQuery.MachineId;
            StartDateTime = machineSummaryQuery.StartDateTime;
            EndDateTime = machineSummaryQuery.EndDateTime;
            OpCode = machineSummaryQuery.OpCode;
            NotesInformation = machineSummaryQuery.Note;
            MachineStatus = machineSummaryQuery.MachineStatus;
            OperationLink = machineSummaryQuery.OperationLink;
            EmployeeId = machineSummaryQuery.Employee;
            ShiftId = machineSummaryQuery.ShiftId;

        }



        var machineDetailQuery = (from ms in _machineSummaries 
                                let machineDetails = ms.MachineDetail != null ? ms.MachineDetail.ToList() : new List<MachineDetailTypeEFI>() 
                                from md in machineDetails
                                select new
                                {
                                    OrderId = md.jobId,
                                    OperationId = md.taskId,
                                    JobId = md.jobId,
                                    TaskId = md.taskId

                                }).FirstOrDefault();

        if (machineDetailQuery != null)
        {
            OrderID = machineDetailQuery.OrderId;
            OperationID = machineDetailQuery.OperationId;
            JobId = machineDetailQuery.JobId;
            TaskId = machineDetailQuery.TaskId;
        }
    }

    List<MachineWaste> getMachineWastes()
    {
        return _machineWastes?.Select(mw => new MachineWaste()
        {
            IsManual = mw.isManual,
            MachineWasteID = mw.machineWasteId,
            Note = mw.noteText ?? string.Empty,
            OpCodeID = mw.opcodeId ?? string.Empty,
            WasteCount = (int)mw.wasteCount,
            DateTime = DateTimeOffset.Parse(mw.startDateTime).DateTime,
            StartDate = mw.startDateTime ?? string.Empty,
            EndDate = mw.endDateTime ?? string.Empty
        }).ToList() ?? new List<MachineWaste>();
    }

    List<MachineEvent> getMachineEvents()
    {
        return _machineEvents != null ? _machineEvents.Select(mw => new MachineEvent()
        {
            MachineEventId = mw.machineEventId,
            EventCode = mw.eventCode,
            Description = mw.description,
            GrossCounter = (int)mw.grossCounter,
            NetCounter = (int)mw.netCounter,
            Quantity = (int)mw.quantity,
            ProductIndex = (int)mw.productIndex,
            NotePriority = (int)mw.notePriority,
            Response = mw.response,
            NoteText = mw.noteText,
            EventDate = mw.machineEventDateTime

        }).ToList() : new List<MachineEvent>();
    }
}


public class MachineWaste
{
    public long MachineWasteID { get; set; }
    public int WasteCount { get; set; }
    public string? OpCodeID { get; set; }
    public bool IsManual { get; set; }
    public string? Note { get; set; }
    public DateTime DateTime { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }


}
public class MachineEvent
{
    public long MachineEventId { get;set; }
    public int EventCode { get; set; }
    public string? Description { get; set; }
    public int GrossCounter { get; set; }
    public int NetCounter { get; set; }
    public int Quantity { get; set; }
    public int ProductIndex { get; set; }
    public int NotePriority { get; set; }
    public string? Response { get; set; }
    public string? NoteText { get; set; }
    public string? EventDate { get; set; }
}

public class MachineConstant
{
    public static readonly int MachineUnknowCommand = 0;
    public static readonly int MachineSetupCommand = 1;
    public static readonly int MachineMakeReady2Command = 2;
    public static readonly int MachineRunCommand = 3;
    public static readonly int MachineDownCommand = 4;
    public static readonly int MachineIdleCommand = 20;
    public static readonly int MachineCrewCommand = 21;
    public static readonly int StopSuspend = 9;
    public static readonly int StopFrozen = 36;
    public static readonly int EndOfRun = 8;
    public static readonly int TaskComplete = 17;
    public static readonly int MachineEndShiftEventCode = 2;
    public static readonly List<int> StopEventCodes = new List<int>() { 8,9,17,36 };
    public static readonly int MachineWasteEventCode = 20;
    public static readonly int SwapOfRun = 29;
}

    public enum AutoCountStates
    {
        Idle = 0,
        MR1 = 1,
        MR2 = 2,
        Production = 3,
        Unattended = 4, // This was Noncharge
        Stop = 5,
        Restart = 6, // NotSupported
        OverRun = 7,
        MR2Stop = 8
    }

    public enum DmiCategories
    {
        Mr1 = 1,
        Mr2 = 2,
        Run = 3,
        Stop = 4,
        UnPaidBreak = 5,
        Idle = 20,
    }
    public enum DowntimeBy
    {
        ByGrossAndNetSpeed = 0,
        ByGrossSpeed = 1,
        ByNetSpeed = 2,
        ByMachineSpeed = 3,
        ByOperator = 4,
        ByCount = 5
    }
    public enum OperationState
    {
        UnKnow = 0,
        Setup = 1, 
        Run = 2
    }
    public enum CommittedOperationType
    {
        Committed = 1, ReCommitted = 2
    }
    public enum WasteType
    {
        UnKnow = -99,
        Presetup = 1,
        Setup = 2,    
        Run = 3,
        Downtime = 4
    }
    public enum AutoCountDmiCategory
    {
        Setup = 1,
        MakeReady2 = 2,
        Run = 3,
        Stop = 4,
        Idle = 20,
        Crew = 21
    }
    public enum AutoCountEventCode
    {
        Setup = 7,
        Complete1 = 8,
        Lift_Suspend_Of_Run = 9,
        Lift_Frozen_Of_Run = 36,
        Complete2 = 17,
        UserManuallyAddWaste = 20,
        Start_Of_Run = 7
    }

    public enum LockType
    {
        None = 0,
        Lock = 1,
        Unlock = 2
    }

    public class MachineStatus
    {
        public static readonly int Down = 500;
        public static readonly int Run = 400;
        public static readonly int Setup = 200;
        public static readonly int Idle = 0;
    }    

    public class TransactionConstant
    {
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

    }

    public class Constant
    {
        public static readonly int DB_Field_Null_Default = -99;
        
        public static readonly int MachineUnknowCommand = 0;

        public static readonly int MachineSetupCommand = 1;
        public static readonly int MachineMakeReady2Command = 2;

        public static readonly int MachineRunCommand = 3;

        public static readonly int MachineDownCommand = 4;

        public static readonly int MachineIdleCommand = 20;

        public static readonly int MachineCrewCommand = 21;
        public static readonly int StopSuspend = 9;
        public static readonly int StopFrozen = 36;
        public static readonly int EndOfRun = 8;
        public static readonly int TaskComplete = 17;

        public static readonly int MachineEndShiftEventCode = 2;
        public static readonly List<int> StopEventCodes = new List<int>() { 8,9,17,36 };
        public static readonly int MachineWasteEventCode = 20;
       

    }
    public class DBConstants
    {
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
		public const int LUISTATE_SCHEDULE_BRG_INSERT = -3 /* Denotes Setup has been inserted by Schedule Bridge */;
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
		public const int OBJ_FORMAT = 90; //TS - added for object type Format table;
		public const int OBJ_ROWDET = 91; //TS - added for object type RowDet table;
		public const int OBJ_PAPERGRADE = 92;
		public const int OBJ_GRADCONV = 93;
		public const int OBJ_STACKCNT = 94;
		public const int OBJ_CORRGRADESCORE = 95; 
		public const int WASTE_CATEGORY_PRE_SETUP = 1;
		public const int WASTE_CATEGORY_SETUP = 2;
		public const int WASTE_CATEGORY_RUN = 3;               
    }