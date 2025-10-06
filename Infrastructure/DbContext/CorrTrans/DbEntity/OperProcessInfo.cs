using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("OPERPROCESSINFO")]
public partial class OperProcessInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public int? TRANSACTIONINDEX { get; set; }

	//OPERATIONINDEX - smallint - MaxLength 0
	[Column("OPERATIONINDEX")]
	public int? OPERATIONINDEX { get; set; }

	//PROCESSCODE - varchar - MaxLength 4
	[Column("PROCESSCODE")]
	[MaxLength(4, ErrorMessage = "PROCESSCODE cannot exceed 4 characters.")]
	public string? PROCESSCODE { get; set; }

	//PROCESSCOVERAGE - float - MaxLength 0
	[Column("PROCESSCOVERAGE")]
	public double? PROCESSCOVERAGE { get; set; }

	//PROCESSDESCRIPTION - varchar - MaxLength 50
	[Column("PROCESSDESCRIPTION")]
	[MaxLength(50, ErrorMessage = "PROCESSDESCRIPTION cannot exceed 50 characters.")]
	public string? PROCESSDESCRIPTION { get; set; }

}
