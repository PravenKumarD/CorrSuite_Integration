using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PSCORRUGATOROPINFO")]
public partial class PsCorrugatorOpInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//ROUTINGNO - smallint - MaxLength 0
	[Column("ROUTINGNO")]
	public Int16 ROUTINGNO { get; set; }

	//CORRCODE - varchar - MaxLength 6
	[Column("CORRCODE")]
	[MaxLength(6)]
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
	[MaxLength(5)]
	public string? MILLASSIGN { get; set; }

	//UPGRADES - smallint - MaxLength 0
	[Column("UPGRADES")]
	public Int16? UPGRADES { get; set; }

	//SHYABLE - int - MaxLength 0
	[Column("SHYABLE")]
	public Int32? SHYABLE { get; set; }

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
	[MaxLength(3)]
	public string? ROTATECODE { get; set; }

	//INVERTFLAG - varchar - MaxLength 1
	[Column("INVERTFLAG")]
	[MaxLength(1)]
	public string? INVERTFLAG { get; set; }

	//CONVEYORINFO - varchar - MaxLength 25
	[Column("CONVEYORINFO")]
	[MaxLength(25)]
	public string? CONVEYORINFO { get; set; }

}
