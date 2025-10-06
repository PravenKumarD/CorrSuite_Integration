using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("SPECS_INFO")]
public partial class SpecsInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public int? TRANSACTIONINDEX { get; set; }

	//INTERNALSPECID - varchar - MaxLength 100
	[Column("INTERNALSPECID")]
	[MaxLength(100, ErrorMessage = "INTERNALSPECID cannot exceed 100 characters.")]
	public string? INTERNALSPECID { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10, ErrorMessage = "PLANTID cannot exceed 10 characters.")]
	public string? PLANTID { get; set; }

	//CUSTWASTE - int - MaxLength 0
	[Column("CUSTWASTE")]
	public int? CUSTWASTE { get; set; }

	//PROJWASTE - int - MaxLength 0
	[Column("PROJWASTE")]
	public int? PROJWASTE { get; set; }

	//SPECIALINSTR - varchar - MaxLength 255
	[Column("SPECIALINSTR")]
	[MaxLength(255, ErrorMessage = "SPECIALINSTR cannot exceed 255 characters.")]
	public string? SPECIALINSTR { get; set; }

	//STACKFLAG - int - MaxLength 0
	[Column("STACKFLAG")]
	public int? STACKFLAG { get; set; }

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
	[MaxLength(30, ErrorMessage = "GRADEID cannot exceed 30 characters.")]
	public string? GRADEID { get; set; }

	//JOINING - varchar - MaxLength 3
	[Column("JOINING")]
	[MaxLength(3, ErrorMessage = "JOINING cannot exceed 3 characters.")]
	public string? JOINING { get; set; }

	//PANELCOUNT - int - MaxLength 0
	[Column("PANELCOUNT")]
	public int? PANELCOUNT { get; set; }

	//SLOTCOUNT - int - MaxLength 0
	[Column("SLOTCOUNT")]
	public int? SLOTCOUNT { get; set; }

	//FLUTE - varchar - MaxLength 3
	[Column("FLUTE")]
	[MaxLength(3, ErrorMessage = "FLUTE cannot exceed 3 characters.")]
	public string? FLUTE { get; set; }

	//STYLECODE - varchar - MaxLength 30
	[Column("STYLECODE")]
	[MaxLength(30, ErrorMessage = "STYLECODE cannot exceed 30 characters.")]
	public string? STYLECODE { get; set; }

	//PARTID - varchar - MaxLength 3
	[Column("PARTID")]
	[MaxLength(3, ErrorMessage = "PARTID cannot exceed 3 characters.")]
	public string? PARTID { get; set; }

	//NUMBERCOLORS - int - MaxLength 0
	[Column("NUMBERCOLORS")]
	public int? NUMBERCOLORS { get; set; }

	//NUMBEROUT - int - MaxLength 0
	[Column("NUMBEROUT")]
	public int? NUMBEROUT { get; set; }

	//NUMBERIN - int - MaxLength 0
	[Column("NUMBERIN")]
	public int? NUMBERIN { get; set; }

	//NUMBERUPWIDTH - int - MaxLength 0
	[Column("NUMBERUPWIDTH")]
	public int? NUMBERUPWIDTH { get; set; }

	//NUMBERUPLENGTH - int - MaxLength 0
	[Column("NUMBERUPLENGTH")]
	public int? NUMBERUPLENGTH { get; set; }

	//CUTTINGDIEID - varchar - MaxLength 15
	[Column("CUTTINGDIEID")]
	[MaxLength(15, ErrorMessage = "CUTTINGDIEID cannot exceed 15 characters.")]
	public string? CUTTINGDIEID { get; set; }

	//PRINTINGDIEID1 to PRINTINGDIEID8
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

	//CAD_DRAWING_ID - varchar - MaxLength 80
	[Column("CAD_DRAWING_ID")]
	[MaxLength(80, ErrorMessage = "CAD_DRAWING_ID cannot exceed 80 characters.")]
	public string? CAD_DRAWING_ID { get; set; }

	//CUSTOMERSPECID - varchar - MaxLength 250
	[Column("CUSTOMERSPECID")]
	[MaxLength(250, ErrorMessage = "CUSTOMERSPECID cannot exceed 250 characters.")]
	public string? CUSTOMERSPECID { get; set; }

	//CUSTOMERSPECDESCRIPTION - varchar - MaxLength 250
	[Column("CUSTOMERSPECDESCRIPTION")]
	[MaxLength(250, ErrorMessage = "CUSTOMERSPECDESCRIPTION cannot exceed 250 characters.")]
	public string? CUSTOMERSPECDESCRIPTION { get; set; }

	//AUXJOINING - varchar - MaxLength 6
	[Column("AUXJOINING")]
	[MaxLength(6, ErrorMessage = "AUXJOINING cannot exceed 6 characters.")]
	public string? AUXJOINING { get; set; }

	//ITEMWEIGHT - float - MaxLength 0
	[Column("ITEMWEIGHT")]
	public double? ITEMWEIGHT { get; set; }

	// ITEMAREA - float - MaxLength 0
	[Column("ITEMAREA")]
	public double? ITEMAREA { get; set; }

	// PRINTINGIDDEPTH1 - varchar - MaxLength 15
	[Column("PRINTINGIDDEPTH1")]
	public double? PRINTINGIDDEPTH1 { get; set; }

	// PRINT_DRAWING_ID - varchar - MaxLength 80
	[Column("PRINT_DRAWING_ID")]
	[MaxLength(255, ErrorMessage = "PRINT_DRAWING_ID cannot exceed 255 characters.")]
	public string? PRINT_DRAWING_ID { get; set; }

	//WEIGHTPERPIECE - float - MaxLength 0
	[Column("WEIGHTPERPIECE")]
	public double? WEIGHTPERPIECE { get; set; }

	//INKCOVERAGE1-8 - int - MaxLength 0
	[Column("INKCOVERAGE1")]
	public int? INKCOVERAGE1 { get; set; }
	[Column("INKCOVERAGE2")]
	public int? INKCOVERAGE2 { get; set; }
	[Column("INKCOVERAGE3")]
	public int? INKCOVERAGE3 { get; set; }
	[Column("INKCOVERAGE4")]
	public int? INKCOVERAGE4 { get; set; }
	[Column("INKCOVERAGE5")]
	public int? INKCOVERAGE5 { get; set; }
	[Column("INKCOVERAGE6")]
	public int? INKCOVERAGE6 { get; set; }
	[Column("INKCOVERAGE7")]
	public int? INKCOVERAGE7 { get; set; }
	[Column("INKCOVERAGE8")]
	public int? INKCOVERAGE8 { get; set; }
}
