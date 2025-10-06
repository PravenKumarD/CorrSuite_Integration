using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class StopReasDto: IPlantEntity 
{
    [Key]
    public int StopReasonLink { get; set; }

    public int PlantLink { get; set; }

    public string StopReasonCode { get; set; }

    public string CodeDesc { get; set; }

    public string HelpText { get; set; }

    public short StopCategory { get; set; }

    public int DeletedFlag { get; set; }
    
    public bool IsActive { get; set; }

    public int ArchiveFlag { get; set; }

    public string GroupingCategory { get; set; }

    public string Code { get; set; }

    public int DataInt2301 { get; set; }

}