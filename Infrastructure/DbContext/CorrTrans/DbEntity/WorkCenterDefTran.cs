using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("WORKCENTERDEFTRAN")]
public partial class WorkCenterDefTran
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

	//WCDESCRIPTION - varchar - MaxLength 20
	[Column("WCDESCRIPTION")]
	[MaxLength(20)]
	public string? WCDESCRIPTION { get; set; }

	//SETUPDURATION - int - MaxLength 0
	[Column("SETUPDURATION")]
	public Int32? SETUPDURATION { get; set; }

	//RUNNINGRATE - int - MaxLength 0
	[Column("RUNNINGRATE")]
	public Int32? RUNNINGRATE { get; set; }

	//MAXCOLORS - int - MaxLength 0
	[Column("MAXCOLORS")]
	public Int32? MAXCOLORS { get; set; }

	//PREOPERATIONDELAY - int - MaxLength 0
	[Column("PREOPERATIONDELAY")]
	public Int32? PREOPERATIONDELAY { get; set; }

	//POSTOPERATIONDELAY - int - MaxLength 0
	[Column("POSTOPERATIONDELAY")]
	public Int32? POSTOPERATIONDELAY { get; set; }

}
