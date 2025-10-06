using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("BUSTRANDEF")]
public partial class BusTranDef
{
	//TRANSACTIONTYPE - varchar - MaxLength 4
	[Column("TRANSACTIONTYPE")]
	[MaxLength(4)]
	public string? TRANSACTIONTYPE { get; set; }

	//TRANDEFINITION - varchar - MaxLength 25
	[Column("TRANDEFINITION")]
	[MaxLength(25)]
	public string? TRANDEFINITION { get; set; }

}
