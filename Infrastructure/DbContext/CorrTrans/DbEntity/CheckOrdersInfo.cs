using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("check_orders_info")]
public partial class CheckOrdersInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//ORDERID - varchar - MaxLength 15
	[Column("ORDERID")]
	[MaxLength(15)]
	public string? ORDERID { get; set; }

	//PARTID - varchar - MaxLength 3
	[Column("PARTID")]
	[MaxLength(3)]
	public string? PARTID { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//INTERNALSPECID - varchar - MaxLength 15
	[Column("INTERNALSPECID")]
	[MaxLength(15)]
	public string? INTERNALSPECID { get; set; }

	//CUSTOMERNAME - varchar - MaxLength 25
	[Column("CUSTOMERNAME")]
	[MaxLength(25)]
	public string? CUSTOMERNAME { get; set; }

	//CUSTOMERID - varchar - MaxLength 25
	[Column("CUSTOMERID")]
	[MaxLength(25)]
	public string? CUSTOMERID { get; set; }

	//CUSTOMERPO - varchar - MaxLength 25
	[Column("CUSTOMERPO")]
	[MaxLength(25)]
	public string? CUSTOMERPO { get; set; }

	//CUSTOMERITEMID - varchar - MaxLength 25
	[Column("CUSTOMERITEMID")]
	[MaxLength(25)]
	public string? CUSTOMERITEMID { get; set; }

	//CUSTOMERPRIORITY - smallint - MaxLength 0
	[Column("CUSTOMERPRIORITY")]
	public Int16? CUSTOMERPRIORITY { get; set; }

	//ORDERPRIORITY - smallint - MaxLength 0
	[Column("ORDERPRIORITY")]
	public Int16? ORDERPRIORITY { get; set; }

	//SALESCODE - varchar - MaxLength 3
	[Column("SALESCODE")]
	[MaxLength(3)]
	public string? SALESCODE { get; set; }

	//SHIPMENTID - varchar - MaxLength 25
	[Column("SHIPMENTID")]
	[MaxLength(25)]
	public string? SHIPMENTID { get; set; }

	//SHIPTOCUSTNAME - varchar - MaxLength 25
	[Column("SHIPTOCUSTNAME")]
	[MaxLength(25)]
	public string? SHIPTOCUSTNAME { get; set; }

	//SHIPPINGZONE - varchar - MaxLength 10
	[Column("SHIPPINGZONE")]
	[MaxLength(10)]
	public string? SHIPPINGZONE { get; set; }

	//WAREHOUSEFLAG - smallint - MaxLength 0
	[Column("WAREHOUSEFLAG")]
	public Int16? WAREHOUSEFLAG { get; set; }

	//TRACKINGSTATUS - smallint - MaxLength 0
	[Column("TRACKINGSTATUS")]
	public Int16? TRACKINGSTATUS { get; set; }

	//DUEDATE - datetime - MaxLength 0
	[Column("DUEDATE")]
	public DateTime? DUEDATE { get; set; }

	//DUETIME - varchar - MaxLength 8
	[Column("DUETIME")]
	[MaxLength(8)]
	public string? DUETIME { get; set; }

	//ORDEREDDATE - datetime - MaxLength 0
	[Column("ORDEREDDATE")]
	public DateTime? ORDEREDDATE { get; set; }

	//ORDEREDTIME - varchar - MaxLength 8
	[Column("ORDEREDTIME")]
	[MaxLength(8)]
	public string? ORDEREDTIME { get; set; }

	//CORRUGATEDDATE - datetime - MaxLength 0
	[Column("CORRUGATEDDATE")]
	public DateTime? CORRUGATEDDATE { get; set; }

	//CORRUGATEDTIME - varchar - MaxLength 8
	[Column("CORRUGATEDTIME")]
	[MaxLength(8)]
	public string? CORRUGATEDTIME { get; set; }

	//EARLYSTARTDATE - datetime - MaxLength 0
	[Column("EARLYSTARTDATE")]
	public DateTime? EARLYSTARTDATE { get; set; }

	//EARLYSTARTTIME - varchar - MaxLength 50
	[Column("EARLYSTARTTIME")]
	[MaxLength(50)]
	public string? EARLYSTARTTIME { get; set; }

	//LATECOMPLETEDATE - datetime - MaxLength 0
	[Column("LATECOMPLETEDATE")]
	public DateTime? LATECOMPLETEDATE { get; set; }

	//LATECOMPLETETIME - varchar - MaxLength 8
	[Column("LATECOMPLETETIME")]
	[MaxLength(8)]
	public string? LATECOMPLETETIME { get; set; }

	//ITEMSORDERED - int - MaxLength 0
	[Column("ITEMSORDERED")]
	public Int32? ITEMSORDERED { get; set; }

	//ITEMSTOMFG - int - MaxLength 0
	[Column("ITEMSTOMFG")]
	public Int32? ITEMSTOMFG { get; set; }

	//MINMFGQTY - int - MaxLength 0
	[Column("MINMFGQTY")]
	public Int32? MINMFGQTY { get; set; }

	//ITEMSTOINVENTORY - int - MaxLength 0
	[Column("ITEMSTOINVENTORY")]
	public Int32? ITEMSTOINVENTORY { get; set; }

	//ITEMSTOSHIP - int - MaxLength 0
	[Column("ITEMSTOSHIP")]
	public Int32? ITEMSTOSHIP { get; set; }

	//BLANKSREQUIRED - int - MaxLength 0
	[Column("BLANKSREQUIRED")]
	public Int32? BLANKSREQUIRED { get; set; }

	//BLANKSTOCORR - int - MaxLength 0
	[Column("BLANKSTOCORR")]
	public Int32? BLANKSTOCORR { get; set; }

	//BLANKSFROMINVENT - int - MaxLength 0
	[Column("BLANKSFROMINVENT")]
	public Int32? BLANKSFROMINVENT { get; set; }

	//BLANKSTOFINISH - int - MaxLength 0
	[Column("BLANKSTOFINISH")]
	public Int32? BLANKSTOFINISH { get; set; }

	//PROMISEDROUTING - smallint - MaxLength 0
	[Column("PROMISEDROUTING")]
	public Int16? PROMISEDROUTING { get; set; }

	//SPECIALINSTR - varchar - MaxLength 250
	[Column("SPECIALINSTR")]
	[MaxLength(250)]
	public string? SPECIALINSTR { get; set; }

	//DUEDATECODE - varchar - MaxLength 4
	[Column("DUEDATECODE")]
	[MaxLength(4)]
	public string? DUEDATECODE { get; set; }

	//HOLDREASONCODE - varchar - MaxLength 15
	[Column("HOLDREASONCODE")]
	[MaxLength(15)]
	public string? HOLDREASONCODE { get; set; }

	//BLANKSTOINVENT - int - MaxLength 0
	[Column("BLANKSTOINVENT")]
	public Int32? BLANKSTOINVENT { get; set; }

	//ORDERTYPE - int - MaxLength 0
	[Column("ORDERTYPE")]
	public Int32? ORDERTYPE { get; set; }

}
