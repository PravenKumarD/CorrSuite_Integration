using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("check_download_oracle_job")]
public partial class CheckDownloadOracleJob
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//EVENTDATETIME - datetime - MaxLength 0
	[Column("EVENTDATETIME")]
	public DateTime? EVENTDATETIME { get; set; }

	//ACTION1 - varchar - MaxLength 6
	[Column("ACTION1")]
	[MaxLength(6)]
	public string ACTION1 { get; set; }

	//ORDERID - varchar - MaxLength 15
	[Column("ORDERID")]
	[MaxLength(15)]
	public string? ORDERID { get; set; }

	//INTERNALSPECID - varchar - MaxLength 15
	[Column("INTERNALSPECID")]
	[MaxLength(15)]
	public string? INTERNALSPECID { get; set; }

	//SHEETSPERLOAD - int - MaxLength 0
	[Column("SHEETSPERLOAD")]
	public Int32? SHEETSPERLOAD { get; set; }

	//ITEMSPERLOAD - int - MaxLength 0
	[Column("ITEMSPERLOAD")]
	public Int32? ITEMSPERLOAD { get; set; }

	//STACKINGPATTERN - varchar - MaxLength 12
	[Column("STACKINGPATTERN")]
	[MaxLength(12)]
	public string? STACKINGPATTERN { get; set; }

	//WORKCENTERID - varchar - MaxLength 6
	[Column("WORKCENTERID")]
	[MaxLength(6)]
	public string? WORKCENTERID { get; set; }

	//ROUTINGNO - smallint - MaxLength 0
	[Column("ROUTINGNO")]
	public Int16? ROUTINGNO { get; set; }

	//OPERATIONNO - smallint - MaxLength 0
	[Column("OPERATIONNO")]
	public Int16? OPERATIONNO { get; set; }

	//CORRCODE - varchar - MaxLength 6
	[Column("CORRCODE")]
	[MaxLength(6)]
	public string? CORRCODE { get; set; }

	//PROCESSCODE - varchar - MaxLength 4
	[Column("PROCESSCODE")]
	[MaxLength(4)]
	public string? PROCESSCODE { get; set; }

	//Expr1 - smallint - MaxLength 0
	[Column("Expr1")]
	public Int16? Expr1 { get; set; }

	//SCOREINDEX - smallint - MaxLength 0
	[Column("SCOREINDEX")]
	public Int16? SCOREINDEX { get; set; }

}
