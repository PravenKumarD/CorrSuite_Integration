using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("OPERSCOREINFO")]
public partial class OperScoreInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public int? TRANSACTIONINDEX { get; set; }

	//OPERATIONINDEX - smallint - MaxLength 0
	[Column("OPERATIONINDEX")]
	public int? OPERATIONINDEX { get; set; }

	//SCOREINDEX - smallint - MaxLength 0
	[Column("SCOREINDEX")]
	public int? SCOREINDEX { get; set; }

	//SCORETYPE - varchar - MaxLength 4
	[Column("SCORETYPE")]
	[MaxLength(4, ErrorMessage = "SCORETYPE cannot exceed 4 characters.")]
	public string? SCORETYPE { get; set; }

	//SCOREPOSITION - float - MaxLength 0
	[Column("SCOREPOSITION")]
	public double? SCOREPOSITION { get; set; }

	//SCOREPOLARITY - varchar - MaxLength 1
	[Column("SCOREPOLARITY")]
	[MaxLength(1, ErrorMessage = "SCOREPOLARITY cannot exceed 1 character.")]
	public string? SCOREPOLARITY { get; set; }

	//SCOREOFFSET - float - MaxLength 0
	[Column("SCOREOFFSET")]
	public double? SCOREOFFSET { get; set; }

}
