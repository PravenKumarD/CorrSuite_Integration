using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model;

public partial class Customer
{
    

    public static Customer Create(CorrDataDbContext ctiDbContext)
    {
        var result = new Customer();
        result.GeneratePrimaryKey(ctiDbContext);
        ctiDbContext.Add(result);
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("CUSTOMER_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.CustomerLink = GetPrimaryKey(context);
        /*foreach (var item in CustomerMaterialDefaults)
        {
            if (item.CustomerMaterialDefaultsLink == 0)
            {
                item.CustomerMaterialDefaultsLink = CustomerLink;
            }
        }
        foreach (var item in CustomerPricingTypes)
        {
            if (item.CustomerPricingTypeLink == 0)
            {
                item.CustomerPricingTypeLink = CustomerLink;
            }
        }
        foreach (var item in CustomerChargeTypes)
        {
            if (item.CustomerChargeTypeLink == 0)
            {
                item.CustomerChargeTypeLink = CustomerLink;
            }
        }
        foreach (var item in CustomerDiscounts)
        {
            if (item.CustomerDiscountLink == 0)
            {
                item.CustomerDiscountLink = CustomerLink;
            }
        }*/

    }

    public Customer AddShipToLocation(CorrDataDbContext context)
    {
        // ShipToLocation is a Customer entity
        var result = new Customer();
        result.GeneratePrimaryKey(context);
        context.Add(result);
        // Add address to ShipToLocation
        result.AddAddress(context);

        result.BillToLink = this.CustomerLink;
        result.BillTo = this;
        ShipToLocations.Add(result);
        
        result.GetLocationShipToAddress().AddressType = Address.AddressTypes.Ship;

        return result;
    }

    public Address GetLocationShipToAddress()
    {
        return GetLocationShipToAddresses().First();
    }

    public IEnumerable<Address> GetLocationShipToAddresses()
    {
        return this.Addresses.Where(a => a.AddressType != Address.AddressTypes.Bill);
    }
}

public partial class Supplier
{
    public static Supplier Create(CorrDataDbContext ctiDbContext)
    {
        var result = new Supplier();
        result.GeneratePrimaryKey(ctiDbContext);
        ctiDbContext.Add(result);
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("SUPPLIER_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.SupplierLink = GetPrimaryKey(context);
    }
}

public partial class Address
{
    public static Address Create(CorrDataDbContext ctiDbContext)
    {
        var result = new Address();
        result.GeneratePrimaryKey(ctiDbContext);
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("ADDRESS_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.AddressLink = GetPrimaryKey(context);
    }
}

public partial class ContactMap
{
    public static ContactMap Create(CorrDataDbContext ctiDbContext)
    {
        var result = new ContactMap();        
        result.GeneratePrimaryKey(ctiDbContext);
        ctiDbContext.ContactMaps.Add(result);        
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("CONTACTMAP_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.ContactMapLink = GetPrimaryKey(context);
    }
}

public partial class Contact
{
    public static Contact Create(CorrDataDbContext ctiDbContext)
    {
        var result = new Contact();        
        result.GeneratePrimaryKey(ctiDbContext);
        ctiDbContext.Contacts.Add(result);        
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("CONTACT_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.ContactLink = GetPrimaryKey(context);
    }
}

public partial class ExternalCode
{
    public static ExternalCode Create(CorrDataDbContext ctiDbContext)
    {
        var result = new ExternalCode();
        result.GeneratePrimaryKey(ctiDbContext);
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("EXTERNALCODE_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.ExternalCodeLink = GetPrimaryKey(context);
    }
}

public partial class RollRcptHead
{
    public static RollRcptHead Create(CorrDataDbContext ctiDbContext)
    {
        var result = new RollRcptHead();
        result.GeneratePrimaryKey(ctiDbContext);
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("ROLLRCPTHEAD_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.RollRcptLink = GetPrimaryKey(context);
    }
}

public partial class RollPohead
{
    public static RollPohead Create(CorrDataDbContext ctiDbContext)
    {
        var result = new RollPohead();
        result.GeneratePrimaryKey(ctiDbContext);
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("ROLLPOHEAD_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.RollPolink = GetPrimaryKey(context);
    }
}

public partial class RollPoline
{
    public static RollPoline Create(CorrDataDbContext ctiDbContext)
    {
        var result = new RollPoline();
        result.GeneratePrimaryKey(ctiDbContext);
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("ROLLPOLINE_GEN");
    }

    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.RollPoline1 = GetPrimaryKey(context);
    }
}

public partial class RollInventory
{
    public static RollInventory Create(CorrDataDbContext context)
    {
        var result = new RollInventory();
        result.GeneratePrimaryKey(context);
        return result;
    }

    public int GetPrimaryKey(CorrDataDbContext context)
    {
        return context.GetKey("ROLLINVENTORY_GEN");
    }
    public void GeneratePrimaryKey(CorrDataDbContext context)
    {
        this.RollInventoryLink = GetPrimaryKey(context);
    }
    public int GetROllIDUNIQ(CorrDataDbContext context)
    {
        return context.GetKey("ROLLIDUNIQ_GEN");
    }
    public string GenerateROllIDUNIQ(CorrDataDbContext context, string rollIdPrefix)
    {
        return $"{rollIdPrefix}{GetROllIDUNIQ(context)}";
    }

}

