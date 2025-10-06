using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("TOOLINGOPINFO")]
public partial class ToolingOpInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//ROUTINGNO - smallint - MaxLength 0
	[Column("ROUTINGNO")]
	public Int16 ROUTINGNO { get; set; }

	//OPERATIONNO - int - MaxLength 0
	[Column("OPERATIONNO")]
	public Int32 OPERATIONNO { get; set; }

	//TOOLINGID - varchar - MaxLength 50
	[Column("TOOLINGID")]
	[MaxLength(50)]
	public string TOOLINGID { get; set; }

	//TOOLINGSTATUS - int - MaxLength 0
	[Column("TOOLINGSTATUS")]
	public Int32? TOOLINGSTATUS { get; set; }

}
