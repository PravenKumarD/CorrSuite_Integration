using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("CONVERTWASTE")]
public partial class ConvertWaste
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32? TRANSACTIONINDEX { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//WORKCENTERID - varchar - MaxLength 6
	[Column("WORKCENTERID")]
	[MaxLength(6)]
	public string? WORKCENTERID { get; set; }

	//ORDERID - varchar - MaxLength 15
	[Column("ORDERID")]
	[MaxLength(15)]
	public string? ORDERID { get; set; }

	//PARTID - varchar - MaxLength 3
	[Column("PARTID")]
	[MaxLength(3)]
	public string? PARTID { get; set; }

	//OPERATIONNO - smallint - MaxLength 0
	[Column("OPERATIONNO")]
	public Int16? OPERATIONNO { get; set; }

	//OPERATIONSPLITID - smallint - MaxLength 0
	[Column("OPERATIONSPLITID")]
	public Int16? OPERATIONSPLITID { get; set; }

	//WASTEWEIGHT - float - MaxLength 0
	[Column("WASTEWEIGHT")]
	public double? WASTEWEIGHT { get; set; }

	//WASTESHEETS - int - MaxLength 0
	[Column("WASTESHEETS")]
	public Int32? WASTESHEETS { get; set; }

	//WASTEREASON - varchar - MaxLength 20
	[Column("WASTEREASON")]
	[MaxLength(20)]
	public string? WASTEREASON { get; set; }

	//WASTECODE - varchar - MaxLength 6
	[Column("WASTECODE")]
	[MaxLength(6)]
	public string? WASTECODE { get; set; }

	//WASTECATEGORY - smallint - MaxLength 0
	[Column("WASTECATEGORY")]
	public Int16? WASTECATEGORY { get; set; }

	//SHIFTID - varchar - MaxLength 3
	[Column("SHIFTID")]
	[MaxLength(3)]
	public string? SHIFTID { get; set; }

	//TEAMID - varchar - MaxLength 3
	[Column("TEAMID")]
	[MaxLength(3)]
	public string? TEAMID { get; set; }

	//TEAMSIZE - smallint - MaxLength 0
	[Column("TEAMSIZE")]
	public Int16? TEAMSIZE { get; set; }

	//EVENTDATE - datetime - MaxLength 0
	[Column("EVENTDATE")]
	public DateTime? EVENTDATE { get; set; }

	//EVENTTIME - varchar - MaxLength 6
	[Column("EVENTTIME")]
	[MaxLength(6)]
	public string? EVENTTIME { get; set; }

	//OPERATIONLINK - int - MaxLength 0
	[Column("OPERATIONLINK")]
	public Int32? OPERATIONLINK { get; set; }

	//LASTEDITDATE - datetime - MaxLength 0
	[Column("LASTEDITDATE")]
	public DateTime? LASTEDITDATE { get; set; }

	//LASTEDITTIME - varchar - MaxLength 6
	[Column("LASTEDITTIME")]
	[MaxLength(6)]
	public string? LASTEDITTIME { get; set; }

}
