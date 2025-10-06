using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("PSTRANSACTION")]
public partial class PsTransaction
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//EVENTDATETIME - datetime - MaxLength 0
	[Column("EVENTDATETIME")]
	public DateTime? EVENTDATETIME { get; set; }

	//EVENTTIME - varchar - MaxLength 14
	[Column("EVENTTIME")]
	[MaxLength(14)]
	public string? EVENTTIME { get; set; }

	//ACTION1 - varchar - MaxLength 6
	[Column("ACTION1")]
	[MaxLength(6)]
	public string? ACTION1 { get; set; }
	
	[Column("PROCESSED")]
	public int? PROCESSED { get; set; }

}
