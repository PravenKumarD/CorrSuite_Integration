
using corr.integration.domain;

public class CustomerMaterialDefaultsDto
{
    public int CustomerMaterialDefaultsLink { get; set; }
    public int CustomerLink { get; set; }
    public int MaterialDefaultLink { get; set; }
    public int? MaterialQuantity { get; set; }
    public DateTime? DataDT2301 { get; set; }
    public DateTime? DataDT2302 { get; set; }
    public DateTime? DataDT2303 { get; set; }
    public DateTime? DataDT2304 { get; set; }
    public DateTime? DataDT2305 { get; set; }
    public double? DataFloat2301 { get; set; }
    public double? DataFloat2302 { get; set; }
    public double? DataFloat2303 { get; set; }
    public double? DataFloat2304 { get; set; }
    public double? DataFloat2305 { get; set; }
    public int? DataInt2301 { get; set; }
    public int? DataInt2302 { get; set; }
    public int? DataInt2303 { get; set; }
    public int? DataInt2304 { get; set; }
    public int? DataInt2305 { get; set; }
    public string? DataStr2301 { get; set; }
    public string? DataStr2302 { get; set; }
    public string? DataStr2303 { get; set; }
    public string? DataStr2304 { get; set; }
    public string? DataStr2305 { get; set; }

    public MaterialDto? Material { get; set; }
}
