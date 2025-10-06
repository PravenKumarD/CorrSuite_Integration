using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using corr.integration.common;

namespace corr.integration.domain;



public class ASNRootDto : IPlantEntity 
{
    public List<ASNDto> ASN { get; set; }
}

public class ASNDto : SyncEntityDto
{
    public string ShipmentID { get; set; }
    public DateTime? ShipDateTime { get; set; }
    public DateTime? OrderDateTime { get; set; }
    public DateTime? ExpirationDateTime { get; set; }

    public string Location { get; set; }
    public string ASNNumber { get; set; }
    public string ASNStatus { get; set; }
    public DateTime? ASNCreateDateTime { get; set; }
    public DateTime? EstimatedArrivalDateValue { get; set; }
    public string Carrier { get; set; }
    public string ShipMode { get; set; }
    public string TrailerNumber { get; set; }
    public string BOLNumber { get; set; }
    public string ContainerSealNumber { get; set; }
    public string EstArrivalDateTime { get; set; }
    public string CertificationType { get; set; }
    public string CertificationNumber { get; set; }
    public string PaymentMethod { get; set; }
    public string PaymentTerms { get; set; }
    public string Currency { get; set; }
    public string Notes { get; set; }

    public ASNCustomerDto Customer { get; set; }
    public ASNCustomerDto ShipTo { get; set; }
    public ASNSupplierDto Supplier { get; set; }
    public List<PurchaseOrderDto> PurchaseOrder { get; set; }

    public string TransportItemsTotal { get; set; }
    public QuantityDto TotalGrossWeight { get; set; }
    public QuantityDto GrossVolume { get; set; }
    public string WaybillNumber { get; set; }

}

public class ASNCustomerDto
{
    public string CustID { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Zip { get; set; }
    public string Country { get; set; }    
}


public class ASNSupplierDto
{
    public string SupplierCode { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Zip { get; set; }
    public string Country { get; set; }
}


public class PurchaseOrderDto : SyncEntityDto
{
    public string ID { get; set; }
    public string OrderNumber { get; set; }
    public string PONumber { get; set; }
    public List<PurchaseOrderLineDto> Lines { get; set; }
}

public class PurchaseOrderLineDto : SyncEntityDto
{
    public int LineNumber { get; set; }
    public string RollSerialNumber { get; set; }
    public string VendorRollID { get; set; }
    public string ProductGradeCode { get; set; }    
    public QuantityDto ItemDiameter { get; set; }
    public QuantityDto ItemWidth { get; set; }
    public QuantityDto ItemLength { get; set; }
    public QuantityDto ItemGrossWeight { get; set; }
}