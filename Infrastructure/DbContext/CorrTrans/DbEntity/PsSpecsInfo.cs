using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PSSPECS_INFO")]
public partial class PsSpecsInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//INTERNALSPECID - varchar - MaxLength 15
	[Column("INTERNALSPECID")]
	[MaxLength(15)]
	public string? INTERNALSPECID { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//CUSTWASTE - smallint - MaxLength 0
	[Column("CUSTWASTE")]
	public Int16? CUSTWASTE { get; set; }

	//PROJWASTE - smallint - MaxLength 0
	[Column("PROJWASTE")]
	public Int16? PROJWASTE { get; set; }

	//SPECIALINSTR - varchar - MaxLength 255
	[Column("SPECIALINSTR")]
	[MaxLength(255)]
	public string? SPECIALINSTR { get; set; }

	//STACKFLAG - smallint - MaxLength 0
	[Column("STACKFLAG")]
	public Int16? STACKFLAG { get; set; }

	//ITEMWIDTH - float - MaxLength 0
	[Column("ITEMWIDTH")]
	public double? ITEMWIDTH { get; set; }

	//ITEMLENGTH - float - MaxLength 0
	[Column("ITEMLENGTH")]
	public double? ITEMLENGTH { get; set; }

	//ITEMDEPTH - float - MaxLength 0
	[Column("ITEMDEPTH")]
	public double? ITEMDEPTH { get; set; }

	//GRADEID - varchar - MaxLength 30
	[Column("GRADEID")]
	[MaxLength(30)]
	public string? GRADEID { get; set; }

	//JOINING - varchar - MaxLength 3
	[Column("JOINING")]
	[MaxLength(3)]
	public string? JOINING { get; set; }

	//PANELCOUNT - smallint - MaxLength 0
	[Column("PANELCOUNT")]
	public Int16? PANELCOUNT { get; set; }

	//SLOTCOUNT - smallint - MaxLength 0
	[Column("SLOTCOUNT")]
	public Int16? SLOTCOUNT { get; set; }

	//FLUTE - varchar - MaxLength 3
	[Column("FLUTE")]
	[MaxLength(3)]
	public string? FLUTE { get; set; }

	//STYLECODE - varchar - MaxLength 30
	[Column("STYLECODE")]
	[MaxLength(30)]
	public string? STYLECODE { get; set; }

	//PARTID - varchar - MaxLength 3
	[Column("PARTID")]
	[MaxLength(3)]
	public string? PARTID { get; set; }

	//NUMBERCOLORS - int - MaxLength 0
	[Column("NUMBERCOLORS")]
	public Int32? NUMBERCOLORS { get; set; }

	//NUMBEROUT - smallint - MaxLength 0
	[Column("NUMBEROUT")]
	public Int16? NUMBEROUT { get; set; }

	//NUMBERIN - smallint - MaxLength 0
	[Column("NUMBERIN")]
	public Int16? NUMBERIN { get; set; }

	//NUMBERUPWIDTH - smallint - MaxLength 0
	[Column("NUMBERUPWIDTH")]
	public Int16? NUMBERUPWIDTH { get; set; }

	//NUMBERUPLENGTH - smallint - MaxLength 0
	[Column("NUMBERUPLENGTH")]
	public Int16? NUMBERUPLENGTH { get; set; }

	//CUTTINGDIEID - varchar - MaxLength 15
	[Column("CUTTINGDIEID")]
	[MaxLength(15)]
	public string? CUTTINGDIEID { get; set; }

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

	//CAD_DRAWING_ID - varchar - MaxLength 80
	[Column("CAD_DRAWING_ID")]
	[MaxLength(80)]
	public string? CAD_DRAWING_ID { get; set; }

}
