using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PSOPERSCOREINFO")]
public partial class PsOperScoreInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//OPERATIONINDEX - smallint - MaxLength 0
	[Column("OPERATIONINDEX")]
	public Int16 OPERATIONINDEX { get; set; }

	//SCOREINDEX - smallint - MaxLength 0
	[Column("SCOREINDEX")]
	public Int16 SCOREINDEX { get; set; }

	//SCORETYPE - varchar - MaxLength 4
	[Column("SCORETYPE")]
	[MaxLength(4)]
	public string? SCORETYPE { get; set; }

	//SCOREPOSITION - float - MaxLength 0
	[Column("SCOREPOSITION")]
	public double? SCOREPOSITION { get; set; }

	//SCOREPOLARITY - varchar - MaxLength 1
	[Column("SCOREPOLARITY")]
	[MaxLength(1)]
	public string? SCOREPOLARITY { get; set; }

	//SCOREOFFSET - float - MaxLength 0
	[Column("SCOREOFFSET")]
	public double? SCOREOFFSET { get; set; }

}
