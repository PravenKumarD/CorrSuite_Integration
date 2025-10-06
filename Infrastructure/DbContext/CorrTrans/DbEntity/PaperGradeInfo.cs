using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PAPERGRADEINFO")]
public partial class PaperGradeInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public int? TRANSACTIONINDEX { get; set; }

	//PAPERGRADEID - varchar - MaxLength 12
	[Column("PAPERGRADEID")]
	[MaxLength(20, ErrorMessage = "PAPERGRADEID cannot exceed 20 characters.")]
	public string? PAPERGRADEID { get; set; }

	//PAPERDESCRIPTION - varchar - MaxLength 50
	[Column("PAPERDESCRIPTION")]
	[MaxLength(50, ErrorMessage = "PAPERDESCRIPTION cannot exceed 50 characters.")]
	public string? PAPERDESCRIPTION { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10, ErrorMessage = "PLANTID cannot exceed 10 characters.")]
	public string? PLANTID { get; set; }

	//CALIPER - float - MaxLength 0
	[Column("CALIPER")]
	public double? CALIPER { get; set; }

	//WEIGHTPERAREA - float - MaxLength 0
	[Column("WEIGHTPERAREA")]
	public double? WEIGHTPERAREA { get; set; }

	//AVGLINEALPERROLL - float - MaxLength 0
	[Column("AVGLINEALPERROLL")]
	public double? AVGLINEALPERROLL { get; set; }

	//STDCOSTPERAREA - float - MaxLength 0
	[Column("STDCOSTPERAREA")]
	public double? STDCOSTPERAREA { get; set; }

	//MAXRUNSPEED - float - MaxLength 0
	[Column("MAXRUNSPEED")]
	public double? MAXRUNSPEED { get; set; }

	//COLOR - varchar - MaxLength 20
	[Column("COLOR")]
	[MaxLength(20, ErrorMessage = "COLOR cannot exceed 20 characters.")]
	public string? COLOR { get; set; }

	//PAPERTYPE - varchar - MaxLength 20
	[Column("PAPERTYPE")]
	public int? PAPERTYPE { get; set; }

	//CERTIFICATIONCODES - varchar - MaxLength 100
	[Column("CERTIFICATIONCODES")]
	[MaxLength(255, ErrorMessage = "CERTIFICATIONCODES cannot exceed 255 characters.")]
	public string? CERTIFICATIONCODES { get; set; }

}
