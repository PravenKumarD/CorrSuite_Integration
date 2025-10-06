
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

public partial class Bolitem
{

    [NotMapped]
    public BillOfLading? BillOfLading { get; set; }
    
}