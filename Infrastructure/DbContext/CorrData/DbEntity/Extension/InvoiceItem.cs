namespace corr.integration.ctidb.model;

public partial class InvoiceItem
{

    public Invoice Invoice { get; set; }

    public Order Order { get; set; }   
    
}
