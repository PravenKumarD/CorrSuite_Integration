using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("ORDERSTATUSRPT")]
public partial class OrderStatusRpt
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

	//ORDERSTATUS - int - MaxLength 0
	[Column("ORDERSTATUS")]
	public Int32? ORDERSTATUS { get; set; }

}
