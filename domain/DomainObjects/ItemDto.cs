using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;

public class ItemDto: IPlantEntity
{
    public string? OrderID { get; set; }     
    public string? ItemPrimaryID { get; set; }
    public string? OpBOMReference { get; set; }
    public decimal? ItemDimWidth { get; set; }
    public decimal? ItemDimLength { get; set; }
    public decimal? ItemDimHeight { get; set; }
    public decimal? ItemDimNetWeight { get; set; }
    public string?  ItemBaseUOMCode { get; set; }
    public int? SeqNumber { get; set; }
    public int? MinSeqNumber { get; set; }
    public int? MaxSeqNumber { get; set; }
}