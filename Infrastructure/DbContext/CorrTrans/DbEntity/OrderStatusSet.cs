using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("ORDERSTATUSSET")]
public partial class OrderStatusSet
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//ORDERID - varchar - MaxLength 30
	[Column("ORDERID")]
	[MaxLength(30, ErrorMessage = "ORDERID cannot exceed 30 characters.")]
	public string? ORDERID { get; set; }

	//PARTID - varchar - MaxLength 3
	[Column("PARTID")]
	[MaxLength(3, ErrorMessage = "PARTID cannot exceed 3 characters.")]
	public string? PARTID { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10, ErrorMessage = "PLANTID cannot exceed 10 characters.")]
	public string? PLANTID { get; set; }

	//HOLDREASON - varchar - MaxLength 6
	[Column("HOLDREASON")]
	[MaxLength(6, ErrorMessage = "HOLDREASON cannot exceed 6 characters.")]
	public string? HOLDREASON { get; set; }

	//HOLDUNTILDATE - datetime - MaxLength 0
	[Column("HOLDUNTILDATE")]
	public DateTime? HOLDUNTILDATE { get; set; }

	//HOLDUNTILTIME - varchar - MaxLength 6
	[Column("HOLDUNTILTIME")]
	[MaxLength(6, ErrorMessage = "HOLDUNTILTIME cannot exceed 6 characters.")]
	public string? HOLDUNTILTIME { get; set; }

	//SHEETBOARDPO - varchar - MaxLength 35
	[Column("SHEETBOARDPO")]
	[MaxLength(35, ErrorMessage = "SHEETBOARDPO cannot exceed 35 characters.")]
	public string? SHEETBOARDPO { get; set; }

	//SUPPLIERORDERID - varchar - MaxLength 35
	[Column("SUPPLIERORDERID")]
	[MaxLength(35, ErrorMessage = "SUPPLIERORDERID cannot exceed 35 characters.")]
	public string? SUPPLIERORDERID { get; set; }

	//SHEETSRECEIVED - int - MaxLength 0
	[Column("SHEETSRECEIVED")]
	public Int32? SHEETSRECEIVED { get; set; }

	//PARENTORDERID - varchar - MaxLength 15
	[Column("PARENTORDERID")]
	[MaxLength(30, ErrorMessage = "PARENTORDERID cannot exceed 30 characters.")]
	public string? PARENTORDERID { get; set; }

	//PARENTPARTID - varchar - MaxLength 3
	[Column("PARENTPARTID")]
	[MaxLength(3, ErrorMessage = "PARENTPARTID cannot exceed 3 characters.")]
	public string? PARENTPARTID { get; set; }

	//COMPONENTQTY - int - MaxLength 0
	[Column("COMPONENTQTY")]
	public Int32? COMPONENTQTY { get; set; }

	//STEPNO - float - MaxLength 0
	[Column("STEPNO")]
	public double? STEPNO { get; set; }

	//OPERATIONNO - int - MaxLength 0
	[Column("OPERATIONNO")]
	public Int32? OPERATIONNO { get; set; }

	[Column("INVONHAND")]
	public Int32? INVONHAND{get;set;}

	[Column("INVALLOCATED")]
	public Int32? INVALLOCATED{get;set;}

	[Column("NEXTRELEASE")]
	public DateTime? NEXTRELEASE{get;set;}

	[Column("SHIPMENTIDENTIFIER")]
	[MaxLength(30, ErrorMessage = "SHIPMENTIDENTIFIER cannot exceed 30 characters.")]
	public string? SHIPMENTIDENTIFIER{get;set;}

	[Column("TRAILERID")]
	[MaxLength(30, ErrorMessage = "TRAILERID cannot exceed 30 characters.")]
	public string? TRAILERID{get;set;}

	[Column("LOCATION")]
	[MaxLength(30, ErrorMessage = "LOCATION cannot exceed 30 characters.")]
	public string? LOCATION{get;set;}

	[Column("SHEETSHIPPED")]
	public Int32? SHEETSHIPPED{get;set;}
}
