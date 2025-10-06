using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("INKCOLORDEFTRAN")]
public partial class InkColorDefTran
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32? TRANSACTIONINDEX { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10, ErrorMessage = "PLANTID cannot exceed 10 characters.")]
	public string? PLANTID { get; set; }

	//PLANTCOLORCODE - varchar - MaxLength 10
	[Column("PLANTCOLORCODE")]
	[MaxLength(10, ErrorMessage = "PLANTCOLORCODE cannot exceed 10 characters.")]
	public string? PLANTCOLORCODE { get; set; }

	//PLANTCOLORDESC - varchar - MaxLength 20
	[Column("PLANTCOLORDESC")]
	[MaxLength(20, ErrorMessage = "PLANTCOLORDESC cannot exceed 20 characters.")]
	public string? PLANTCOLORDESC { get; set; }

	//PSCOLORCODE - int - MaxLength 0
	[Column("PSCOLORCODE")]
	public Int32? PSCOLORCODE { get; set; }

	//CTIHUECODE - int - MaxLength 0
	[Column("CTIHUECODE")]
	public Int32? CTIHUECODE { get; set; }

	//CTISHADECODE - int - MaxLength 0
	[Column("CTISHADECODE")]
	public Int32? CTISHADECODE { get; set; }

}
