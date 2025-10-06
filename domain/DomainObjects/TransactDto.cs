using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class TransactDto : IPlantEntity
{
    [Key]
    public int? TransactionLink { get; set; }

    public int? NodeLink { get; set; }

    public int? ApplicationID { get; set; }

    public int? TransactionType { get; set; }
    
    public int? ObjectType { get; set; }

    public int? DataInt1 { get; set; }

    public int? DataInt2 { get; set; }
    
    public int? DataInt3 { get; set; }

    public int? DataInt4 { get; set; }
    
    public int? DataInt5 { get; set; }
    
    public int? DataInt6 { get; set; }
    
    public int? DataInt7 { get; set; }

    public int? DataInt8 { get; set; }

    public int? DataInt9 { get; set; }

    public int? DataInt10 { get; set; }

    public DateTime EventDateTime { get; set; }

    public int? ModifiedAreaLink { get; set; }
}