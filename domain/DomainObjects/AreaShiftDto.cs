using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class AreaShiftDto: IPlantEntity 
{
    [Key]
    public int? ShiftLink { get; set; }

    public int? AreaLink { get; set; }

    public short? ShiftNumber { get; set; }

    public string? ShiftID { get; set; }
    
    public string? MachineID { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? StartDateTime { get; set; }
    
    public DateTime? EndDateTime { get; set; }
    
    public TimeSpan? StartDate { get; set; }
    
    public TimeSpan? EndDate { get; set; }

    public short? ActiveShift { get; set; }

    public string? CrewID { get; set; }

    public short? CrewSize { get; set; }
    
    public short? MessageReviewed { get; set; }

    public string? Messages { get; set; }

    public string? ShiftDetailDesc { get; set; }

    public string? ShiftDesc { get; set; }

    public short? ProductionDay { get; set; }

    public int? DownReasonLink { get; set; }
    
    public int? DeletedFlag { get; set; }
    
    public int? ArchiveFlag { get; set; }
    
    public int? CrewLink { get; set; }

    public int? ControllerShiftProcessedFlag { get; set; }
    
    public int? ShiftSummarizedFlag { get; set; }
    
    public string? CorrugatorShiftID { get; set; }
    
    public string? CorrugatorTeamID { get; set; }

    public string? PrimaryID { get; set; }

    public string? Description { get; set; }

}