using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;

public class ProductionOrderQueryDto : IPlantEntity
{
    
    public int TransactionLink { get; set; }
    [Key]
    public int OrderLink { get; set; }

    public string OrderID { get; set; }

    public double Quantity { get; set; }
}

public class ProductionOrderExportDto : SyncEntityDto
{
    public int TransactionLink { get; set; }
    public DateTime? OrderDate { get; set; }

    public int OrderLink { get; set; }
    public string OrderID { get;  set; }
    public string CustomerPO { get;  set; }
    public CodeDescriptionDto Status { get; set; }
    public double Quantity { get; set; }

    public string UnitOfMeasure { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Priority { get; set; }

    public string CreatedBy { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string Notes { get; set; }

    public object SalesLink { get;  set; }
    public POProductDto Product { get; set; }

    public SOCustomerDto Customer { get; set; }
    public POWarehouseDto Warehouse { get; set; }


    public CodeDescriptionDto OrderType { get;  set; }
    public SalesOrderLineDto SalesOrderLine { get;  set; }
    public AmountCurrencyDto OrderTotal { get;  set; }

}

public class POProductDto
{
    public string ProductID { get; set; }
    public string Description { get; set; }
    public int SpecLink { get;  set; }
    public string CustItemID { get;  set; }

    public ProductSpecDto ItemSpec { get; set; }
    
}

public class POWarehouseDto
{
    public string WarehouseID { get; set; }
    public string Name { get; set; }


    public string Zone { get; set; }
    public string StorageType { get; set; }

    public POLocationDto Location { get; set; }
}

public class POLocationDto
{


    public string Street { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string PostalCode { get; set; }
    public string Country { get; set; }

}

