using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model
{
    [Table("PricingType")]
    public partial class PricingType
    {
        [Key]
        public int PricingTypeLink { get; set; }
        [Required]
        [MaxLength(100)]
        public string PricingTypeID { get; set; }
        [Required]
        public int PricingTypeType { get; set; }
        public int? PricingForm { get; set; }
        public int? PricingUOM { get; set; }
        public int? PricingMetric { get; set; }
        public decimal? PricingValue { get; set; }
        public int? RoundTo { get; set; }
        public int? RoundBy { get; set; }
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
        public enum PricingTypes
	    {
		Product = 1, Tooling = 2, Freight = 3
	    }
    }
}
