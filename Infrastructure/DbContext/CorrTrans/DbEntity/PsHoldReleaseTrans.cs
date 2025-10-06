using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PS_HOLDRELEASETRANS")]
public partial class PsHoldReleaseTrans
{
	//TransactionIndex - int - MaxLength 0
	[Column("TransactionIndex")]
	public Int32 TransactionIndex { get; set; }

	//EventDateTime - datetime - MaxLength 0
	[Column("EventDateTime")]
	public DateTime? EventDateTime { get; set; }

	//EventTime - varchar - MaxLength 6
	[Column("EventTime")]
	[MaxLength(6)]
	public string? EventTime { get; set; }

	//Action1 - varchar - MaxLength 6
	[Column("Action1")]
	[MaxLength(6)]
	public string? Action1 { get; set; }

}
