using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

public partial class Sale
{
    //[NotMapped]
    public Customer Customer { get; set; }  
        
    public ICollection<SalesLine> SalesLines { get; set; } = new List<SalesLine>();   
    public const int SalesOrderTypeDivider = 11;
    public enum SalesOrderTypes
    {
        Simple = 11,
        MakeAndHold = 12,
        Inventory = 13,
        DropShip = 14,
        NonBilling = 15,

        Internal = 16,
        StockSell = 17,
        ServiceSell = 18,
        OtherSell = 19,

        InventoryMfg = 20,
        InventoryRelease = 21,

        Consignment = 22,
        SheetOrder = 23,

        DropShipRelease = 24,
    }

    private static SalesOrderTypes[] salesOrderTypesActive = new SalesOrderTypes[]
    {
        SalesOrderTypes.Simple,
        SalesOrderTypes.InventoryMfg,
        SalesOrderTypes.InventoryRelease,
        SalesOrderTypes.DropShip,
        SalesOrderTypes.Consignment,
        SalesOrderTypes.MakeAndHold,
        SalesOrderTypes.Inventory,
        SalesOrderTypes.OtherSell,
        SalesOrderTypes.SheetOrder,
        SalesOrderTypes.DropShipRelease
    };
    

    private static Dictionary<int, String> _SalesOrderTypesDictionary;
    public static Dictionary<int, string> SalesOrderTypesDictionary
    {
        get
        {
            if (_SalesOrderTypesDictionary == null)
            {
                InitSalesOrderTypesDictionary();
            }
            return _SalesOrderTypesDictionary;
        }
    }
    private static void InitSalesOrderTypesDictionary()
    {
        _SalesOrderTypesDictionary = new Dictionary<int, string>();
        foreach (var entry in salesOrderTypesActive)
        {
            int entryInt = (int)entry;
            _SalesOrderTypesDictionary.Add(entryInt,
                entry.ToString());
        }
    }    
    
}
