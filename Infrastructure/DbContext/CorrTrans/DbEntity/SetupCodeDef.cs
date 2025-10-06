using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("SETUPCODEDEF")]
public partial class SetupCodeDef
{
	//SETUPCODEDEFLINK - int - MaxLength 0
	[Column("SETUPCODEDEFLINK")]
	public Int32 SETUPCODEDEFLINK { get; set; }

	//SUBFIELDDESC - varchar - MaxLength 30
	[Column("SUBFIELDDESC")]
	[MaxLength(30)]
	public string? SUBFIELDDESC { get; set; }

	//SUBFIELDNAME - varchar - MaxLength 10
	[Column("SUBFIELDNAME")]
	[MaxLength(10)]
	public string? SUBFIELDNAME { get; set; }

	//STARTPOSITION - int - MaxLength 0
	[Column("STARTPOSITION")]
	public Int32? STARTPOSITION { get; set; }

	//ACTUALLENGTH - int - MaxLength 0
	[Column("ACTUALLENGTH")]
	public Int32? ACTUALLENGTH { get; set; }

}
