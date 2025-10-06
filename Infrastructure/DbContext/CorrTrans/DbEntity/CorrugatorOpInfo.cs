using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("CORRUGATOROPINFO")]
public partial class CorrugatorOpInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public int? TRANSACTIONINDEX { get; set; }

	//ROUTINGNO - smallint - MaxLength 0
	[Column("ROUTINGNO")]
	public Int16 ROUTINGNO { get; set; }

	//CORRCODE - varchar - MaxLength 6
	[Column("CORRCODE")]
	[MaxLength(6, ErrorMessage = "CORRCODE cannot exceed 6 characters.")]
	public string? CORRCODE { get; set; }

	//BLANKWIDTH - float - MaxLength 0
	[Column("BLANKWIDTH")]
	public double? BLANKWIDTH { get; set; }

	//BLANKLENGTH - float - MaxLength 0
	[Column("BLANKLENGTH")]
	public double? BLANKLENGTH { get; set; }

	//MAXOVERPERCENT - smallint - MaxLength 0
	[Column("MAXOVERPERCENT")]
	public Int16? MAXOVERPERCENT { get; set; }

	//STDOVERPERCENT - smallint - MaxLength 0
	[Column("STDOVERPERCENT")]
	public Int16? STDOVERPERCENT { get; set; }

	//UNDERPERCENT - smallint - MaxLength 0
	[Column("UNDERPERCENT")]
	public Int16? UNDERPERCENT { get; set; }

	//MINRUN - float - MaxLength 0
	[Column("MINRUN")]
	public double? MINRUN { get; set; }

	//PERUNIT - smallint - MaxLength 0
	[Column("PERUNIT")]
	public Int16? PERUNIT { get; set; }

	//MINOUT - smallint - MaxLength 0
	[Column("MINOUT")]
	public Int16? MINOUT { get; set; }

	//MAXOUT - smallint - MaxLength 0
	[Column("MAXOUT")]
	public Int16? MAXOUT { get; set; }

	//SPLITCODE - smallint - MaxLength 0
	[Column("SPLITCODE")]
	public Int16? SPLITCODE { get; set; }

	//KNIFE - smallint - MaxLength 0
	[Column("KNIFE")]
	public Int16? KNIFE { get; set; }

	//NOEDGE - smallint - MaxLength 0
	[Column("NOEDGE")]
	public Int16? NOEDGE { get; set; }

	//CLOSESCORE - smallint - MaxLength 0
	[Column("CLOSESCORE")]
	public Int16? CLOSESCORE { get; set; }

	//ROTATE - smallint - MaxLength 0
	[Column("ROTATE")]
	public Int16? ROTATE { get; set; }

	//CORRSPEED - float - MaxLength 0
	[Column("CORRSPEED")]
	public double? CORRSPEED { get; set; }

	//MINSIDETRIM - float - MaxLength 0
	[Column("MINSIDETRIM")]
	public double? MINSIDETRIM { get; set; }

	//MAXSIDETRIM - float - MaxLength 0
	[Column("MAXSIDETRIM")]
	public double? MAXSIDETRIM { get; set; }

	//MINLINEAL - float - MaxLength 0
	[Column("MINLINEAL")]
	public double? MINLINEAL { get; set; }

	//MAXSETUPS - smallint - MaxLength 0
	[Column("MAXSETUPS")]
	public Int16? MAXSETUPS { get; set; }

	//WIDTHASSIGN - float - MaxLength 0
	[Column("WIDTHASSIGN")]
	public double? WIDTHASSIGN { get; set; }

	//BLOCKCORR - smallint - MaxLength 0
	[Column("BLOCKCORR")]
	public Int16? BLOCKCORR { get; set; }

	//COMBINE - smallint - MaxLength 0
	[Column("COMBINE")]
	public Int16? COMBINE { get; set; }

	//FANFOLD - smallint - MaxLength 0
	[Column("FANFOLD")]
	public Int16? FANFOLD { get; set; }

	//MILLASSIGN - varchar - MaxLength 5
	[Column("MILLASSIGN")]
	[MaxLength(5, ErrorMessage = "MILLASSIGN cannot exceed 5 characters.")]
	public string? MILLASSIGN { get; set; }

	//UPGRADES - smallint - MaxLength 0
	[Column("UPGRADES")]
	public Int16? UPGRADES { get; set; }

	//SHYABLE - int - MaxLength 0
	[Column("SHYABLE")]
	public int? SHYABLE { get; set; }

	//MAXSHY - smallint - MaxLength 0
	[Column("MAXSHY")]
	public Int16? MAXSHY { get; set; }

	//STACKSPERPALLET - smallint - MaxLength 0
	[Column("STACKSPERPALLET")]
	public Int16? STACKSPERPALLET { get; set; }

	//STACKHEIGHT - float - MaxLength 0
	[Column("STACKHEIGHT")]
	public double? STACKHEIGHT { get; set; }

	//ROTATECODE - varchar - MaxLength 3
	[Column("ROTATECODE")]
	[MaxLength(3, ErrorMessage = "ROTATECODE cannot exceed 3 characters.")]
	public string? ROTATECODE { get; set; }

	//INVERTFLAG - varchar - MaxLength 1
	[Column("INVERTFLAG")]
	[MaxLength(1, ErrorMessage = "INVERTFLAG cannot exceed 1 character.")]
	public string? INVERTFLAG { get; set; }

	//CONVEYORINFO - varchar - MaxLength 25
	[Column("CONVEYORINFO")]
	[MaxLength(25, ErrorMessage = "CONVEYORINFO cannot exceed 25 characters.")]
	public string? CONVEYORINFO { get; set; }

	//FANFOLD_PERFORATION_LENGTH - float - MaxLength 0
	[Column("FANFOLD_PERFORATION_LENGTH")]
	public double? FANFOLD_PERFORATION_LENGTH { get; set; }

	//MARKCUTMODE - int - MaxLength 0
	[Column("MARKCUTMODE")]
	public int? MARKCUTMODE { get; set; }

	//PATTERNCODE - varchar - MaxLength 16
	[Column("PATTERNCODE")]
	[MaxLength(16, ErrorMessage = "PATTERNCODE cannot exceed 16 characters.")]
	public string? PATTERNCODE { get; set; }

	//MARKCUTMARKTYPE - int - MaxLength 0
	[Column("MARKCUTMARKTYPE")]
	public int? MARKCUTMARKTYPE { get; set; }

	//MARKCUTOFFSET - int - MaxLength 0
	[Column("MARKCUTOFFSET")]
	public int? MARKCUTOFFSET { get; set; }

	//CORRCOLOR1 - varchar - MaxLength 25
	[Column("CORRCOLOR1")]
	[MaxLength(25, ErrorMessage = "CORRCOLOR1 cannot exceed 25 characters.")]
	public string? CORRCOLOR1 { get; set; }

	//CORRPRINTDIEID1 - varchar - MaxLength 15
	[Column("CORRPRINTDIEID1")]
	[MaxLength(15, ErrorMessage = "CORRPRINTDIEID1 cannot exceed 15 characters.")]
	public string? CORRPRINTDIEID1 { get; set; }

	//SCOREGAPVALUE - int - MaxLength 0
	[Column("SCOREGAPVALUE")]
	public int? SCOREGAPVALUE { get; set; }

	//CORRUGATORINSTRUCTIONS - varchar - MaxLength 255
	[Column("CORRUGATORINSTRUCTIONS")]
	[MaxLength(255, ErrorMessage = "CORRUGATORINSTRUCTIONS cannot exceed 255 characters.")]
	public string? CORRUGATORINSTRUCTIONS { get; set; }

	//TARGETRUNSPEED - int - MaxLength 0
	[Column("TARGETRUNSPEED")]
	public int? TARGETRUNSPEED { get; set; }

	//BESTRUNSPEED - int - MaxLength 0
	[Column("BESTRUNSPEED")]
	public int? BESTRUNSPEED { get; set; }

	//AVERAGERUNSPEED - int - MaxLength 0
	[Column("AVERAGERUNSPEED")]
	public int? AVERAGERUNSPEED { get; set; }

	//CORRCOLOR2 - varchar - MaxLength 25
	[Column("CORRCOLOR2")]
	[MaxLength(25, ErrorMessage = "CORRCOLOR2 cannot exceed 25 characters.")]
	public string? CORRCOLOR2 { get; set; }

	//CORRPRINTDIE2 - varchar - MaxLength 25
	[Column("CORRPRINTDIE2")]
	[MaxLength(25, ErrorMessage = "CORRPRINTDIE2 cannot exceed 25 characters.")]
	public string? CORRPRINTDIE2 { get; set; }

	//STEPNO - numeric - MaxLength 0
	[Column("STEPNO")]
	public int? STEPNO { get; set; }

	// ALTSTACKRESTRICTED - varchar - MaxLength 1 (adjust as needed)
	[Column("ALTSTACKRESTRICTED")]
	[MaxLength(1, ErrorMessage = "ALTSTACKRESTRICTED cannot exceed 1 character.")]
	public string? ALTSTACKRESTRICTED { get; set; }

	// ALTSTACKPERPALLET - int - MaxLength 0 (adjust as needed)
	[Column("ALTSTACKPERPALLET")]
	public int? ALTSTACKPERPALLET { get; set; }

}
