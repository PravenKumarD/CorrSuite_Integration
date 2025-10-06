using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PSTRANDEF")]
public partial class PsTranDef
{
	//TRANSACTIONTYPE - varchar - MaxLength 4
	[Column("TRANSACTIONTYPE")]
	[MaxLength(4)]
	public string? TRANSACTIONTYPE { get; set; }

	//TRANDEFINITION - varchar - MaxLength 30
	[Column("TRANDEFINITION")]
	[MaxLength(30)]
	public string? TRANDEFINITION { get; set; }

}
