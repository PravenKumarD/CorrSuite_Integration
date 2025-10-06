using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("PSLOADFORMINFO")]
public partial class PsLoadFormInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32 TRANSACTIONINDEX { get; set; }

	//ITEMSPERLOAD - int - MaxLength 0
	[Column("ITEMSPERLOAD")]
	public Int32? ITEMSPERLOAD { get; set; }

	//SHEETSPERLOAD - int - MaxLength 0
	[Column("SHEETSPERLOAD")]
	public Int32? SHEETSPERLOAD { get; set; }

	//STACKINGPATTERN - varchar - MaxLength 12
	[Column("STACKINGPATTERN")]
	[MaxLength(12)]
	public string? STACKINGPATTERN { get; set; }

	//STRAPPATTERN - varchar - MaxLength 12
	[Column("STRAPPATTERN")]
	[MaxLength(12)]
	public string? STRAPPATTERN { get; set; }

	//COMPRESSION - int - MaxLength 0
	[Column("COMPRESSION")]
	public Int32? COMPRESSION { get; set; }

	//PROTECTIONCODE - varchar - MaxLength 6
	[Column("PROTECTIONCODE")]
	[MaxLength(6)]
	public string? PROTECTIONCODE { get; set; }

	//LOADLENGTH - float - MaxLength 0
	[Column("LOADLENGTH")]
	public double? LOADLENGTH { get; set; }

	//LOADWIDTH - float - MaxLength 0
	[Column("LOADWIDTH")]
	public double? LOADWIDTH { get; set; }

	//LOADHEIGHT - float - MaxLength 0
	[Column("LOADHEIGHT")]
	public double? LOADHEIGHT { get; set; }

	//BUNDLEHEIGHT - float - MaxLength 0
	[Column("BUNDLEHEIGHT")]
	public double? BUNDLEHEIGHT { get; set; }

	//LINEPREFERENCE - varchar - MaxLength 12
	[Column("LINEPREFERENCE")]
	[MaxLength(12)]
	public string? LINEPREFERENCE { get; set; }

	//PALLETTYPE - varchar - MaxLength 12
	[Column("PALLETTYPE")]
	[MaxLength(12)]
	public string? PALLETTYPE { get; set; }

	//PALLETIZINGCODE - varchar - MaxLength 6
	[Column("PALLETIZINGCODE")]
	[MaxLength(6)]
	public string? PALLETIZINGCODE { get; set; }

	//ITEMSPERBUNDLE - int - MaxLength 0
	[Column("ITEMSPERBUNDLE")]
	public Int32? ITEMSPERBUNDLE { get; set; }

	//BUNDLESPERTIER - int - MaxLength 0
	[Column("BUNDLESPERTIER")]
	public Int32? BUNDLESPERTIER { get; set; }

	//TIERSPERUNIT - int - MaxLength 0
	[Column("TIERSPERUNIT")]
	public Int32? TIERSPERUNIT { get; set; }

	//WRAPPINGCODE - varchar - MaxLength 6
	[Column("WRAPPINGCODE")]
	[MaxLength(6)]
	public string? WRAPPINGCODE { get; set; }

	//BUNDLESTRAPCODE - varchar - MaxLength 6
	[Column("BUNDLESTRAPCODE")]
	[MaxLength(6)]
	public string? BUNDLESTRAPCODE { get; set; }

	//TAGFORMAT - int - MaxLength 0
	[Column("TAGFORMAT")]
	public Int32? TAGFORMAT { get; set; }

	//TAGSPERUNIT - int - MaxLength 0
	[Column("TAGSPERUNIT")]
	public Int32? TAGSPERUNIT { get; set; }

	//CONVEYORINFO - varchar - MaxLength 25
	[Column("CONVEYORINFO")]
	[MaxLength(25)]
	public string? CONVEYORINFO { get; set; }

	//STACKINGCODE - varchar - MaxLength 6
	[Column("STACKINGCODE")]
	[MaxLength(6)]
	public string? STACKINGCODE { get; set; }

	//COMPRESSIONCODE - varchar - MaxLength 6
	[Column("COMPRESSIONCODE")]
	[MaxLength(6)]
	public string? COMPRESSIONCODE { get; set; }

	//STRAPPINGCODE - varchar - MaxLength 6
	[Column("STRAPPINGCODE")]
	[MaxLength(6)]
	public string? STRAPPINGCODE { get; set; }

}
