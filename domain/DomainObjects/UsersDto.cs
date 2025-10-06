using System.ComponentModel.DataAnnotations;
using corr.integration.common;

namespace corr.integration.domain;
public class UsersDto: IPlantEntity 
{
    [Key]
    public int UserLink { get; set; }

    public int PlantLink { get; set; }

    public string UserID { get; set; }
    
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string MiddleName { get; set; }

    public string UserPassword { get; set; }

    public short SupervisorFlag { get; set; } = 0;

    public bool ApprovalAuthorityIndicator { get; set; }

    public string AccessibleFormlist { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public int DataInt2305 { get; set; }

    public int DeletedFlag { get; set; }

    public int ArchiveFlag { get; set; }

    public int MultiplePlantAccessFlag { get; set; }

    public int IsEmployee { get; set; }

    public int DefaultWorkType { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }

    public DateTime DateLastModified { get; set; }

    public bool? IsActive { get; set; }
}