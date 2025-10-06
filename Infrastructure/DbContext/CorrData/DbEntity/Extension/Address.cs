using corr.ctidb.dbcontext;
using corr.integration.domain;

namespace corr.integration.ctidb.model;

public partial class Address
{
    public Customer Customer { get; set; }

    public ICollection<ContactMap> ContactMaps { get; set; } = new List<ContactMap>();

    public class AddressTypes
    {
        public const int Def = 0;
        public const int Ship = 1;
        public const int Bill = 2;
    }

    public List<ModelError> Validate(CorrDataDbContext dbcontext)
    {
        var result = new List<ModelError>();

        if (this.AddressType == Address.AddressTypes.Def)
        {
            if (this.Customer.BillToLink == null)  //Default customer
                this.AddressType = Address.AddressTypes.Def;
            else                                   //Shipto customer
                this.AddressType = Address.AddressTypes.Ship; 
        }

        if (String.IsNullOrEmpty(this.Name))
            result.Add(new ModelError("Name", "M_Name"));

        if (!CTIDBEntities.IsFieldValueUnique(dbcontext, context => context.Addresses,
            x => x.AddressId.ToLower().Equals(AddressId.ToLower()) && x.AddressLink != AddressLink))
        {
            result.Add(new ModelError("AddressID", "M_AddressIDMustBeUnique"));
        }
        return result;
    }
}