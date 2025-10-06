using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("ROLLSTOCKINVTRAN")]
public partial class RollStockInvTran
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32? TRANSACTIONINDEX { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//PAPERGRADE - varchar - MaxLength 12
	[Column("PAPERGRADE")]
	[MaxLength(12)]
	public string? PAPERGRADE { get; set; }

	//WIDTH - float - MaxLength 0
	[Column("WIDTH")]
	public double? WIDTH { get; set; }

	//LINEAL - float - MaxLength 0
	[Column("LINEAL")]
	public double? LINEAL { get; set; }

	//ROLLS - int - MaxLength 0
	[Column("ROLLS")]
	public Int32? ROLLS { get; set; }

	//COST - float - MaxLength 0
	[Column("COST")]
	public double? COST { get; set; }

}
