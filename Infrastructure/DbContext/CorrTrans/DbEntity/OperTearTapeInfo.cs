using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("OPERTEARTAPEINFO")]
public partial class OperTearTapeInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public int? TRANSACTIONINDEX { get; set; }

	//OPERATIONINDEX - int - MaxLength 0
	[Column("OPERATIONINDEX")]
	public int? OPERATIONINDEX { get; set; }

	//TEARTAPEINDEX - int - MaxLength 0
	[Column("TEARTAPEINDEX")]
	public int? TEARTAPEINDEX { get; set; }

	//TEARTAPETYPE - int - MaxLength 0
	[Column("TEARTAPETYPE")]
	public int? TEARTAPETYPE { get; set; }

	//TEARTAPEDESCRIPTION - varchar - MaxLength 50
	[Column("TEARTAPEDESCRIPTION")]
	[MaxLength(50, ErrorMessage = "TEARTAPEDESCRIPTION cannot exceed 50 characters.")]
	public string? TEARTAPEDESCRIPTION { get; set; }

	//TEARTAPEPOSITION - float - MaxLength 0
	[Column("TEARTAPEPOSITION")]
	public double? TEARTAPEPOSITION { get; set; }

}
