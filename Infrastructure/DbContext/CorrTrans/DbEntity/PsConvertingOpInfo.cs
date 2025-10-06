using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PSCONVERTINGOPINFO")]
public partial class PsConvertingOpInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//WORKCENTERID - varchar - MaxLength 6
	[Column("WORKCENTERID")]
	[MaxLength(6)]
	public string WORKCENTERID { get; set; }

	//ROUTINGNO - smallint - MaxLength 0
	[Column("ROUTINGNO")]
	public Int16 ROUTINGNO { get; set; }

	//MANUFACTURINGSTAGE - smallint - MaxLength 0
	[Column("MANUFACTURINGSTAGE")]
	public Int16 MANUFACTURINGSTAGE { get; set; }

	//OPERATIONNO - smallint - MaxLength 0
	[Column("OPERATIONNO")]
	public Int16 OPERATIONNO { get; set; }

	//TASKNO - smallint - MaxLength 0
	[Column("TASKNO")]
	public Int16 TASKNO { get; set; }

	//PRINTINGDIEID1 - varchar - MaxLength 15
	[Column("PRINTINGDIEID1")]
	[MaxLength(15)]
	public string? PRINTINGDIEID1 { get; set; }

	//PRINTINGDIEID2 - varchar - MaxLength 15
	[Column("PRINTINGDIEID2")]
	[MaxLength(15)]
	public string? PRINTINGDIEID2 { get; set; }

	//PRINTINGDIEID3 - varchar - MaxLength 15
	[Column("PRINTINGDIEID3")]
	[MaxLength(15)]
	public string? PRINTINGDIEID3 { get; set; }

	//PRINTINGDIEID4 - varchar - MaxLength 15
	[Column("PRINTINGDIEID4")]
	[MaxLength(15)]
	public string? PRINTINGDIEID4 { get; set; }

	//PRINTINGDIEID5 - varchar - MaxLength 15
	[Column("PRINTINGDIEID5")]
	[MaxLength(15)]
	public string? PRINTINGDIEID5 { get; set; }

	//PRINTINGDIEID6 - varchar - MaxLength 15
	[Column("PRINTINGDIEID6")]
	[MaxLength(15)]
	public string? PRINTINGDIEID6 { get; set; }

	//PRINTINGDIEID7 - varchar - MaxLength 15
	[Column("PRINTINGDIEID7")]
	[MaxLength(15)]
	public string? PRINTINGDIEID7 { get; set; }

	//PRINTINGDIEID8 - varchar - MaxLength 15
	[Column("PRINTINGDIEID8")]
	[MaxLength(15)]
	public string? PRINTINGDIEID8 { get; set; }

	//CUTTINGDIEID - varchar - MaxLength 15
	[Column("CUTTINGDIEID")]
	[MaxLength(15)]
	public string? CUTTINGDIEID { get; set; }

	//COLORS1 - varchar - MaxLength 25
	[Column("COLORS1")]
	[MaxLength(25)]
	public string? COLORS1 { get; set; }

	//COLORS2 - varchar - MaxLength 25
	[Column("COLORS2")]
	[MaxLength(25)]
	public string? COLORS2 { get; set; }

	//COLORS3 - varchar - MaxLength 25
	[Column("COLORS3")]
	[MaxLength(25)]
	public string? COLORS3 { get; set; }

	//COLORS4 - varchar - MaxLength 25
	[Column("COLORS4")]
	[MaxLength(25)]
	public string? COLORS4 { get; set; }

	//COLORS5 - varchar - MaxLength 25
	[Column("COLORS5")]
	[MaxLength(25)]
	public string? COLORS5 { get; set; }

	//COLORS6 - varchar - MaxLength 25
	[Column("COLORS6")]
	[MaxLength(25)]
	public string? COLORS6 { get; set; }

	//COLORS7 - varchar - MaxLength 25
	[Column("COLORS7")]
	[MaxLength(25)]
	public string? COLORS7 { get; set; }

	//COLORS8 - varchar - MaxLength 40
	[Column("COLORS8")]
	[MaxLength(40)]
	public string? COLORS8 { get; set; }

	//NUMBEROUT - smallint - MaxLength 0
	[Column("NUMBEROUT")]
	public Int16? NUMBEROUT { get; set; }

	//NUMBERUPWIDTH - smallint - MaxLength 0
	[Column("NUMBERUPWIDTH")]
	public Int16? NUMBERUPWIDTH { get; set; }

	//NUMBERUPLENGTH - smallint - MaxLength 0
	[Column("NUMBERUPLENGTH")]
	public Int16? NUMBERUPLENGTH { get; set; }

	//INPUTWIDTH - float - MaxLength 0
	[Column("INPUTWIDTH")]
	public double? INPUTWIDTH { get; set; }

	//INPUTLENGTH - float - MaxLength 0
	[Column("INPUTLENGTH")]
	public double? INPUTLENGTH { get; set; }

	//INPUTMULTIPLIER - smallint - MaxLength 0
	[Column("INPUTMULTIPLIER")]
	public Int16? INPUTMULTIPLIER { get; set; }

	//RATECLASS - varchar - MaxLength 1
	[Column("RATECLASS")]
	[MaxLength(1)]
	public string? RATECLASS { get; set; }

	//FIXEDRUNTIME - int - MaxLength 0
	[Column("FIXEDRUNTIME")]
	public Int32? FIXEDRUNTIME { get; set; }

	//CLASSARUNNINGRATE - int - MaxLength 0
	[Column("CLASSARUNNINGRATE")]
	public Int32? CLASSARUNNINGRATE { get; set; }

	//CLASSAPROJSETUP - int - MaxLength 0
	[Column("CLASSAPROJSETUP")]
	public Int32? CLASSAPROJSETUP { get; set; }

	//CLASSBRUNNINGRATE - int - MaxLength 0
	[Column("CLASSBRUNNINGRATE")]
	public Int32? CLASSBRUNNINGRATE { get; set; }

	//CLASSBPROJSETUP - int - MaxLength 0
	[Column("CLASSBPROJSETUP")]
	public Int32? CLASSBPROJSETUP { get; set; }

	//CLASSCRUNNINGRATE - int - MaxLength 0
	[Column("CLASSCRUNNINGRATE")]
	public Int32? CLASSCRUNNINGRATE { get; set; }

	//CLASSCPROJSETUP - int - MaxLength 0
	[Column("CLASSCPROJSETUP")]
	public Int32? CLASSCPROJSETUP { get; set; }

	//CLASSDRUNNINGRATE - int - MaxLength 0
	[Column("CLASSDRUNNINGRATE")]
	public Int32? CLASSDRUNNINGRATE { get; set; }

	//CLASSDPROJSETUP - int - MaxLength 0
	[Column("CLASSDPROJSETUP")]
	public Int32? CLASSDPROJSETUP { get; set; }

	//CLASSERUNNINGRATE - int - MaxLength 0
	[Column("CLASSERUNNINGRATE")]
	public Int32? CLASSERUNNINGRATE { get; set; }

	//CLASSEPROJSETUP - int - MaxLength 0
	[Column("CLASSEPROJSETUP")]
	public Int32? CLASSEPROJSETUP { get; set; }

	//POSTDELAY - int - MaxLength 0
	[Column("POSTDELAY")]
	public Int32? POSTDELAY { get; set; }

	//MAXDELAYDUR - int - MaxLength 0
	[Column("MAXDELAYDUR")]
	public Int32? MAXDELAYDUR { get; set; }

	//PREDELAY - int - MaxLength 0
	[Column("PREDELAY")]
	public Int32? PREDELAY { get; set; }

	//NUMBERIN - smallint - MaxLength 0
	[Column("NUMBERIN")]
	public Int16? NUMBERIN { get; set; }

	//SETUPCODE - varchar - MaxLength 40
	[Column("SETUPCODE")]
	[MaxLength(40)]
	public string? SETUPCODE { get; set; }

	//TOOLING - varchar - MaxLength 15
	[Column("TOOLING")]
	[MaxLength(15)]
	public string? TOOLING { get; set; }

	//NOTES - varchar - MaxLength 100
	[Column("NOTES")]
	[MaxLength(100)]
	public string? NOTES { get; set; }

	//BUNDLECOUNT - smallint - MaxLength 0
	[Column("BUNDLECOUNT")]
	public Int16? BUNDLECOUNT { get; set; }

}
