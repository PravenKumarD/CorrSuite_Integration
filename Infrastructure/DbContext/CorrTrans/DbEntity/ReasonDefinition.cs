using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("REASONDEFINITION")]
public partial class ReasonDefinition
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//WORKCENTERID - varchar - MaxLength 6
	[Column("WORKCENTERID")]
	[MaxLength(6)]
	public string? WORKCENTERID { get; set; }

	//REASONCODE - varchar - MaxLength 6
	[Column("REASONCODE")]
	[MaxLength(6)]
	public string REASONCODE { get; set; }

	//REASONDESCRIPTION - varchar - MaxLength 20
	[Column("REASONDESCRIPTION")]
	[MaxLength(20)]
	public string REASONDESCRIPTION { get; set; }

}
