namespace corr.integration.ctidb.model;


public partial class Supplier
{
    public class ShippingMethodInfo
    {
        public int ShippingMethodLink { get; set; }
        public int? PlantLink { get; set; }

        public bool? IsDefault { get; set; }



    }
    public class SupplierTypes
    {
        public const int RollStock = 0;
        public const int RollStockMill = 1;
        public const int RollStockOther = 2;
        public const int Board = 3;
        public const int Tool = 4;
        public const int OtherMaterials = 5;
    }
}