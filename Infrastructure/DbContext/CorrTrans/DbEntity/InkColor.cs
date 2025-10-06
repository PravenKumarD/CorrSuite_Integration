using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("INKCOLOR")]
public partial class InkColor
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//PLANTCOLORCODE - varchar - MaxLength 10
	[Column("PLANTCOLORCODE")]
	[MaxLength(10)]
	public string PLANTCOLORCODE { get; set; }

	//PSCOLORCODE - int - MaxLength 0
	[Column("PSCOLORCODE")]
	public Int32? PSCOLORCODE { get; set; }

}
