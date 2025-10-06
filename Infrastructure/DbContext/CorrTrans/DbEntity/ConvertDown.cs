using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("CONVERTDOWN")]
public partial class ConvertDown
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

	//DOWNTIMEREASON - varchar - MaxLength 20
	[Column("DOWNTIMEREASON")]
	[MaxLength(20)]
	public string? DOWNTIMEREASON { get; set; }

	//DOWNTIMEREASONCODE - varchar - MaxLength 6
	[Column("DOWNTIMEREASONCODE")]
	[MaxLength(6)]
	public string? DOWNTIMEREASONCODE { get; set; }

	//SHIFTID - varchar - MaxLength 3
	[Column("SHIFTID")]
	[MaxLength(3)]
	public string? SHIFTID { get; set; }

	//TEAMID - varchar - MaxLength 6
	[Column("TEAMID")]
	[MaxLength(6)]
	public string? TEAMID { get; set; }

	//TEAMSIZE - smallint - MaxLength 0
	[Column("TEAMSIZE")]
	public Int16? TEAMSIZE { get; set; }

	//STARTDATE - datetime - MaxLength 0
	[Column("STARTDATE")]
	public DateTime? STARTDATE { get; set; }

	//STARTTIME - varchar - MaxLength 6
	[Column("STARTTIME")]
	[MaxLength(6)]
	public string? STARTTIME { get; set; }

	//ENDDATE - datetime - MaxLength 0
	[Column("ENDDATE")]
	public DateTime? ENDDATE { get; set; }

	//ENDTIME - varchar - MaxLength 6
	[Column("ENDTIME")]
	[MaxLength(6)]
	public string? ENDTIME { get; set; }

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
