using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("WORKCENTERCALENDARTTRAN")]
public partial class WorkCenterCalendarTran
{
	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//WORKCENTERID - varchar - MaxLength 6
	[Column("WORKCENTERID")]
	[MaxLength(6)]
	public string? WORKCENTERID { get; set; }

	//STARTDATETIME - datetime - MaxLength 0
	[Column("STARTDATETIME")]
	public DateTime? STARTDATETIME { get; set; }

	//STARTTIME - varchar - MaxLength 6
	[Column("STARTTIME")]
	[MaxLength(6)]
	public string? STARTTIME { get; set; }

	//ENDDATETIME - datetime - MaxLength 0
	[Column("ENDDATETIME")]
	public DateTime? ENDDATETIME { get; set; }

	//ENDTIME - varchar - MaxLength 6
	[Column("ENDTIME")]
	[MaxLength(6)]
	public string? ENDTIME { get; set; }

	//SCHEDULEDDOWNCODE - int - MaxLength 0
	[Column("SCHEDULEDDOWNCODE")]
	public Int32? SCHEDULEDDOWNCODE { get; set; }

}
