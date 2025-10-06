using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("ORDERSTATRPTTRAN")]
public partial class OrderStatRptTran
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32? TRANSACTIONINDEX { get; set; }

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

	//PARENTORDERID - varchar - MaxLength 15
	[Column("PARENTORDERID")]
	[MaxLength(15)]
	public string? PARENTORDERID { get; set; }

	//PARENTPARTID - varchar - MaxLength 3
	[Column("PARENTPARTID")]
	[MaxLength(3)]
	public string? PARENTPARTID { get; set; }

	//EVENTDATE - datetime - MaxLength 0
	[Column("EVENTDATE")]
	public DateTime? EVENTDATE { get; set; }

	//EVENTTIME - varchar - MaxLength 6
	[Column("EVENTTIME")]
	[MaxLength(6)]
	public string? EVENTTIME { get; set; }

	//TOTALSCHEDQTY - int - MaxLength 0
	[Column("TOTALSCHEDQTY")]
	public Int32? TOTALSCHEDQTY { get; set; }

	//STATUSDESCRIPTION - varchar - MaxLength 32
	[Column("STATUSDESCRIPTION")]
	[MaxLength(32)]
	public string? STATUSDESCRIPTION { get; set; }

}
