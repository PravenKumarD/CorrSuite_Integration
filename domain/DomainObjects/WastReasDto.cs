using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class WastReasDto: IPlantEntity 
{
    [Key]
    public int WasteReasonLink { get; set; }

    public int PlantLink { get; set; }

    public string WasteReasonCode { get; set; }

    public string CodeDesc { get; set; }

    public string Code { get; set; }

    public short WasteCategory { get; set; }

    public string HelpText { get; set; }

    public int DataInt2301 { get; set; }

    public int DeletedFlag { get; set; }

    public int ArchiveFlag { get; set; }

    public int WasteAreaLocationFlag { get; set; }

    public bool IsActive { get; set; }
}