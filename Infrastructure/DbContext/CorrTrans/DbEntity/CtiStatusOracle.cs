using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("CTI_STATUS_ORACLE")]
public partial class CtiStatusOracle
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//READ_PSDB - smallint - MaxLength 0
	[Column("READ_PSDB")]
	public Int16? READ_PSDB { get; set; }

	//READ_NON_PSDB - smallint - MaxLength 0
	[Column("READ_NON_PSDB")]
	public Int16? READ_NON_PSDB { get; set; }

}
