using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model
{
    [Table("ChargeType")]
    public class ChargeType
    {
        [Key]
        public int ChargeTypeLink { get; set; }
        public enum ChargeTypeTypes 
        {
        Order = 1, Sales = 2, Administrative = 3,
        OverHead = 4, Unknown = -1,
        }
        [Required]
        [StringLength(50)]
        public string ChargeTypeID { get; set; } = string.Empty;
        [Required]
        [StringLength(100)]
        public string ChargeTypeDescription { get; set; } = string.Empty;
        public int? ChargeTypeUOM { get; set; }
        public int? PlantLink { get; set; }
        public int? ActiveFlag { get; set; }
        public int? CostType { get; set; }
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
        public int ChargeTypeType { get; set; }
        [ForeignKey("PlantLink")]
        public virtual Plant? Plant { get; set; }
    }
}
