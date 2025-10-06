using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class OpCodeDto: IPlantEntity 
{
    [Key]
    public int OpcodeLink { get; set; }

    public int PlantLink { get; set; }

    public string Opcode { get; set; }

    public string Description { get; set; }

    public int DmiCategoryId { get; set; }

    public int ReportCategoryId { get; set; }
    
    public int DataInt2301 { get; set; }
}