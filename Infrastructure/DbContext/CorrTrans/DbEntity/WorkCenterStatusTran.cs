using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("WORKCENTERSTATUSTRAN")]
public partial class WorkCenterStatusTran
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

	//WORKCENTERSTAT - smallint - MaxLength 0
	[Column("WORKCENTERSTAT")]
	public Int16? WORKCENTERSTAT { get; set; }

	//ORDERID - varchar - MaxLength 15
	[Column("ORDERID")]
	[MaxLength(15)]
	public string? ORDERID { get; set; }

	//PARTID - varchar - MaxLength 3
	[Column("PARTID")]
	[MaxLength(3)]
	public string? PARTID { get; set; }

	//OPERATIONNO - smallint - MaxLength 0
	[Column("OPERATIONNO")]
	public Int16? OPERATIONNO { get; set; }

	//QUANTITY - int - MaxLength 0
	[Column("QUANTITY")]
	public Int32? QUANTITY { get; set; }

	//ACTUALSTARTDATETIMEOFDOWNPERIOD - datetime - MaxLength 0
	[Column("ACTUALSTARTDATETIMEOFDOWNPERIOD")]
	public DateTime? ACTUALSTARTDATETIMEOFDOWNPERIOD { get; set; }

	//ACTUALSTARTTIMEOFDOWNPERIOD - varchar - MaxLength 6
	[Column("ACTUALSTARTTIMEOFDOWNPERIOD")]
	[MaxLength(6)]
	public string? ACTUALSTARTTIMEOFDOWNPERIOD { get; set; }

	//EXPECTEDENDDATETIMEOFDOWNPERIOD - datetime - MaxLength 0
	[Column("EXPECTEDENDDATETIMEOFDOWNPERIOD")]
	public DateTime? EXPECTEDENDDATETIMEOFDOWNPERIOD { get; set; }

	//EXPECTEDENDTIMEOFDOWNPERIOD - varchar - MaxLength 6
	[Column("EXPECTEDENDTIMEOFDOWNPERIOD")]
	[MaxLength(6)]
	public string? EXPECTEDENDTIMEOFDOWNPERIOD { get; set; }

}
