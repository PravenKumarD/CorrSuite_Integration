using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class MachineDto: IPlantEntity
{
    [Key]
    public int? AreaLink { get; set; }

    public string? MachineID { get; set; }

    public short? MachineType { get; set; } = 0;

    public short? CombinationsSupported { get; set; } = 0;

    public int? MaxPullAhead { get; set; } = 0;

    public double? MinBacklog { get; set; } 
    
    public double? MaxBacklog { get; set; } 

    public string? MachineDescription { get; set; }

    public short? MaxColors { get; set; } = 0;

    public short? SetupAdjustment { get; set; } = 0;
    
    public short? RunningAdjustment { get; set; } = 0;

    public short? RequestedStatus { get; set; } = 0;

    public short? MachineStatus { get; set; } = 0;

    public short? MachineScheduled { get; set; }

    public short? MachineConfig { get; set; }

    public short? MaxIdleTime { get; set; }

    public short? OverbookSlack { get; set; }

    public short? LinkStatus { get; set; }

    public double? RunningRateLength { get; set; } 

    public short? RunningRateCount { get; set; }

    public int? AverageRunningSpeed { get; set; } = 0;

    public string? MaximumSetupDuration { get; set; }

    public int? MaxKicks { get; set; } = 0;

    public int? BottleneckLimit { get; set; } = 0;

    public int? StationdryLimit { get; set; } = 0;

    public short? StationClass { get; set; } = 0;

    public short? Conveyorized { get; set; }

    public short? LateSlackLimit { get; set; }

    public string? SpokenClass { get; set; }

    public string? StationClassDescription { get; set; }

    public DateTime? ConfigurationTimestamp { get; set; }

    public DateTime? DateTimeLastChange { get; set; }

    public short? DischargeDirection { get; set; }

    public int? DownTimeReasonDefault { get; set; }

    public int? WasteReasonDefault { get; set; }
    
    public double? MaxStackHeight { get; set; } 

    public short? AutoComplete { get; set; }

    public double? AverageWidth { get; set; } 

    public short? IsSlitter { get; set; }

    public short? RAOActive { get; set; }

    public int? DataInt2302 { get; set; }

    public int? PostDelay { get; set; }

    public int? RestrictedFeedBackFlag { get; set; }

    public int? UseDefProductionTimes { get; set; }

    public int? CorrugatorPrefDateAdjustment { get; set; }

    public string? HostMachineCode { get; set; }

    public int? TagsNotPrintedFlag { get; set; }
    
    public int? ScheduleExportFlag { get; set; }
    
    public int? ReceivingMachineCompletionDelay { get; set; }

    public double? AutomaticLockRegion { get; set; } 

    public int? DeletedFlag { get; set; }

    public int? ArchiveFlag { get; set; }
    public double? TargetrunSpeed { get; set; } 

    public int? TargetFeedsPerOpenHour { get; set; }

    public int? TargetFeedsPerAvailHour { get; set; }

    public int? TargetFeedsPerRunHour { get; set; }

    public int? TargetFeedsPerSetRunHour { get; set; }

    public double? TargetAreaPerOpenHour { get; set; } 

    public double? TargetAreaPerAvailHour { get; set; } 

    public double? TargetAreaPerRunHour { get; set; } 

    public double? TargetAreaPerSetRunHour { get; set; } 

    public int? ReceivingMachineFlag { get; set; }

    public int? DefWasteReasonLink { get; set; }

    public string? Defconfig { get; set; }

    public string? HostTranslationCode { get; set; }

    public double? CorrDateBackup { get; set; }

    public short? ShippingFlag { get; set; }
    public string? IPAddress { get; set; }

    public int? CurrentShift { get; set; }

    public int? IsLightAttachedFlag { get; set; }

    public int? DefaultTargetSetupDuration { get; set; }

    public int? DefaultScheduleStartHour { get; set; }


    public int? DefaultScheduleDuration { get; set; }

    public string? MinimumSetupDuration { get; set; }

    public string? DefaultProjectedDowntimeCoefficient { get; set; }

    public string? CapacityLimitPercent { get; set; }

    public double? TargetSetupDurationCoefficient { get; set; }

    public double? TargetRunRateCoefficient { get; set; }

    public double? ThresholdDownToMicroStopMinimumDuration { get; set; }

    public double? MicroStopReasonDefault { get; set; }
    
    public double? DefaultTargetRunRate { get; set; }

    public int? UINodeLink { get; set; }

    public double? SlowDownPercentCodeRequired { get; set; }
    
    public double? BPOperatingCost { get; set; }

    public double? BPDefaultRevenuePerHour { get; set; }
    
    public double? BPDefaultContributionMargin { get; set; }
    
    public double? BPWeeklyScheduledHours { get; set; }

    public double? BPWeeklyPlannedDowntimeHours { get; set; }
    
    public double? BPUnplannedDowntimePercent { get; set; }
    
    public double? BPSheetWastePercent { get; set; }

    public double? BPAreaPerHour { get; set; }
    
    public int? LastScheduleUpdate { get; set; }

    public int? BaseSetupDuration { get; set; }

    public int? BaseSetupWasteFeeds { get; set; }
    
    public double? ExtraCrewCost { get; set; }
    
    public double? BaseRunWastePercent { get; set; }
    
    public double? DirectCost { get; set; }
    
    public double? IndirectCost { get; set; }
    
    public double? SupportCost { get; set; }
    
    public double? IndirectSupportCost { get; set; }
    
    public string? IntegrationAccountCode { get; set; }
    
    public string? DMIConnectionString { get; set; }

    public int? RunRateCalculationMethod { get; set; }
    
    public int? RunRateCalculationBoundaryType { get; set; }

    public int? DirectCostAllocationUOM { get; set; }
    
    public int? IndirectCostAllocationUOM { get; set; }
    
    public int? SupportCostAllocationUOM { get; set; }
    
    public int? IndirectSupportCostAllocationUOM { get; set; }
    
    public int? OutsideProcessingFlag { get; set; }
    
    public int? DefaultCrewSize { get; set; }
    
    public int? PhantomMachineLink { get; set; }

    public int? WarehouseLink { get; set; }
    
    public int? WarehouseTransferIndicator { get; set; }
    
    public int? ExcludeFromStationFields { get; set; }

    public int? PlantLink { get; set; }

    public DateTime? CostRolloverDate { get; set; }

    public bool? IsActive { get; set; }
}