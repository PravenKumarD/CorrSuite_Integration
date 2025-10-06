using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("CONVERTINGOPINFO")]
public partial class ConvertingOpInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public int? TRANSACTIONINDEX { get; set; }

	//WORKCENTERID - varchar - MaxLength 6
	[Column("WORKCENTERID")]
	[MaxLength(20, ErrorMessage = "WORKCENTERID cannot exceed 20 characters.")]
	public string? WORKCENTERID { get; set; }

	//ROUTINGNO - smallint - MaxLength 0
	[Column("ROUTINGNO")]
	public int? ROUTINGNO { get; set; }

	//MANUFACTURINGSTAGE - smallint - MaxLength 0
	[Column("MANUFACTURINGSTAGE")]
	public int? MANUFACTURINGSTAGE { get; set; }

	//OPERATIONNO - smallint - MaxLength 0
	[Column("OPERATIONNO")]
	public int? OPERATIONNO { get; set; }

	//TASKNO - smallint - MaxLength 0
	[Column("TASKNO")]
	public int? TASKNO { get; set; }

	//PRINTINGDIEID1 - varchar - MaxLength 15
	[Column("PRINTINGDIEID1")]
	[MaxLength(15, ErrorMessage = "PRINTINGDIEID1 cannot exceed 15 characters.")]
	public string? PRINTINGDIEID1 { get; set; }

	//PRINTINGDIEID2 - varchar - MaxLength 15
	[Column("PRINTINGDIEID2")]
	[MaxLength(15, ErrorMessage = "PRINTINGDIEID2 cannot exceed 15 characters.")]
	public string? PRINTINGDIEID2 { get; set; }

	//PRINTINGDIEID3 - varchar - MaxLength 15
	[Column("PRINTINGDIEID3")]
	[MaxLength(15, ErrorMessage = "PRINTINGDIEID3 cannot exceed 15 characters.")]
	public string? PRINTINGDIEID3 { get; set; }

	//PRINTINGDIEID4 - varchar - MaxLength 15
	[Column("PRINTINGDIEID4")]
	[MaxLength(15, ErrorMessage = "PRINTINGDIEID4 cannot exceed 15 characters.")]
	public string? PRINTINGDIEID4 { get; set; }

	//PRINTINGDIEID5 - varchar - MaxLength 15
	[Column("PRINTINGDIEID5")]
	[MaxLength(15, ErrorMessage = "PRINTINGDIEID5 cannot exceed 15 characters.")]
	public string? PRINTINGDIEID5 { get; set; }

	//PRINTINGDIEID6 - varchar - MaxLength 15
	[Column("PRINTINGDIEID6")]
	[MaxLength(15, ErrorMessage = "PRINTINGDIEID6 cannot exceed 15 characters.")]
	public string? PRINTINGDIEID6 { get; set; }

	//PRINTINGDIEID7 - varchar - MaxLength 15
	[Column("PRINTINGDIEID7")]
	[MaxLength(15, ErrorMessage = "PRINTINGDIEID7 cannot exceed 15 characters.")]
	public string? PRINTINGDIEID7 { get; set; }

	//PRINTINGDIEID8 - varchar - MaxLength 15
	[Column("PRINTINGDIEID8")]
	[MaxLength(15, ErrorMessage = "PRINTINGDIEID8 cannot exceed 15 characters.")]
	public string? PRINTINGDIEID8 { get; set; }

	//CUTTINGDIEID - varchar - MaxLength 15
	[Column("CUTTINGDIEID")]
	[MaxLength(15, ErrorMessage = "CUTTINGDIEID cannot exceed 15 characters.")]
	public string? CUTTINGDIEID { get; set; }

	//COLORS1 - varchar - MaxLength 25
	[Column("COLORS1")]
	[MaxLength(25, ErrorMessage = "COLORS1 cannot exceed 25 characters.")]
	public string? COLORS1 { get; set; }

	//COLORS2 - varchar - MaxLength 25
	[Column("COLORS2")]
	[MaxLength(25, ErrorMessage = "COLORS2 cannot exceed 25 characters.")]
	public string? COLORS2 { get; set; }

	//COLORS3 - varchar - MaxLength 25
	[Column("COLORS3")]
	[MaxLength(25, ErrorMessage = "COLORS3 cannot exceed 25 characters.")]
	public string? COLORS3 { get; set; }

	//COLORS4 - varchar - MaxLength 25
	[Column("COLORS4")]
	[MaxLength(25, ErrorMessage = "COLORS4 cannot exceed 25 characters.")]
	public string? COLORS4 { get; set; }

	//COLORS5 - varchar - MaxLength 25
	[Column("COLORS5")]
	[MaxLength(25, ErrorMessage = "COLORS5 cannot exceed 25 characters.")]
	public string? COLORS5 { get; set; }

	//COLORS6 - varchar - MaxLength 25
	[Column("COLORS6")]
	[MaxLength(25, ErrorMessage = "COLORS6 cannot exceed 25 characters.")]
	public string? COLORS6 { get; set; }

	//COLORS7 - varchar - MaxLength 25
	[Column("COLORS7")]
	[MaxLength(25, ErrorMessage = "COLORS7 cannot exceed 25 characters.")]
	public string? COLORS7 { get; set; }

	//COLORS8 - varchar - MaxLength 40
	[Column("COLORS8")]
	[MaxLength(40, ErrorMessage = "COLORS8 cannot exceed 40 characters.")]
	public string? COLORS8 { get; set; }

	//NUMBEROUT - smallint - MaxLength 0
	[Column("NUMBEROUT")]
	public int? NUMBEROUT { get; set; }

	//NUMBERUPWIDTH - smallint - MaxLength 0
	[Column("NUMBERUPWIDTH")]
	public int? NUMBERUPWIDTH { get; set; }

	//NUMBERUPLENGTH - smallint - MaxLength 0
	[Column("NUMBERUPLENGTH")]
	public int? NUMBERUPLENGTH { get; set; }

	//INPUTWIDTH - float - MaxLength 0
	[Column("INPUTWIDTH")]
	public double? INPUTWIDTH { get; set; }

	//INPUTLENGTH - float - MaxLength 0
	[Column("INPUTLENGTH")]
	public double? INPUTLENGTH { get; set; }

	//INPUTMULTIPLIER - smallint - MaxLength 0
	[Column("INPUTMULTIPLIER")]
	public int? INPUTMULTIPLIER { get; set; }

	//RATECLASS - varchar - MaxLength 1
	[Column("RATECLASS")]
	[MaxLength(1, ErrorMessage = "RATECLASS cannot exceed 1 character.")]
	public string? RATECLASS { get; set; }

	//FIXEDRUNTIME - int - MaxLength 0
	[Column("FIXEDRUNTIME")]
	public int? FIXEDRUNTIME { get; set; }

	//CLASSARUNNINGRATE - int - MaxLength 0
	[Column("CLASSARUNNINGRATE")]
	public int? CLASSARUNNINGRATE { get; set; }

	//CLASSAPROJSETUP - int - MaxLength 0
	[Column("CLASSAPROJSETUP")]
	public int? CLASSAPROJSETUP { get; set; }

	//CLASSBRUNNINGRATE - int - MaxLength 0
	[Column("CLASSBRUNNINGRATE")]
	public int? CLASSBRUNNINGRATE { get; set; }

	//CLASSBPROJSETUP - int - MaxLength 0
	[Column("CLASSBPROJSETUP")]
	public int? CLASSBPROJSETUP { get; set; }

	//CLASSCRUNNINGRATE - int - MaxLength 0
	[Column("CLASSCRUNNINGRATE")]
	public int? CLASSCRUNNINGRATE { get; set; }

	//CLASSCPROJSETUP - int - MaxLength 0
	[Column("CLASSCPROJSETUP")]
	public int? CLASSCPROJSETUP { get; set; }

	//CLASSDRUNNINGRATE - int - MaxLength 0
	[Column("CLASSDRUNNINGRATE")]
	public int? CLASSDRUNNINGRATE { get; set; }

	//CLASSDPROJSETUP - int - MaxLength 0
	[Column("CLASSDPROJSETUP")]
	public int? CLASSDPROJSETUP { get; set; }

	//CLASSERUNNINGRATE - int - MaxLength 0
	[Column("CLASSERUNNINGRATE")]
	public int? CLASSERUNNINGRATE { get; set; }

	//CLASSEPROJSETUP - int - MaxLength 0
	[Column("CLASSEPROJSETUP")]
	public int? CLASSEPROJSETUP { get; set; }

	//POSTDELAY - int - MaxLength 0
	[Column("POSTDELAY")]
	public int? POSTDELAY { get; set; }

	//MAXDELAYDUR - int - MaxLength 0
	[Column("MAXDELAYDUR")]
	public int? MAXDELAYDUR { get; set; }

	//PREDELAY - int - MaxLength 0
	[Column("PREDELAY")]
	public int? PREDELAY { get; set; }

	//NUMBERIN - smallint - MaxLength 0
	[Column("NUMBERIN")]
	public int? NUMBERIN { get; set; }

	//SETUPCODE - varchar - MaxLength 40
	[Column("SETUPCODE")]
	[MaxLength(40, ErrorMessage = "SETUPCODE cannot exceed 40 characters.")]
	public string? SETUPCODE { get; set; }

	//TOOLING - varchar - MaxLength 15
	[Column("TOOLING")]
	[MaxLength(15, ErrorMessage = "TOOLING cannot exceed 15 characters.")]
	public string? TOOLING { get; set; }

	//NOTES - varchar - MaxLength 100
	[Column("NOTES")]
	[MaxLength(100, ErrorMessage = "NOTES cannot exceed 100 characters.")]
	public string? NOTES { get; set; }

	//BUNDLECOUNT - smallint - MaxLength 0
	[Column("BUNDLECOUNT")]
	public int? BUNDLECOUNT { get; set; }

	//STEPNO - numeric - MaxLength 0
	[Column("STEPNO")]
	public int? STEPNO { get; set; }

	// PRINTINGIDDEPTH1 - varchar - MaxLength 15
	[Column("PRINTINGIDDEPTH1")]
	[MaxLength(15, ErrorMessage = "PRINTINGIDDEPTH1 cannot exceed 15 characters.")]
	public string? PRINTINGIDDEPTH1 { get; set; }

	// CUTTINGDIEID2 - varchar - MaxLength 15
	[Column("CUTTINGDIEID2")]

	[MaxLength(15, ErrorMessage = "CUTTINGDIEID2 cannot exceed 15 characters.")]
	public string? CUTTINGDIEID2 { get; set; }

	// LAYOUTURL - varchar - MaxLength 255
	[Column("LAYOUTURL")]
	[MaxLength(255, ErrorMessage = "LAYOUTURL cannot exceed 255 characters.")]
	public string? LAYOUTURL { get; set; }

	// HANDHOLEINDICATOR - int - MaxLength 0
	[Column("HANDHOLEINDICATOR")]
	public int? HANDHOLEINDICATOR { get; set; }

	// QUALITY - varchar - MaxLength 255
	[Column("QUALITY")]
	[MaxLength(255, ErrorMessage = "QUALITY cannot exceed 255 characters.")]
	public string? QUALITY { get; set; }

	// PRINTDRAWINGID - varchar - MaxLength 255
	[Column("PRINTDRAWINGID")]
	[MaxLength(255, ErrorMessage = "PRINTDRAWINGID cannot exceed 255 characters.")]
	public string? PRINTDRAWINGID { get; set; }

}
