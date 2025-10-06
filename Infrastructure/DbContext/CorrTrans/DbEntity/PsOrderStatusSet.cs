using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PSORDERSTATUSSET")]
public partial class PsOrderStatusSet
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

	//HOLDREASON - varchar - MaxLength 6
	[Column("HOLDREASON")]
	[MaxLength(6)]
	public string? HOLDREASON { get; set; }

	//HOLDUNTILDATE - datetime - MaxLength 0
	[Column("HOLDUNTILDATE")]
	public DateTime? HOLDUNTILDATE { get; set; }

	//HOLDUNTILTIME - varchar - MaxLength 6
	[Column("HOLDUNTILTIME")]
	[MaxLength(6)]
	public string? HOLDUNTILTIME { get; set; }

}
