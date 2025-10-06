using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("TOOLING")]
public partial class Tooling
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//TOOLINGID - varchar - MaxLength 50
	[Column("TOOLINGID")]
	[MaxLength(50)]
	public string TOOLINGID { get; set; }

	//TOOLINGSTATUS - int - MaxLength 0
	[Column("TOOLINGSTATUS")]
	public Int32 TOOLINGSTATUS { get; set; }

	//AVAILABLEDATE - datetime - MaxLength 0
	[Column("AVAILABLEDATE")]
	public DateTime AVAILABLEDATE { get; set; }

	//TOOLINGTYPE - int - MaxLength 0
	[Column("TOOLINGTYPE")]
	public Int32? TOOLINGTYPE { get; set; }

	//IMPRESSIONCOUNT - int - MaxLength 0
	[Column("IMPRESSIONCOUNT")]
	public Int32 IMPRESSIONCOUNT { get; set; }

	//IMPRESSIONEXPECTED - int - MaxLength 0
	[Column("IMPRESSIONEXPECTED")]
	public Int32 IMPRESSIONEXPECTED { get; set; }

}
