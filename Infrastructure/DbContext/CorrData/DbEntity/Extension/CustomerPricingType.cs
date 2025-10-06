using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model
{
    [Table("CustomerPricingType")]
    public partial class CustomerPricingType
    {
        [Key]
        public int CustomerPricingTypeLink { get; set; }
        [Required]
        public int CustomerLink { get; set; }
        [Required]
        public int PricingTypeLink { get; set; }
        [Required]
        public int PricingTypeType { get; set; }
        public int? PricingQuantity { get; set; }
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

        [ForeignKey("CustomerLink")]
        public virtual Customer Customer { get; set; }
        [ForeignKey("PricingTypeLink")]
        public virtual PricingType PricingType { get; set; }

    }
}
