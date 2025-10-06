using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace datamodel.ctidb.Models
{
    [Table("Plant")]
    public class Plant
    {
        [Key]
        [Required]
        [Column("PlantLink")]
        public int PlantLink { get; set; }

        [Required]
        [StringLength(6)]
        [Column("PlantID")]
        public string PlantID { get; set; }

        [Required]
        [StringLength(30)]
        [Column("PlantName")]
        public string PlantName { get; set; }

        [StringLength(30)]
        [Column("PlantLocation")]
        public string PlantLocation { get; set; }

        [StringLength(20)]
        [Column("PlantPhone")]
        public string PlantPhone { get; set; }

        [StringLength(20)]
        [Column("PlantFax")]
        public string PlantFax { get; set; }

        [StringLength(20)]
        [Column("SplitCode")]
        public string SplitCode { get; set; }

        [Column("PartialCode")]
        public short? PartialCode { get; set; }

        [Column("UseInTransit")]
        public short? UseInTransit { get; set; }

        [Column("UseOnOrder")]
        public short? UseOnOrder { get; set; }

        [Column("UseOther")]
        public short? UseOther { get; set; }

        [Column("ManualRollstock")]
        public short? ManualRollstock { get; set; }

        [Column("UseButts")]
        public short? UseButts { get; set; }

        [StringLength(35)]
        [Column("PlantAddr1")]
        public string PlantAddr1 { get; set; }

        [StringLength(35)]
        [Column("PlantCity")]
        public string PlantCity { get; set; }

        [StringLength(35)]
        [Column("PlantContact")]
        public string PlantContact { get; set; }

        [StringLength(10)]
        [Column("PlantZip")]
        public string PlantZip { get; set; }

        [StringLength(25)]
        [Column("PlantCountry")]
        public string PlantCountry { get; set; }

        [StringLength(35)]
        [Column("PlantAddr2")]
        public string PlantAddr2 { get; set; }

        [Column("DefScoreLink")]
        public int? DefScoreLink { get; set; }

        [Column("MinCostPerOrder")]
        public double? MinCostPerOrder { get; set; }

        [Column("FunctionalCurrencyLink")]
        public int? FunctionalCurrencyLink { get; set; }

        [Column("DefPricingUnits")]
        public short? DefPricingUnits { get; set; }

        [Column("Notes")]
        public string Notes { get; set; }

        [Column("DeletedFlag")]
        public int? DeletedFlag { get; set; }

        [Column("ArchiveFlag")]
        public int? ArchiveFlag { get; set; }

        [Column("DefaultCorrugatorLink")]
        public int? DefaultCorrugatorLink { get; set; }

        [Column("WarehouseLink")]
        public int? WarehouseLink { get; set; }

        [Column("WeightPerToleranceCheckFlag")]
        public int? WeightPerToleranceCheckFlag { get; set; }

        [Column("RollstockTrackingEnabled")]
        public int? RollstockTrackingEnabled { get; set; }

        [Column("RollStockInventoryDateTime")]
        public DateTime? RollStockInventoryDateTime { get; set; }

        [StringLength(35)]
        [Column("PlantState")]
        public string PlantState { get; set; }

        [Column("PreferredPercentageFactor")]
        public int? PreferredPercentageFactor { get; set; }

        [Column("StackHeightValueFactor")]
        public double? StackHeightValueFactor { get; set; }

        [Column("DemoDate")]
        public DateTime? DemoDate { get; set; }

        [Column("RSAverageInventory")]
        public double? RSAverageInventory { get; set; }

        [Column("RSHoldingCost")]
        public double? RSHoldingCost { get; set; }

        [StringLength(25)]
        [Column("CTICustomerNumber")]
        public string CTICustomerNumber { get; set; }

        [Column("PlannedDeliveryWarehouseLink")]
        public int? PlannedDeliveryWarehouseLink { get; set; }

        [Column("PlantType")]
        public int? PlantType { get; set; }

        [Column("PlantProductionType")]
        public int? PlantProductionType { get; set; }

        [Column("DeepScoreGapPrcCodeLink")]
        public int? DeepScoreGapPrcCodeLink { get; set; }

        [Column("ShallowScoreGapPrcCodeLink")]
        public int? ShallowScoreGapPrcCodeLink { get; set; }

        [Column("PlantCustomerLink")]
        public int? PlantCustomerLink { get; set; }

        [StringLength(255)]
        [Column("PlantConnectionString")]
        public string PlantConnectionString { get; set; }

        [StringLength(255)]
        [Column("PlantIntegrationConnectionString")]
        public string PlantIntegrationConnectionString { get; set; }

        [StringLength(255)]
        [Column("DataStr2301")]
        public string DataStr2301 { get; set; }

        [Column("DefUnitHeight")]
        public double? DefUnitHeight { get; set; }

        [Column("AverageWidth")]
        public double? AverageWidth { get; set; }

        [Column("CostingSpeed")]
        public double? CostingSpeed { get; set; }

        [Column("prdefaultperiodtype")]
        public int? PrDefaultPeriodType { get; set; }

        [Column("prweekstartday")]
        public int? PrWeekStartDay { get; set; }

        [Column("prdefaultareaunits")]
        public int? PrDefaultAreaUnits { get; set; }

        [Column("prdefaultweightunits")]
        public int? PrDefaultWeightUnits { get; set; }

        [Column("prdefaultshiftmachinelink")]
        public int? PrDefaultShiftMachineLink { get; set; }

        [Required]
        [Column("BPOverheadCostPerArea")]
        public double BPOverheadCostPerArea { get; set; }

        [Required]
        [Column("BPDefShipCostPerEquivalentArea")]
        public double BPDefShipCostPerEquivalentArea { get; set; }

        [Column("PlantSupplierLink")]
        public int? PlantSupplierLink { get; set; }

        [Column("DataDT2301")]
        public DateTime? DataDT2301 { get; set; }

        [Column("DataDT2302")]
        public DateTime? DataDT2302 { get; set; }

        [Column("DataDT2303")]
        public DateTime? DataDT2303 { get; set; }

        [Column("DataDT2304")]
        public DateTime? DataDT2304 { get; set; }

        [Column("DataDT2305")]
        public DateTime? DataDT2305 { get; set; }

        [Column("DataFloat2301")]
        public double? DataFloat2301 { get; set; }

        [Column("DataFloat2302")]
        public double? DataFloat2302 { get; set; }

        [Column("DataFloat2303")]
        public double? DataFloat2303 { get; set; }

        [Column("DataFloat2304")]
        public double? DataFloat2304 { get; set; }

        [Column("DataFloat2305")]
        public double? DataFloat2305 { get; set; }

        [Column("DataInt2301")]
        public int? DataInt2301 { get; set; }

        [Column("DataInt2302")]
        public int? DataInt2302 { get; set; }

        [Column("DataInt2303")]
        public int? DataInt2303 { get; set; }

        [Column("DataInt2304")]
        public int? DataInt2304 { get; set; }

        [Column("DataInt2305")]
        public int? DataInt2305 { get; set; }

        [Column("DataStr2302")]
        public string DataStr2302 { get; set; }

        [Column("DataStr2303")]
        public string DataStr2303 { get; set; }

        [Column("DataStr2304")]
        public string DataStr2304 { get; set; }

        [Column("DataStr2305")]
        public string DataStr2305 { get; set; }
    }
}
