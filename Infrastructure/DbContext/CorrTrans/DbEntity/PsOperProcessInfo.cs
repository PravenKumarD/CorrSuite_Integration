using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PSOPERPROCESSINFO")]
public partial class PsOperProcessInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//OPERATIONINDEX - smallint - MaxLength 0
	[Column("OPERATIONINDEX")]
	public Int16 OPERATIONINDEX { get; set; }

	//PROCESSCODE - varchar - MaxLength 4
	[Column("PROCESSCODE")]
	[MaxLength(4)]
	public string PROCESSCODE { get; set; }

	//PROCESSCOVERAGE - float - MaxLength 0
	[Column("PROCESSCOVERAGE")]
	public double? PROCESSCOVERAGE { get; set; }

}
