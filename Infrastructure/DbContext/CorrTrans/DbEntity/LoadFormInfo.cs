using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("LOADFORMINFO")]
public partial class LoadFormInfo
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public int? TRANSACTIONINDEX { get; set; }

	//ITEMSPERLOAD - int - MaxLength 0
	[Column("ITEMSPERLOAD")]
	public int? ITEMSPERLOAD { get; set; }

	//SHEETSPERLOAD - int - MaxLength 0
	[Column("SHEETSPERLOAD")]
	public int? SHEETSPERLOAD { get; set; }

	//STACKINGPATTERN - varchar - MaxLength 12
	[Column("STACKINGPATTERN")]
	[MaxLength(12, ErrorMessage = "STACKINGPATTERN cannot exceed 12 characters.")]
	public string? STACKINGPATTERN { get; set; }

	//STRAPPATTERN - varchar - MaxLength 12
	[Column("STRAPPATTERN")]
	[MaxLength(12, ErrorMessage = "STRAPPATTERN cannot exceed 12 characters.")]
	public string? STRAPPATTERN { get; set; }

	//COMPRESSION - int - MaxLength 0
	[Column("COMPRESSION")]
	public int? COMPRESSION { get; set; }

	//PROTECTIONCODE - varchar - MaxLength 6
	[Column("PROTECTIONCODE")]
	[MaxLength(6, ErrorMessage = "PROTECTIONCODE cannot exceed 6 characters.")]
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
	[MaxLength(12, ErrorMessage = "LINEPREFERENCE cannot exceed 12 characters.")]
	public string? LINEPREFERENCE { get; set; }

	//PALLETTYPE - varchar - MaxLength 12
	[Column("PALLETTYPE")]
	[MaxLength(12, ErrorMessage = "PALLETTYPE cannot exceed 12 characters.")]
	public string? PALLETTYPE { get; set; }

	//PALLETIZINGCODE - varchar - MaxLength 6
	[Column("PALLETIZINGCODE")]
	[MaxLength(6, ErrorMessage = "PALLETIZINGCODE cannot exceed 6 characters.")]
	public string? PALLETIZINGCODE { get; set; }

	//ITEMSPERBUNDLE - int - MaxLength 0
	[Column("ITEMSPERBUNDLE")]
	public int? ITEMSPERBUNDLE { get; set; }

	//BUNDLESPERTIER - int - MaxLength 0
	[Column("BUNDLESPERTIER")]
	public int? BUNDLESPERTIER { get; set; }

	//TIERSPERUNIT - int - MaxLength 0
	[Column("TIERSPERUNIT")]
	public int? TIERSPERUNIT { get; set; }

	//WRAPPINGCODE - varchar - MaxLength 6
	[Column("WRAPPINGCODE")]
	[MaxLength(6, ErrorMessage = "WRAPPINGCODE cannot exceed 6 characters.")]
	public string? WRAPPINGCODE { get; set; }

	//BUNDLESTRAPCODE - varchar - MaxLength 6
	[Column("BUNDLESTRAPCODE")]
	[MaxLength(6, ErrorMessage = "BUNDLESTRAPCODE cannot exceed 6 characters.")]
	public string? BUNDLESTRAPCODE { get; set; }

	//TAGFORMAT - int - MaxLength 0
	[Column("TAGFORMAT")]
	public int? TAGFORMAT { get; set; }

	//TAGSPERUNIT - int - MaxLength 0
	[Column("TAGSPERUNIT")]
	public int? TAGSPERUNIT { get; set; }

	//CONVEYORINFO - varchar - MaxLength 25
	[Column("CONVEYORINFO")]
	[MaxLength(25, ErrorMessage = "CONVEYORINFO cannot exceed 25 characters.")]
	public string? CONVEYORINFO { get; set; }

	//STACKINGCODE - varchar - MaxLength 6
	[Column("STACKINGCODE")]
	[MaxLength(6, ErrorMessage = "STACKINGCODE cannot exceed 6 characters.")]
	public string? STACKINGCODE { get; set; }

	//COMPRESSIONCODE - varchar - MaxLength 6
	[Column("COMPRESSIONCODE")]
	[MaxLength(6, ErrorMessage = "COMPRESSIONCODE cannot exceed 6 characters.")]
	public string? COMPRESSIONCODE { get; set; }

	//STRAPPINGCODE - varchar - MaxLength 6
	[Column("STRAPPINGCODE")]
	[MaxLength(6, ErrorMessage = "STRAPPINGCODE cannot exceed 6 characters.")]
	public string? STRAPPINGCODE { get; set; }

	//TOTALLOADWEIGHT - float - MaxLength 0
	[Column("TOTALLOADWEIGHT")]
	public double? TOTALLOADWEIGHT { get; set; }

	//SPECIALINSTR - varchar - MaxLength 255
	[Column("SPECIALINSTR")]
	[MaxLength(255, ErrorMessage = "SPECIALINSTR cannot exceed 255 characters.")]
	public string? SPECIALINSTR { get; set; }

	//PROTECTIONCODE2 - varchar - MaxLength 6
	[Column("PROTECTIONCODE2")]
	[MaxLength(6, ErrorMessage = "PROTECTIONCODE2 cannot exceed 6 characters.")]
	public string? PROTECTIONCODE2 { get; set; }

	//PALLETQUANTITY - int - MaxLength 0
	[Column("PALLETQUANTITY")]
	public Int32? PALLETQUANTITY { get; set; }

	//CAPTYPE - varchar - MaxLength 12
	[Column("CAPTYPE")]
	[MaxLength(12, ErrorMessage = "CAPTYPE cannot exceed 12 characters.")]
	public string? CAPTYPE { get; set; }

	//CAPQUANTITY - int - MaxLength 0
	[Column("CAPQUANTITY")]
	public int? CAPQUANTITY { get; set; }

	//PALLETWIDTH - float - MaxLength 0
	[Column("PALLETWIDTH")]
	public double? PALLETWIDTH { get; set; }

	//PALLETLENGTH - float - MaxLength 0
	[Column("PALLETLENGTH")]
	public double? PALLETLENGTH { get; set; }

	//PALLETSINLENGTH - int - MaxLength 0
	[Column("PALLETSINLENGTH")]
	public int? PALLETSINLENGTH { get; set; }

	//PALLETSINWIDTH - int - MaxLength 0
	[Column("PALLETSINWIDTH")]
	public int? PALLETSINWIDTH { get; set; }

	//PALLETROTATE - int - MaxLength 0
	[Column("PALLETROTATE")]
	public int? PALLETROTATE { get; set; }

	//STACKINGPROHIBITED - int - MaxLength 0
	[Column("STACKINGPROHIBITED")]
	public int? STACKINGPROHIBITED { get; set; }

	//LOADINSTRUCTIONS - varchar - MaxLength 255
	[Column("LOADINSTRUCTIONS")]
	[MaxLength(255, ErrorMessage = "LOADINSTRUCTIONS cannot exceed 255 characters.")]
	public string? LOADINSTRUCTIONS { get; set; }
}
