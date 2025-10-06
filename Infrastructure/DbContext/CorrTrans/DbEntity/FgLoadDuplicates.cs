using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("FGLOAD_Duplicates")]
public partial class FgLoadDuplicates
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32? TRANSACTIONINDEX { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//WORKCENTERID - varchar - MaxLength 6
	[Column("WORKCENTERID")]
	[MaxLength(6)]
	public string? WORKCENTERID { get; set; }

	//ORDERID - varchar - MaxLength 15
	[Column("ORDERID")]
	[MaxLength(15)]
	public string? ORDERID { get; set; }

	//PARTID - varchar - MaxLength 3
	[Column("PARTID")]
	[MaxLength(3)]
	public string? PARTID { get; set; }

	//OPERATIONNO - int - MaxLength 0
	[Column("OPERATIONNO")]
	public Int32? OPERATIONNO { get; set; }

	//OPERATIONSPLITID - int - MaxLength 0
	[Column("OPERATIONSPLITID")]
	public Int32? OPERATIONSPLITID { get; set; }

	//LOADID - varchar - MaxLength 10
	[Column("LOADID")]
	[MaxLength(10)]
	public string? LOADID { get; set; }

	//UNITNO - int - MaxLength 0
	[Column("UNITNO")]
	public Int32? UNITNO { get; set; }

	//TOTALLOADQTY - int - MaxLength 0
	[Column("TOTALLOADQTY")]
	public Int32? TOTALLOADQTY { get; set; }

	//STACKCOUNT - int - MaxLength 0
	[Column("STACKCOUNT")]
	public Int32? STACKCOUNT { get; set; }

	//LOADSIZE - int - MaxLength 0
	[Column("LOADSIZE")]
	public Int32? LOADSIZE { get; set; }

	//REPRINTINDICATOR - varchar - MaxLength 1
	[Column("REPRINTINDICATOR")]
	[MaxLength(1)]
	public string? REPRINTINDICATOR { get; set; }

	//STRAPPATTERN - varchar - MaxLength 12
	[Column("STRAPPATTERN")]
	[MaxLength(12)]
	public string? STRAPPATTERN { get; set; }

	//COMPRESSION - int - MaxLength 0
	[Column("COMPRESSION")]
	public Int32? COMPRESSION { get; set; }

	//STACKINGPATTERN - varchar - MaxLength 12
	[Column("STACKINGPATTERN")]
	[MaxLength(12)]
	public string? STACKINGPATTERN { get; set; }

	//PROTECTCODE - varchar - MaxLength 12
	[Column("PROTECTCODE")]
	[MaxLength(12)]
	public string? PROTECTCODE { get; set; }

	//CONVEYORINFO - varchar - MaxLength 25
	[Column("CONVEYORINFO")]
	[MaxLength(25)]
	public string? CONVEYORINFO { get; set; }

	//PALLETTYPE - varchar - MaxLength 12
	[Column("PALLETTYPE")]
	[MaxLength(12)]
	public string? PALLETTYPE { get; set; }

	//EVENTDATETIME - varchar - MaxLength 14
	[Column("EVENTDATETIME")]
	[MaxLength(14)]
	public string? EVENTDATETIME { get; set; }

	//EVENTTIME - varchar - MaxLength 6
	[Column("EVENTTIME")]
	[MaxLength(6)]
	public string? EVENTTIME { get; set; }

	//STEPNO - float - MaxLength 0
	[Column("STEPNO")]
	public double? STEPNO { get; set; }

	//SAPPOID - int - MaxLength 0
	[Column("SAPPOID")]
	public Int32? SAPPOID { get; set; }

	//WASTEDQUANTITY - int - MaxLength 0
	[Column("WASTEDQUANTITY")]
	public Int32? WASTEDQUANTITY { get; set; }

	//INTERNALSPECID - varchar - MaxLength 50
	[Column("INTERNALSPECID")]
	[MaxLength(50)]
	public string? INTERNALSPECID { get; set; }

	//ORIGINALQUANTITY - int - MaxLength 0
	[Column("ORIGINALQUANTITY")]
	public Int32? ORIGINALQUANTITY { get; set; }

	//LOTID - varchar - MaxLength 10
	[Column("LOTID")]
	[MaxLength(10)]
	public string? LOTID { get; set; }

	//CONSUMEDQTY - varchar - MaxLength 15
	[Column("CONSUMEDQTY")]
	[MaxLength(15)]
	public string? CONSUMEDQTY { get; set; }

	//WEIGHT - decimal - MaxLength 0
	[Column("WEIGHT")]
	public decimal? WEIGHT { get; set; }

	//CALCULATEDWEIGHT - decimal - MaxLength 0
	[Column("CALCULATEDWEIGHT")]
	public decimal? CALCULATEDWEIGHT { get; set; }

	//STATUS - smallint - MaxLength 0
	[Column("STATUS")]
	public Int16? STATUS { get; set; }

}
