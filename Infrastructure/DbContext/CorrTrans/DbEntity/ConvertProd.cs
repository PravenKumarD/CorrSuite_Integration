using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("CONVERTPROD")]
public partial class ConvertProd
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

	//SETUPSTARTDATE - datetime - MaxLength 0
	[Column("SETUPSTARTDATE")]
	public DateTime? SETUPSTARTDATE { get; set; }

	//SETUPSTARTTIME - varchar - MaxLength 6
	[Column("SETUPSTARTTIME")]
	[MaxLength(6)]
	public string? SETUPSTARTTIME { get; set; }

	//SETUPENDDATE - datetime - MaxLength 0
	[Column("SETUPENDDATE")]
	public DateTime? SETUPENDDATE { get; set; }

	//SETUPENDTIME - varchar - MaxLength 6
	[Column("SETUPENDTIME")]
	[MaxLength(6)]
	public string? SETUPENDTIME { get; set; }

	//RUNSTARTDATE - datetime - MaxLength 0
	[Column("RUNSTARTDATE")]
	public DateTime? RUNSTARTDATE { get; set; }

	//RUNSTARTTIME - varchar - MaxLength 6
	[Column("RUNSTARTTIME")]
	[MaxLength(6)]
	public string? RUNSTARTTIME { get; set; }

	//RUNENDDATE - datetime - MaxLength 0
	[Column("RUNENDDATE")]
	public DateTime? RUNENDDATE { get; set; }

	//RUNENDTIME - varchar - MaxLength 6
	[Column("RUNENDTIME")]
	[MaxLength(6)]
	public string? RUNENDTIME { get; set; }

	//SETUPTOTAL - int - MaxLength 0
	[Column("SETUPTOTAL")]
	public Int32? SETUPTOTAL { get; set; }

	//RUNTOTAL - int - MaxLength 0
	[Column("RUNTOTAL")]
	public Int32? RUNTOTAL { get; set; }

	//GOODQUANTITY - int - MaxLength 0
	[Column("GOODQUANTITY")]
	public Int32? GOODQUANTITY { get; set; }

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

	//INPUTSHEETWIDTH - float - MaxLength 0
	[Column("INPUTSHEETWIDTH")]
	public double? INPUTSHEETWIDTH { get; set; }

	//INPUTSHEETLENGTH - float - MaxLength 0
	[Column("INPUTSHEETLENGTH")]
	public double? INPUTSHEETLENGTH { get; set; }

	//NUMBEROUT - smallint - MaxLength 0
	[Column("NUMBEROUT")]
	public Int16? NUMBEROUT { get; set; }

	//NUMBERIN - smallint - MaxLength 0
	[Column("NUMBERIN")]
	public Int16? NUMBERIN { get; set; }

	//COMPLETEINDICATOR - varchar - MaxLength 1
	[Column("COMPLETEINDICATOR")]
	[MaxLength(1)]
	public string? COMPLETEINDICATOR { get; set; }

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

	//ORIGWORKCENTERID - varchar - MaxLength 6
	[Column("ORIGWORKCENTERID")]
	[MaxLength(6)]
	public string? ORIGWORKCENTERID { get; set; }

	//SCHEDWORKCENTERID - varchar - MaxLength 6
	[Column("SCHEDWORKCENTERID")]
	[MaxLength(6)]
	public string? SCHEDWORKCENTERID { get; set; }

	//PRODUCTIONDATE - smalldatetime - MaxLength 0
	[Column("PRODUCTIONDATE")]
	public DateTime? PRODUCTIONDATE { get; set; }

	//REVIEWEDFLAG - int - MaxLength 0
	[Column("REVIEWEDFLAG")]
	public Int32? REVIEWEDFLAG { get; set; }

	//SCHEDWORKCENTER - varchar - MaxLength 6
	[Column("SCHEDWORKCENTER")]
	[MaxLength(6)]
	public string? SCHEDWORKCENTER { get; set; }

}
