using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class MachDownDto: IPlantEntity 
{
    [Key]
    public int? StopPeriodLink { get; set; }
    public int? ParentOpLink { get; set; }
    public int? AreaLink { get; set; }
    public int? StopReasonLink { get; set; }
    public short? ScheduledDown { get; set; }
    public DateTime? PeriodStartDateTime { get; set; }
    public DateTime? StartDateTime { get; set; }
    public DateTime? LastEditDateTime { get; set; }
    public string? ShiftID { get; set; }
    public DateTime? PeriodEndDateTime { get; set; }
    public DateTime? EndDateTime { get; set; }
    public int? ShiftLink { get; set; }
    public string? Description { get; set; }
    public string? WorkOrderID { get; set; }
    public string? ExternalFlag { get; set; }
    public string? Remarks { get; set; }
    public short? Uploaded { get; set; }
    public int? DeletedFlag { get; set; }
    public int? ArchiveFlag { get; set; }
    public int? ExportAddOrChangeIndicator { get; set; }
    public int? SlowRunningFlag { get; set; }
    public int? ReasonLink { get; set; }
    public int? ClassificationLink { get; set; }
    public int? SubClassLink { get; set; }
    public int? SectionLink { get; set; }
    public int? SectionPartLink { get; set; }
    public int? ReasonNotAssignedFlag { get; set; }
    public int? MicroStopFlag { get; set; }
    public string? PrimaryID { get; set; }
    public string? MachineID { get; set; }
}