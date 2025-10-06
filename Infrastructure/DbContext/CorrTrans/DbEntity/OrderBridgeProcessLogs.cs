using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("ORDER_BRIDGE_PROCESS_LOGS")]
public partial class OrderBridgeProcessLogs
{
    //TRANSACTIONINDEX - int - MaxLength 0
    [Column("TRANSACTIONINDEX")]
    public int? TRANSACTIONINDEX { get; set; }

    [Column("ERRORMSG")]
    [MaxLength(255, ErrorMessage = "ERRORMSG cannot exceed 255 characters.")]
    public string? ErrorMsg { get; set; }

    [Column("STATUS")]
    public int? Status { get; set; }
}