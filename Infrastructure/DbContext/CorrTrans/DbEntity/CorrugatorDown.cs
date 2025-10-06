using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("CORRUGATORDOWN")]
public partial class CorrugatorDown
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32? TRANSACTIONINDEX { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//CORRCODE - varchar - MaxLength 6
	[Column("CORRCODE")]
	[MaxLength(6)]
	public string? CORRCODE { get; set; }

	//SETUPID - varchar - MaxLength 20
	[Column("SETUPID")]
	[MaxLength(20)]
	public string? SETUPID { get; set; }

	//DOWNTIMEREASON - varchar - MaxLength 20
	[Column("DOWNTIMEREASON")]
	[MaxLength(20)]
	public string? DOWNTIMEREASON { get; set; }

	//DOWNTIMEREASONCODE - varchar - MaxLength 6
	[Column("DOWNTIMEREASONCODE")]
	[MaxLength(6)]
	public string? DOWNTIMEREASONCODE { get; set; }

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

	//SHIFTID - varchar - MaxLength 4
	[Column("SHIFTID")]
	[MaxLength(4)]
	public string? SHIFTID { get; set; }

	//TEAMID - varchar - MaxLength 6
	[Column("TEAMID")]
	[MaxLength(6)]
	public string? TEAMID { get; set; }

	//TEAMSIZE - smallint - MaxLength 0
	[Column("TEAMSIZE")]
	public Int16? TEAMSIZE { get; set; }

	//ENDTIME - varchar - MaxLength 6
	[Column("ENDTIME")]
	[MaxLength(6)]
	public string? ENDTIME { get; set; }

	//LASTEDITDATE - datetime - MaxLength 0
	[Column("LASTEDITDATE")]
	public DateTime? LASTEDITDATE { get; set; }

	//LASTEDITTIME - varchar - MaxLength 6
	[Column("LASTEDITTIME")]
	[MaxLength(6)]
	public string? LASTEDITTIME { get; set; }
	
	//CORRUGATORDOWNLINK - int
	[Column("CORRUGATORDOWNLINK")]
	public int? CORRUGATORDOWNLINK { get; set; }

	//IS_SLOW_RUN - int
	[Column("IS_SLOW_RUN")]
	public int? IS_SLOW_RUN { get; set; }

	//NOTES - varchar
	[Column("NOTES")]
	public string? NOTES { get; set; }

	//SETUPLINK - int
	[Column("SETUPLINK")]
	public int? SETUPLINK { get; set; }

	//PRODUCTIONDATE - datetime
	[Column("PRODUCTIONDATE")]
	public DateTime? PRODUCTIONDATE { get; set; }

	//SEGMENTNO - int
	[Column("SEGMENTNO")]
	public int? SEGMENTNO { get; set; }

	//ACTIVESHIFT - int
	[Column("ACTIVESHIFT")]
	public int? ACTIVESHIFT { get; set; }

	//IN_SETUP - int
	[Column("IN_SETUP")]
	public int? IN_SETUP { get; set; }

	//IS_PLANNED - int
	[Column("IS_PLANNED")]
	public int? IS_PLANNED { get; set; }

	//SHIFTSTARTDATETIME - datetime
	[Column("SHIFTSTARTDATETIME")]
	public DateTime? SHIFTSTARTDATETIME { get; set; }

	//SHIFTENDDATETIME - datetime
	[Column("SHIFTENDDATETIME")]
	public DateTime? SHIFTENDDATETIME { get; set; }

	//DOWNCATEGORY - smallint
	[Column("DOWNCATEGORY")]
	public short? DOWNCATEGORY { get; set; }

}
