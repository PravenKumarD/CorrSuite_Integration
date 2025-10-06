using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("ORDERS_INFO")]
public partial class OrdersInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

    [Column("ORDERID")]
    [MaxLength(30, ErrorMessage = "ORDERID cannot exceed 30 characters.")]
    public string? ORDERID { get; set; }

    [Column("PARTID")]
    [MaxLength(3, ErrorMessage = "PARTID cannot exceed 3 characters.")]
    public string? PARTID { get; set; }

    [Column("PLANTID")]
    [MaxLength(10, ErrorMessage = "PLANTID cannot exceed 10 characters.")]
    public string? PLANTID { get; set; }

    [Column("INTERNALSPECID")]
    [MaxLength(100, ErrorMessage = "INTERNALSPECID cannot exceed 100 characters.")]
    public string? INTERNALSPECID { get; set; }

    [Column("CUSTOMERNAME")]
    [MaxLength(100, ErrorMessage = "CUSTOMERNAME cannot exceed 100 characters.")]
    public string? CUSTOMERNAME { get; set; }

    [Column("CUSTOMERID")]
    [MaxLength(25, ErrorMessage = "CUSTOMERID cannot exceed 25 characters.")]
    public string? CUSTOMERID { get; set; }

    [Column("CUSTOMERPO")]
    [MaxLength(100, ErrorMessage = "CUSTOMERPO cannot exceed 100 characters.")]
    public string? CUSTOMERPO { get; set; }

    [Column("CUSTOMERITEMID")]
    [MaxLength(60, ErrorMessage = "CUSTOMERITEMID cannot exceed 60 characters.")]
    public string? CUSTOMERITEMID { get; set; }

    [Column("SALESCODE")]
    [MaxLength(25, ErrorMessage = "SALESCODE cannot exceed 25 characters.")]
    public string? SALESCODE { get; set; }

    [Column("SHIPMENTID")]
    [MaxLength(25, ErrorMessage = "SHIPMENTID cannot exceed 25 characters.")]
    public string? SHIPMENTID { get; set; }

    [Column("SHIPTOCUSTNAME")]
    [MaxLength(100, ErrorMessage = "SHIPTOCUSTNAME cannot exceed 100 characters.")]
    public string? SHIPTOCUSTNAME { get; set; }

    [Column("SHIPTOCITY")]
    [MaxLength(35, ErrorMessage = "SHIPTOCITY cannot exceed 35 characters.")]
    public string? SHIPTOCITY { get; set; }

    [Column("SHIPTOSTATE")]
    [MaxLength(100, ErrorMessage = "SHIPTOSTATE cannot exceed 100 characters.")]
    public string? SHIPTOSTATE { get; set; }

    [Column("SHIPPINGZONE")]
    [MaxLength(10, ErrorMessage = "SHIPPINGZONE cannot exceed 10 characters.")]
    public string? SHIPPINGZONE { get; set; }

    [Column("WAREHOUSEFLAG")]
    public Int32? WAREHOUSEFLAG { get; set; }

    [Column("DUEDATE")]
    public DateTime? DUEDATE { get; set; }

    [Column("DUETIME")]
    [MaxLength(6, ErrorMessage = "DUETIME cannot exceed 6 characters.")]
    public string? DUETIME { get; set; }

    [Column("ORDEREDDATE")]
    public DateTime? ORDEREDDATE { get; set; }

    [Column("ORDEREDTIME")]
    [MaxLength(6, ErrorMessage = "ORDEREDTIME cannot exceed 6 characters.")]
    public string? ORDEREDTIME { get; set; }

    [Column("EARLYSTARTDATE")]
    public DateTime? EARLYSTARTDATE { get; set; }

    [Column("EARLYSTARTTIME")]
    [MaxLength(6, ErrorMessage = "EARLYSTARTTIME cannot exceed 6 characters.")]
    public string? EARLYSTARTTIME { get; set; }

    [Column("LASTCOMPLETETIME")]
    [MaxLength(6, ErrorMessage = "LASTCOMPLETETIME cannot exceed 6 characters.")]
    public string? LASTCOMPLETETIME { get; set; }

    [Column("ITEMSORDERED")]
    public Int32? ITEMSORDERED { get; set; }

    [Column("ITEMSTOMFG")]
    public Int32? ITEMSTOMFG { get; set; }

    [Column("MINMFGQTY")]
    public Int32? MINMFGQTY { get; set; }

    [Column("ITEMSTOINVENTORY")]
    public Int32? ITEMSTOINVENTORY { get; set; }

    [Column("ITEMSTOSHIP")]
    public Int32? ITEMSTOSHIP { get; set; }

    [Column("BLANKSREQUIRED")]
    public Int32? BLANKSREQUIRED { get; set; }

    [Column("BLANKSTOCORR")]
    public Int32? BLANKSTOCORR { get; set; }

    [Column("BLANKSFROMINVENT")]
    public Int32? BLANKSFROMINVENT { get; set; }

    [Column("BLANKSTOFINISH")]
    public Int32? BLANKSTOFINISH { get; set; }

    [Column("BLANKSTOINVENT")]
    public Int32? BLANKSTOINVENT { get; set; }

    [Column("SPECIALINSTR")]
    [MaxLength(254, ErrorMessage = "SPECIALINSTR cannot exceed 254 characters.")]
    public string? SPECIALINSTR { get; set; }

    [Column("DUEDATECODE")]
    [MaxLength(4, ErrorMessage = "DUEDATECODE cannot exceed 4 characters.")]
    public string? DUEDATECODE { get; set; }

    [Column("LATECOMPLETETIME")]
    [MaxLength(30, ErrorMessage = "LATECOMPLETETIME cannot exceed 30 characters.")]
    public string? LATECOMPLETETIME { get; set; }

    [Column("CORRUGATEDTIME")]
    [MaxLength(10, ErrorMessage = "CORRUGATEDTIME cannot exceed 10 characters.")]
    public string? CORRUGATEDTIME { get; set; }

    [Column("CORRUGATEDDATE")]
    public DateTime? CORRUGATEDDATE { get; set; }

    [Column("CUSTOMERPRIORITY")]
    public Int32? CUSTOMERPRIORITY { get; set; }

    [Column("HOLDREASONCODE")]
    [MaxLength(10, ErrorMessage = "HOLDREASONCODE cannot exceed 10 characters.")]
    public string? HOLDREASONCODE { get; set; }

    [Column("LATECOMPLETEDATE")]
    public DateTime? LATECOMPLETEDATE { get; set; }

    [Column("ORDERPRIORITY")]
    public Int32? ORDERPRIORITY { get; set; }

    [Column("PROMISEDROUTING")]
    public Int32? PROMISEDROUTING { get; set; }

    [Column("TRACKINGSTATUS")]
    public Int32? TRACKINGSTATUS { get; set; }

    [Column("ORDERTYPE")]
    public Int32? ORDERTYPE { get; set; }

    [Column("SALESORDERNO")]
    [MaxLength(30, ErrorMessage = "SALESORDERNO cannot exceed 30 characters.")]
    public string? SALESORDERNO { get; set; }

    [Column("SALESORDERPOSITIONNO")]
    public int? SALESORDERPOSITIONNO { get; set; }

    [Column("MISCINFO")]
    [MaxLength(30, ErrorMessage = "MISCINFO cannot exceed 30 characters.")]
    public string? MISCINFO { get; set; }

    [Column("PRODUCTDESCRIPTION")]
    [MaxLength(50, ErrorMessage = "PRODUCTDESCRIPTION cannot exceed 50 characters.")]
    public string? PRODUCTDESCRIPTION { get; set; }

    [Column("CUSTOMERPO2")]
    [MaxLength(35, ErrorMessage = "CUSTOMERPO2 cannot exceed 35 characters.")]
    public string? CUSTOMERPO2 { get; set; }

    [Column("SHIPTOADDRESS1")]
    [MaxLength(100, ErrorMessage = "SHIPTOADDRESS1 cannot exceed 100 characters.")]
    public string? SHIPTOADDRESS1 { get; set; }

    [Column("SHIPTOADDRESS2")]
    [MaxLength(100, ErrorMessage = "SHIPTOADDRESS2 cannot exceed 100 characters.")]
    public string? SHIPTOADDRESS2 { get; set; }

    [Column("CUSTOMERORDERID")]
    [MaxLength(250, ErrorMessage = "CUSTOMERORDERID cannot exceed 250 characters.")]
    public string? CUSTOMERORDERID { get; set; }

    [Column("REQUESTEDDUEDATE")]
    public DateTime? REQUESTEDDUEDATE { get; set; }

    [Column("INPUTWIPID")]
    [MaxLength(25, ErrorMessage = "INPUTWIPID cannot exceed 25 characters.")]
    public string? INPUTWIPID { get; set; }

    [Column("LOTID")]
    [MaxLength(10, ErrorMessage = "LOTID cannot exceed 10 characters.")]
    public string? LOTID { get; set; }

    [Column("MAX_OVERRUN")]
    public Int32? MAX_OVERRUN { get; set; }

    [Column("AUXINSTRUCTIONS")]
    [MaxLength(250, ErrorMessage = "AUXINSTRUCTIONS cannot exceed 250 characters.")]
    public string? AUXINSTRUCTIONS { get; set; }

    [Column("CUSTOMERPICKUP")]
    public Int32? CUSTOMERPICKUP { get; set; }

    [Column("SHIPTOZIP")]
    [MaxLength(10, ErrorMessage = "SHIPTOZIP cannot exceed 10 characters.")]
    public string? SHIPTOZIP { get; set; }

    [Column("SHIPTOCODE")]
    [MaxLength(35, ErrorMessage = "SHIPTOCODE cannot exceed 35 characters.")]
    public string? SHIPTOCODE { get; set; }

    [Column("SHIPTOCOUNTRY")]
    [MaxLength(25, ErrorMessage = "SHIPTOCOUNTRY cannot exceed 25 characters.")]
    public string? SHIPTOCOUNTRY { get; set; }

    [Column("SHIPTOCUSTID")]
    [MaxLength(25, ErrorMessage = "SHIPTOCUSTID cannot exceed 25 characters.")]
    public string? SHIPTOCUSTID { get; set; }

    [Column("SHIPPINGINSTRUCTIONS")]
    [MaxLength(255, ErrorMessage = "SHIPPINGINSTRUCTIONS cannot exceed 255 characters.")]
    public string? SHIPPINGINSTRUCTIONS { get; set; }

    [Column("SHIPFROMWAREHOUSE")]
    [MaxLength(3, ErrorMessage = "SHIPFROMWAREHOUSE cannot exceed 3 characters.")]
    public string? SHIPFROMWAREHOUSE { get; set; }

    [Column("MINSHIPUNDER")]
    public int? MINSHIPUNDER { get; set; }

    [Column("MAXSHIPOVER")]
    public int? MAXSHIPOVER { get; set; }

    [Column("SHIPDATETIME")]
    public DateTime? SHIPDATETIME { get; set; }

    [Column("EXTERNALOPERATIONS")]
    [MaxLength(255, ErrorMessage = "EXTERNALOPERATIONS cannot exceed 255 characters.")]
    public string? EXTERNALOPERATIONS { get; set; }

    [Column("CSREPNAME")]
    [MaxLength(100, ErrorMessage = "CSREPNAME cannot exceed 100 characters.")]
    public string? CSREPNAME { get; set; }
}
