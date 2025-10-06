using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("AORS_ORDERS_DETAILS_V")]
public partial class AorsOrdersDetailsV
{
	//Expr2 - smallint - MaxLength 0
	[Column("Expr2")]
	public Int16? Expr2 { get; set; }

	//Expr3 - varchar - MaxLength 6
	[Column("Expr3")]
	[MaxLength(6)]
	public string Expr3 { get; set; }

	//Expr4 - varchar - MaxLength 10
	[Column("Expr4")]
	[MaxLength(10)]
	public string? Expr4 { get; set; }

	//Expr5 - varchar - MaxLength 15
	[Column("Expr5")]
	[MaxLength(15)]
	public string Expr5 { get; set; }

	//Expr6 - datetime - MaxLength 0
	[Column("Expr6")]
	public DateTime? Expr6 { get; set; }

	//Expr7 - varchar - MaxLength 6
	[Column("Expr7")]
	[MaxLength(6)]
	public string? Expr7 { get; set; }

	//Expr8 - varchar - MaxLength 30
	[Column("Expr8")]
	[MaxLength(30)]
	public string? Expr8 { get; set; }

	//Expr9 - datetime - MaxLength 0
	[Column("Expr9")]
	public DateTime? Expr9 { get; set; }

	//Expr10 - varchar - MaxLength 10
	[Column("Expr10")]
	[MaxLength(10)]
	public string? Expr10 { get; set; }

	//Expr11 - int - MaxLength 0
	[Column("Expr11")]
	public Int32 Expr11 { get; set; }

	//Expr12 - int - MaxLength 0
	[Column("Expr12")]
	public Int32? Expr12 { get; set; }

	//Expr13 - int - MaxLength 0
	[Column("Expr13")]
	public Int32? Expr13 { get; set; }

	//Expr14 - varchar - MaxLength 15
	[Column("Expr14")]
	[MaxLength(15)]
	public string? Expr14 { get; set; }

	//Expr15 - varchar - MaxLength 30
	[Column("Expr15")]
	[MaxLength(30)]
	public string? Expr15 { get; set; }

	//Expr16 - varchar - MaxLength 3
	[Column("Expr16")]
	[MaxLength(3)]
	public string? Expr16 { get; set; }

	//Expr17 - smallint - MaxLength 0
	[Column("Expr17")]
	public Int16? Expr17 { get; set; }

	//Expr18 - smallint - MaxLength 0
	[Column("Expr18")]
	public Int16 Expr18 { get; set; }

	//Expr19 - varchar - MaxLength 6
	[Column("Expr19")]
	[MaxLength(6)]
	public string? Expr19 { get; set; }

	//Expr20 - float - MaxLength 0
	[Column("Expr20")]
	public double? Expr20 { get; set; }

	//Expr21 - smallint - MaxLength 0
	[Column("Expr21")]
	public Int16? Expr21 { get; set; }

	//WORKCENTERID - varchar - MaxLength 6
	[Column("WORKCENTERID")]
	[MaxLength(6)]
	public string WORKCENTERID { get; set; }

	//ROUTINGNO - smallint - MaxLength 0
	[Column("ROUTINGNO")]
	public Int16 ROUTINGNO { get; set; }

	//OPERATIONNO - smallint - MaxLength 0
	[Column("OPERATIONNO")]
	public Int16 OPERATIONNO { get; set; }

	//NUMBEROUT - smallint - MaxLength 0
	[Column("NUMBEROUT")]
	public Int16? NUMBEROUT { get; set; }

	//CLASSARUNNINGRATE - int - MaxLength 0
	[Column("CLASSARUNNINGRATE")]
	public Int32? CLASSARUNNINGRATE { get; set; }

	//NUMBERIN - smallint - MaxLength 0
	[Column("NUMBERIN")]
	public Int16? NUMBERIN { get; set; }

}
