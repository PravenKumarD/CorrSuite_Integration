using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("STYLETOSETUPCODE")]
public partial class StyleToSetupCode
{
	//STYLECODELINK - int - MaxLength 0
	[Column("STYLECODELINK")]
	public Int32 STYLECODELINK { get; set; }

	//STYLECODE - varchar - MaxLength 30
	[Column("STYLECODE")]
	[MaxLength(30)]
	public string STYLECODE { get; set; }

	//SETUPCODE1 - varchar - MaxLength 6
	[Column("SETUPCODE1")]
	[MaxLength(6)]
	public string? SETUPCODE1 { get; set; }

	//SETUPCODE2 - varchar - MaxLength 6
	[Column("SETUPCODE2")]
	[MaxLength(6)]
	public string? SETUPCODE2 { get; set; }

	//SETUPCODE3 - varchar - MaxLength 6
	[Column("SETUPCODE3")]
	[MaxLength(6)]
	public string? SETUPCODE3 { get; set; }

	//SETUPCODE4 - varchar - MaxLength 6
	[Column("SETUPCODE4")]
	[MaxLength(6)]
	public string? SETUPCODE4 { get; set; }

	//SETUPCODE5 - varchar - MaxLength 6
	[Column("SETUPCODE5")]
	[MaxLength(6)]
	public string? SETUPCODE5 { get; set; }

	//SETUPCODE6 - varchar - MaxLength 6
	[Column("SETUPCODE6")]
	[MaxLength(6)]
	public string? SETUPCODE6 { get; set; }

	//SETUPCODE7 - varchar - MaxLength 6
	[Column("SETUPCODE7")]
	[MaxLength(6)]
	public string? SETUPCODE7 { get; set; }

	//SETUPCODE8 - varchar - MaxLength 6
	[Column("SETUPCODE8")]
	[MaxLength(6)]
	public string? SETUPCODE8 { get; set; }

}
