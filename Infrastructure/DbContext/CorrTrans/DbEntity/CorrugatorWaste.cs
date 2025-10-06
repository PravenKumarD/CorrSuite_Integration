using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("CORRUGATORWASTE")]
public partial class CorrugatorWaste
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

	//WASTELINEAL - float - MaxLength 0
	[Column("WASTELINEAL")]
	public double? WASTELINEAL { get; set; }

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

	//BOARDWIDTH - float - MaxLength 0
	[Column("BOARDWIDTH")]
	public double? BOARDWIDTH { get; set; }

	//GRADEID - varchar - MaxLength 30
	[Column("GRADEID")]
	[MaxLength(30)]
	public string? GRADEID { get; set; }

	//LINER1 - varchar - MaxLength 12
	[Column("LINER1")]
	[MaxLength(12)]
	public string? LINER1 { get; set; }

	//LINER1WIDTH - float - MaxLength 0
	[Column("LINER1WIDTH")]
	public double? LINER1WIDTH { get; set; }

	//MEDIUM1 - varchar - MaxLength 12
	[Column("MEDIUM1")]
	[MaxLength(12)]
	public string? MEDIUM1 { get; set; }

	//MEDIUM1WIDTH - float - MaxLength 0
	[Column("MEDIUM1WIDTH")]
	public double? MEDIUM1WIDTH { get; set; }

	//LINER2 - varchar - MaxLength 12
	[Column("LINER2")]
	[MaxLength(12)]
	public string? LINER2 { get; set; }

	//LINER2WIDTH - float - MaxLength 0
	[Column("LINER2WIDTH")]
	public double? LINER2WIDTH { get; set; }

	//MEDIUM2 - varchar - MaxLength 12
	[Column("MEDIUM2")]
	[MaxLength(12)]
	public string? MEDIUM2 { get; set; }

	//MEDIUM2WIDTH - float - MaxLength 0
	[Column("MEDIUM2WIDTH")]
	public double? MEDIUM2WIDTH { get; set; }

	//LINER3 - varchar - MaxLength 12
	[Column("LINER3")]
	[MaxLength(12)]
	public string? LINER3 { get; set; }

	//LINER3WIDTH - float - MaxLength 0
	[Column("LINER3WIDTH")]
	public double? LINER3WIDTH { get; set; }

	//MEDIUM3 - varchar - MaxLength 12
	[Column("MEDIUM3")]
	[MaxLength(12)]
	public string? MEDIUM3 { get; set; }

	//MEDIUM3WIDTH - float - MaxLength 0
	[Column("MEDIUM3WIDTH")]
	public double? MEDIUM3WIDTH { get; set; }

	//LINER4 - varchar - MaxLength 12
	[Column("LINER4")]
	[MaxLength(12)]
	public string? LINER4 { get; set; }

	//LINER4WIDTH - float - MaxLength 0
	[Column("LINER4WIDTH")]
	public double? LINER4WIDTH { get; set; }

	//EVENTDATETIME - datetime - MaxLength 0
	[Column("EVENTDATETIME")]
	public DateTime? EVENTDATETIME { get; set; }

	//EVENTTIME - varchar - MaxLength 6
	[Column("EVENTTIME")]
	[MaxLength(6)]
	public string? EVENTTIME { get; set; }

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

	//LASTEDITDATE - datetime - MaxLength 0
	[Column("LASTEDITDATE")]
	public DateTime? LASTEDITDATE { get; set; }

	//LASTEDITTIME - varchar - MaxLength 6
	[Column("LASTEDITTIME")]
	[MaxLength(6)]
	public string? LASTEDITTIME { get; set; }

	//wastereasoncode - varchar - MaxLength 6
	[Column("wastereasoncode")]
	[MaxLength(6)]
	public string? wastereasoncode { get; set; }

	//EVENTDATE - datetime - MaxLength 0
	[Column("EVENTDATE")]
	public DateTime? EVENTDATE { get; set; }
	
	[Column("SETUPLINK")]
	public Int32? SETUPLINK { get; set; }

	[Column("PRODUCTIONDATE")]
	public DateTime? PRODUCTIONDATE { get; set; }

	[Column("STEPNO")]
	public double? STEPNO { get; set; }

	[Column("SEGMENTNO")]
	public Int32? SEGMENTNO { get; set; }

}
