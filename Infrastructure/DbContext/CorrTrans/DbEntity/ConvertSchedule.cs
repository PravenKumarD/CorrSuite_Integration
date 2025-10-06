using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("CONVERTSCHEDULE")]
public partial class ConvertSchedule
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
	public string WORKCENTERID { get; set; }

	//SEQUENCENO - smallint - MaxLength 0
	[Column("SEQUENCENO")]
	public Int16 SEQUENCENO { get; set; }

	//ORDERID - varchar - MaxLength 15
	[Column("ORDERID")]
	[MaxLength(15)]
	public string ORDERID { get; set; }

	//PARTID - varchar - MaxLength 3
	[Column("PARTID")]
	[MaxLength(3)]
	public string? PARTID { get; set; }

	//OPERATIONNO - smallint - MaxLength 0
	[Column("OPERATIONNO")]
	public Int16 OPERATIONNO { get; set; }

	//OPERATIONSPLITID - smallint - MaxLength 0
	[Column("OPERATIONSPLITID")]
	public Int16? OPERATIONSPLITID { get; set; }

	//SETUPSTARTDATE - datetime - MaxLength 0
	[Column("SETUPSTARTDATE")]
	public DateTime SETUPSTARTDATE { get; set; }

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
	public DateTime RUNENDDATE { get; set; }

	//RUNENDTIME - varchar - MaxLength 6
	[Column("RUNENDTIME")]
	[MaxLength(6)]
	public string? RUNENDTIME { get; set; }

	//QUANTITYIN - int - MaxLength 0
	[Column("QUANTITYIN")]
	public Int32 QUANTITYIN { get; set; }

	//COMPLETEINDICATOR - varchar - MaxLength 1
	[Column("COMPLETEINDICATOR")]
	[MaxLength(1)]
	public string COMPLETEINDICATOR { get; set; }

	//INPUTSHEETWIDTH - float - MaxLength 0
	[Column("INPUTSHEETWIDTH")]
	public double? INPUTSHEETWIDTH { get; set; }

	//INPUTSHEETLENGTH - float - MaxLength 0
	[Column("INPUTSHEETLENGTH")]
	public double? INPUTSHEETLENGTH { get; set; }

	//NUMBEROUT - int - MaxLength 0
	[Column("NUMBEROUT")]
	public Int32? NUMBEROUT { get; set; }

	//NUMBERIN - int - MaxLength 0
	[Column("NUMBERIN")]
	public Int32? NUMBERIN { get; set; }

	//ORIGWORKCENTERID - varchar - MaxLength 6
	[Column("ORIGWORKCENTERID")]
	[MaxLength(6)]
	public string? ORIGWORKCENTERID { get; set; }

}
