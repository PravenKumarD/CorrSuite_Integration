using corr.ctidb.dbcontext;
using corr.integration.domain;
using EFI.COM.OAGIS.V4;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace corr.integration.ctidb.model;

public partial class Customer
{
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<CustomerChargeType> CustomerChargeTypes { get; set; } = new List<CustomerChargeType>();
    public const int TEMPLATE_CUSTOMER_LINK = -1000;
    public const int TEMPLATE_SHIPTO_CUSTOMER_LINK = -1001;

    public Customer BillTo { get; set; }



    public Currency Currency { get; set; }
    public UnitizingType UnitizingType { get; set; }
    public PalletType PalletType { get; set; }

    public ShippingMethod ShippingMethod { get; set; }

    public ICollection<Customer> ShipToLocations { get; set; } = new List<Customer>();

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
    [NotMapped]
    public IEnumerable<ContactMap> Contacts => Addresses?.SelectMany(a => a.ContactMaps);

    public CustomerType CustomerType { get; set; }

    [NotMapped]
    public string? ExternalCodeForCustomerBuyerInsuranceNumber { get; internal set; }
    [NotMapped]
    public int ShipToLocationIndex
    {
        get;
        set;

    }

    [NotMapped]
    public bool IsAppendInstructions { get; set; }

    [NotMapped]
    public bool IsApplyInstructionsToNewOrders { get; set; }

    [NotMapped]
    public bool IsApplyInstructionsToOpenOrders { get; set; }

    [NotMapped]
    public string CustomerTypeName { get { return (this.CustomerType != null) ? this.CustomerType.CustomerTypeId : string.Empty; } }

    [NotMapped]
    private Address _CustomerShipToAddress;

    public string DefUnitizingTypeName
    {
        get
        {
            return (this.UnitizingType != null) ?
                this.UnitizingType.UnitizingTypeId :
                string.Empty; ;
        }
    }

    public string DefPalletTypeName
    {
        get
        {
            return (this.PalletType != null) ?
                this.PalletType.PalletId :
                string.Empty; ;
        }
    }


    [NotMapped]
    public Address CustomerShipToAddress
    {
        get
        {

            if (null != _CustomerShipToAddress)
            {
                return _CustomerShipToAddress;
            }


            Address temp = null;
            if (this.Addresses.Any() && this.BillToLink != null && this.Addresses.Count > 0) //meaning this is a shipto customer
            {
                temp = this.Addresses.Where(a => a.AddressType != Address.AddressTypes.Bill).FirstOrDefault();
            }

            return temp ?? new Address();
        }

        set
        {
            _CustomerShipToAddress = value;
        }
    }

    [NotMapped]
    public CustomerSettingModelExt CustomerGlobalSettings { get; set; }

    public int? GetMaterialDefaultBundleStrappingLink(CorrDataDbContext dbContext)
    {
        return GetCustomerMaterialDefaultLink(dbContext, MaterialType.MaterialTypeConstants.StrapBundle);
    }

    public int? GetCustomerPricingTypeLink(PricingType.PricingTypes type, CorrDataDbContext dbContext)
    {
        var v = getCustomerPricingType(type, dbContext);
        if (v == null)
            return null;
        return v.PricingTypeLink;
    }

    protected CustomerPricingType? getCustomerPricingType(PricingType.PricingTypes typeToCheck, CorrDataDbContext dbContext)
    {
        return dbContext.CustomerPricingTypes.FirstOrDefault(e => e.PricingTypeType == (int)typeToCheck);
    }

    public string? GetPricingType(PricingType.PricingTypes type, CorrDataDbContext dbContext)
    {
        var customerPricingType = getCustomerPricingType(type, dbContext);

        if (customerPricingType == null)
        {
            if (this.BillTo != null && type == model.PricingType.PricingTypes.Product)
            {
                return this.BillTo.GetPricingType(type, dbContext);
            }
            else
            {
                return null;
            }
        }

        var pricingType = dbContext.PricingTypes.FirstOrDefault(x => x.PricingTypeLink == customerPricingType.PricingTypeLink);
        return pricingType?.PricingTypeID ?? string.Empty;
    }

    public void SetMaterialDefault(CorrDataDbContext dbContext, int type, int? link)
    {
        var customerMaterialDefaults = GetCustomerMaterialDefaults(dbContext, type);
        if (link == null || link == 0)
        {
            if (customerMaterialDefaults != null)
            {
                dbContext.CustomerMaterialDefaults.Remove(customerMaterialDefaults);
                dbContext.SaveChanges();
            }
        }
        else
        {
            if (customerMaterialDefaults == null)
            {
                customerMaterialDefaults = new CustomerMaterialDefaults
                {
                    CustomerLink = this.CustomerLink,
                    MaterialDefaultLink = link.Value
                };
                dbContext.CustomerMaterialDefaults.Add(customerMaterialDefaults);
            }
            else
            {
                customerMaterialDefaults.MaterialDefaultLink = link.Value;
            }
            dbContext.SaveChanges();
        }
    }

    public int? GetCustomerChargeTypeLink(ChargeType.ChargeTypeTypes type, CorrDataDbContext dbContext)
    {

        var v = GetCustomerChargeType(type, dbContext);
        if (v == null)
            return null;
        return v.ChargeTypeLink;
    }
    public CustomerChargeType? GetCustomerChargeType(ChargeType.ChargeTypeTypes typeToCheck, CorrDataDbContext dbContext)
    {
        try
        {
            return dbContext.CustomerChargeTypes
                .Include(e => e.ChargeType)
                .FirstOrDefault(e =>
                    e.CustomerLink == this.CustomerLink &&
                    e.ChargeType != null &&
                    e.ChargeType.ChargeTypeType == (int)typeToCheck
                );
        }
        catch (System.Data.SqlTypes.SqlNullValueException ex)
        {
            Debug.WriteLine($"SqlNullValueException in GetCustomerChargeType: {ex.Message}");
            return null;
        }
    }

    public void SetChargeType(ChargeType.ChargeTypeTypes type, int? link, CorrDataDbContext dbContext)
    {
        // Check if it's update - if it is, validate that material is correct
        var customerChargeType = GetCustomerChargeType(type, dbContext);
        if (link == null || link == 0)
        {
            if (customerChargeType != null)
            {
                dbContext.CustomerChargeTypes.Remove(customerChargeType);
                dbContext.SaveChanges();
            }
        }
        else
        {
            if (customerChargeType == null)
            {
                customerChargeType = InstantiateCustomerChargeType();
            }
            customerChargeType.ChargeTypeLink = link.Value;
            customerChargeType.ChargeType.ChargeTypeType = (int)type;
            dbContext.SaveChanges();
        }
    }
    private CustomerChargeType InstantiateCustomerChargeType()
    {
        CustomerChargeType customerChargeType;
        customerChargeType = new CustomerChargeType()
        {
            Customer = this,
        };
        this.CustomerChargeTypes.Add(customerChargeType);
        return customerChargeType;
    }


    private int? GetCustomerMaterialDefaultLink(CorrDataDbContext dbContext, int type)
    {
        var customerMaterialDefaults = GetCustomerMaterialDefaults(dbContext, type);
        if (customerMaterialDefaults == null)
            return null;
        return customerMaterialDefaults.MaterialDefaultLink;
    }

    public CustomerMaterialDefaults? GetCustomerMaterialDefaults(CorrDataDbContext dbContext, int typeToCheck)
    {
        var result = dbContext.CustomerMaterialDefaults
            .FirstOrDefault(e => e.CustomerLink == this.CustomerLink && e.Material.MaterialType.MaterialTypeConstant == typeToCheck);

        if (result?.Material == null)
        {
            new CustomerMaterialDefaults();
        }

        return result;
    }
    public enum CustomerRepEnum { PRIMARYREP, SECONDARYREP, CUSTOMERSERVICEREP, OFFICIALQUOTEREP };
    private string GetRepName(CorrDataDbContext ctiDbContext, CustomerRepEnum repenum, int? link)
    {
        if (link == null)
            return string.Empty;

        var context = ctiDbContext;
        if (context == null) return string.Empty;

        if (context.Representatives == null)
            return string.Empty;

        switch (repenum)
        {
            case CustomerRepEnum.PRIMARYREP:
                var primaryRep = context.Representatives.FirstOrDefault(i => i.RepresentativeLink == this.PrimaryRepLink);
                return primaryRep?.RepName ?? string.Empty;
            case CustomerRepEnum.SECONDARYREP:
                var secondaryRep = context.Representatives.FirstOrDefault(i => i.RepresentativeLink == this.SecondaryRepLink);
                return secondaryRep?.RepName ?? string.Empty;
            case CustomerRepEnum.OFFICIALQUOTEREP:
                var officialQuoteRep = context.Representatives.FirstOrDefault(i => i.RepresentativeLink == this.OfficialQuoteRepLink);
                return officialQuoteRep?.RepName ?? string.Empty;
            case CustomerRepEnum.CUSTOMERSERVICEREP:
                var customerServiceRep = context.Representatives.FirstOrDefault(i => i.RepresentativeLink == this.CustomerServiceRepLink);
                return customerServiceRep?.RepName ?? string.Empty;
        }
        return string.Empty;
    }
    public string PrimaryRepName(CorrDataDbContext ctiDbContext)
    {
        return GetRepName(ctiDbContext, CustomerRepEnum.PRIMARYREP, this.PrimaryRepLink);
    }

    public string SecondaryRepName(CorrDataDbContext ctiDbContext)
    {
        return GetRepName(ctiDbContext, CustomerRepEnum.SECONDARYREP, this.SecondaryRepLink);
    }

    public string OfficialQuoteRepName(CorrDataDbContext ctiDbContext)
    {
        return GetRepName(ctiDbContext, CustomerRepEnum.OFFICIALQUOTEREP, this.OfficialQuoteRepLink);
    }

    public string CustomerServiceRepName(CorrDataDbContext ctiDbContext)
    {
        return GetRepName(ctiDbContext, CustomerRepEnum.CUSTOMERSERVICEREP, this.CustomerServiceRepLink);
    }


    public string CustomerStatusName { get { return GetCustomerStatus(); } }

    private string GetCustomerStatus()
    {
        if (this.CustomerStatus == null)
            return string.Empty;

        string[] saEnumNames = typeof(Customer.CustomerStatuses).GetEnumNames();
        for (int i = 0; i < saEnumNames.Length; i++) // New = 1, Prospect, Active, Inactive,
        {
            int nValue = (int)Enum.Parse(typeof(Customer.CustomerStatuses), saEnumNames[i]);
            if (this.CustomerStatus == nValue)
                return saEnumNames[i];
        }
        return string.Empty;
    }

    public enum CustomerStatuses
    {
        // New = 1, PBSCUS-138, remove New as a Customer status option
        Prospect = 2, Active, Inactive, OnHold
    }

    public class CustomerDeletedFlag
    {
        public const int Deleted = 2;

        public const int InActive = 1;

        public const int Active = 0;

        public static Expression<Func<Customer, bool>> AllNotDeleted()
        {
            return c => (c.DeletedFlag == InActive || c.DeletedFlag == Active || c.DeletedFlag == null);
        }
        public static Expression<Func<Customer, bool>> AllActive()
        {
            return c => (c.DeletedFlag == Active || c.DeletedFlag == null);
        }
    }

    public bool PopulateDefaultDataFromTemplateCustomer(CorrDataDbContext dbContext, bool Use_TemplateCustomer_DefaultValues, int customerTypeLink = 0, bool copyShipTosAndAddress = true)
    {
        try
        {
            bool flag = Use_TemplateCustomer_DefaultValues;
            List<Customer> templateShipTolocations = null;
            if (flag)
            {
                int tempCustomerLink = customerTypeLink < 0 ? customerTypeLink : TEMPLATE_CUSTOMER_LINK;
                var templateCust = dbContext.Customers.FirstOrDefault(cust => cust.CustomerLink == tempCustomerLink);
                if (templateCust != null)
                {
                    //Exclude Primary key fields
                    var excludingColumns = new List<String>() { "CustomerLink", "BillToLink", "Name", "AddressLink", "CustId", "NameupPercase", "AddressID", "ExternalCustomerKey", "DefManufacturingPlantLink" };

                    //Copy main customer fields
                    dbContext.CopyColumnValues("Customer", excludingColumns, templateCust, this);
                    CopyOtherProperties(templateCust, this);

                    if (string.IsNullOrEmpty(this.CustId))
                    {
                        if (!copyShipTosAndAddress)//copy autogenerated number only in case of Integration bcz copyShipTosAndAddress flag is set from Integration
                            this.CustId = (int)ConfigSetting.GetConfigSettingFromDictionary(dbContext, ConfigSetting.CustomerGeneration_AutomaticGeneration_Enabled) == 1 ? templateCust.AutoGenerateCustomerID(dbContext) : templateCust.CustId;
                    }
                    
                    //Copy Address
                    if (copyShipTosAndAddress && templateCust.Addresses.Any() && this.Addresses.Any())
                    {
                        dbContext.CopyColumnValues("Address", excludingColumns, templateCust.Addresses.First(), this.Addresses.First());
                    }

                    //Copy ShipTo customer fields
                    if (copyShipTosAndAddress && templateCust.ShipToLocations.Any() && this.ShipToLocations.Any())
                    {
                        var src = templateCust.ShipToLocations.First();

                        foreach (var dest in this.ShipToLocations)
                        {
                            dbContext.CopyColumnValues("Customer", excludingColumns, src, dest);
                            dest.BillTo = this;

                            /*Fix dest.MaterialDefaultUnitStrappingLink = src.MaterialDefaultUnitStrappingLink;
                            dest.MaterialDefaultBundleStrappingLink = src.MaterialDefaultBundleStrappingLink;
                            dest.MaterialDefaultDressingLink = src.MaterialDefaultDressingLink;
                            dest.ChargeOrderLink = src.ChargeOrderLink;
                            dest.ChargeSalesLink = src.ChargeSalesLink;
                            dest.ChargeAdministrativeLink = src.ChargeAdministrativeLink;
                            dest.PricingTypeFreightLink = src.PricingTypeFreightLink;*/

                            //Copy address
                            if (src.Addresses.Any() && dest.Addresses.Any())
                            {
                                dbContext.CopyColumnValues("Address", excludingColumns, src.CustomerShipToAddress, dest.CustomerShipToAddress);
                            }
                        }
                    }

                    validateDependentCollections(new List<ModelError>());
                    templateShipTolocations = templateCust.ShipToLocations.ToList();
                }
                if (customerTypeLink > 0)
                    this.CustomerTypeLink = customerTypeLink;
            }
            UpdateOtherShipToPropertiesFromTemplateCustomer(this.ShipToLocations.ToList(), templateShipTolocations);
        }
        catch (Exception exp)
        {
            Debug.WriteLine(exp.Message);
        }
        return true;
    }

    private bool UpdateOtherShipToPropertiesFromTemplateCustomer(List<Customer> dbShipToLocations, List<Customer> templateShiptoLocations)
    {
        short? allowedDeliveryDays = 127; //select all days

        if (templateShiptoLocations != null)
        { //Copy only AlloweDeliveryDays propertiy
          //take first shipto address from template customer and copy to all shipto addresses AllowedDeliveryDays property
            var templateShiptoAddress = templateShiptoLocations.FirstOrDefault();
            if (templateShiptoAddress != null)
                allowedDeliveryDays = templateShiptoAddress.CustomerShipToAddress.AllowedDeliveryDays;
        }
        foreach (var shiptoCustomer in dbShipToLocations)
        {
            shiptoCustomer.CustomerShipToAddress.AllowedDeliveryDays = allowedDeliveryDays;
        }
        return true;
    }

    public Address AddAddress(CorrDataDbContext context)
    {
        var address = Address.Create(context);
        address.Customer = this;
        Addresses.Add(address);
        address.CustomerLink = this.CustomerLink;
        return address;
    }

    protected void validateDependentCollections(List<ModelError> result)
    {
        /*foreach (var f in this.CustomerMaterialDefaults)
        {
            result.AddRange(f.Validate());
        }

        foreach (var f in this.CustomerPricingTypes)
        {
            result.AddRange(f.Validate());
        }
        foreach (var f in this.CustomerChargeTypes)
        {
            result.AddRange(f.Validate());
        }

        foreach (var f in this.CustomerDiscounts)
        {
            result.AddRange(f.Validate());
        }*/

        // JC: Need to make sure Address ID are unique.
        //foreach (var f in this.Addresses)
        //{
        //    result.AddRange(f.Validate());
        //}
    }

    public List<ModelError> Validate(CorrDataDbContext corrDataDbContext)
    {
        System.Diagnostics.Debug.Assert(this.BillToLink == null);

        var result = new List<ModelError>();
        if (String.IsNullOrEmpty(this.Name))
            result.Add(new ModelError("Name", "Name"));

        //if (!this.BillToLink.HasValue && !this.PricingTypeProductLink.HasValue)
        //    result.Add(new ModelError("PricingType", "PricingType".GetText()));

        else
            NameupPercase = Name.ToUpper();

        if (String.IsNullOrEmpty(this.CustId))
            result.Add(new ModelError("CustID", "Customer Id is required"));

        if (!this.CustomerTypeLink.HasValue)
            result.Add(new ModelError("CustomerTypeLink", "CustomerType"));
        if (!CTIDBEntities.IsFieldValueUnique(corrDataDbContext, context => context.Customers,
            x => x.NameupPercase == NameupPercase && x.CustomerLink != CustomerLink && x.BillToLink == null))
        {
            result.Add(new ModelError("Name", "Another customer exists with the same name"));
        }
        if (!CTIDBEntities.IsFieldValueUnique(corrDataDbContext, context => context.Customers,
            x => x.CustId == this.CustId && x.CustomerLink != CustomerLink && x.BillToLink == null))
        {
            result.Add(new ModelError("CustID", "Another customer exists with the same CustID"));
        }
        PopulateAddressID_AndNameIfEmptyDuringValidation(corrDataDbContext);

        validateDependentCollections(result);


        foreach (var shipToLocation in this.ShipToLocations.Where(c => (c.DeletedFlag == 0 || c.DeletedFlag == null)))
            result.AddRange(shipToLocation.ValidateShipToLocation(corrDataDbContext));

        var shipToPlantLinks = this.ShipToLocations.Select(l => l.DefManufacturingPlantLink).Distinct().ToList();
        if (shipToPlantLinks.Count == 1 && !this.DefManufacturingPlantLink.HasValue)
            this.DefManufacturingPlantLink = shipToPlantLinks.Single();
        else
            this.DefManufacturingPlantLink = -1;


        // Change CustomerStatus to CustomerStatuses.Prospect if it is necessary.
        if (!result.Any())
            CheckStatus();

        // Populate CustID
        TryAutoGeneratingCustID(corrDataDbContext);

        // reset ExportStatusFlag to 0. This will enable Integration to push the updated information to GP.
        this.ExportStatusFlag = 0;

        // if (this.InsuranceLimitRequired)
        // {
        //     if (this.InsuranceLimit.GetValueOrDefault() <= 0)
        //     {
        //         result.Add(new ModelError("InsuranceLimit", "M_InsuranceLimitIsRequired".GetText()));
        //     }
        // }
        // else
        // {
        //     this.InsuranceLimit = null;
        // }

        this.Verify(corrDataDbContext);

        return result;
    }

    public void Verify(CorrDataDbContext corrDataDbContext)
    {
        //reset all ExternalCode customer records for the type of Customer to "UPDATESYNC" status
        var context = corrDataDbContext;
        if (context != null)
        {
            ExternalCode.ResetExternalCodeStatus(this.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER, context);
        }
    }
    public int? CheckStatus()
    {
        // PBSCUS-138 - remove New as a Customer status
        // MFS: By setting the status to be Prospect if it's new!
        if (CustomerStatus != null &&
        CustomerStatus < 1 // used to be (int)CustomerStatuses.New 
                           // && IsDataPopulatedForProspect(this)
        )
        {
            CustomerStatus = (int)CustomerStatuses.Prospect;
        }

        // if (this.CustomerHolds.Any())
        //     CustomerStatus = (int)CustomerStatuses.OnHold;
        // else
        if (CustomerStatus == (int)CustomerStatuses.OnHold)
            CustomerStatus = (int)CustomerStatuses.Active;

        return CustomerStatus;
    }

    public List<ModelError> ValidateShipToLocation(CorrDataDbContext dataDbContext, bool includeValidation = true)
    {
        System.Diagnostics.Debug.Assert(this.BillToLink != null);
        if (string.IsNullOrEmpty(this.Name))
            this.Name = this.BillTo.Name;


        //JC: Remove it later.
        //if (string.IsNullOrEmpty(this.CustID))
        //    this.CustID = this.BillToCustomer.CustID;
        if (CustId == null)
            CustId = "";

        var result = new List<ModelError>();
        if (!CTIDBEntities.IsFieldValueUnique(dataDbContext, context => context.Customers,
            x => x.Name.ToLower().Equals(Name.ToLower()) && x.CustomerLink != CustomerLink && x.BillToLink == this.BillToLink && ((x.DefManufacturingPlantLink ?? -1) == -1 || x.DefManufacturingPlantLink == DefManufacturingPlantLink)))
        {
            result.Add(new ModelError("Name_ShipTo", "M_NameMustBeUnique"));
        }
        if (!CTIDBEntities.IsFieldValueUnique(dataDbContext, context => context.Customers.Where(c => (c.DeletedFlag == 0 || c.DeletedFlag == null)),
           x => x.CustId.ToLower().Equals(CustId.ToLower()) && x.CustomerLink != CustomerLink && x.BillToLink == this.BillToLink && ((x.DefManufacturingPlantLink ?? -1) == -1 || x.DefManufacturingPlantLink == DefManufacturingPlantLink)))
        {
            result.Add(new ModelError("ShipToCustID", "M_CustIDMustBeUnique"));
        }

        PopulateAddressID_AndNameIfEmptyDuringValidation(dataDbContext);

        if (includeValidation)
        {
            validateDependentCollections(result);

            TryAutoGeneratingCustID(dataDbContext);
        }

        return result;
    }

    void TryAutoGeneratingCustID(CorrDataDbContext dataDbContext)
    {
        // When this method is called, the context must exist.
        if (String.IsNullOrWhiteSpace(this.CustId))
        {
            this.CustId = AutoGenerateCustomerID(dataDbContext);
        }
    }



    public string AutoGenerateCustomerID(CorrDataDbContext dbContext)
    {
        if (dbContext == null)
        {
            throw new Exception("TryAutoGeneratingCustID: context must exist.");
        }

        var dictionary = ConfigSetting.GetConfigSettingsDictionary(dbContext);

        if ((int)dictionary[ConfigSetting.CustomerGeneration_AutomaticGeneration_Enabled] == 1)
        {
            return String.Format("{0}{1}",
                        dictionary[ConfigSetting.CustomerGeneration_Prefix],
                        ConfigSetting.GetNextCUSTIDUNIQ_GEN(dbContext).PadLeft(
                            (int)dictionary[ConfigSetting.CustomerGeneration_MinNumericLength], '0'));
        }
        return "";
    }

    void PopulateAddressID_AndNameIfEmptyDuringValidation(CorrDataDbContext dbContext)
    {
        foreach (var p in this.Addresses)
        {
            // AddressID needs to be unique. Need to fix it for the next stage of development.
            if (String.IsNullOrEmpty(p.AddressId)) p.AddressId = this.CustId;
            if (String.IsNullOrEmpty(p.Name)) p.Name = this.Name;

            p.Validate(dbContext);
        }
    }

    private void CopyOtherProperties(Customer source, Customer target)
    {
        // target.PricingTypeToolingLink = source.PricingTypeToolingLink;
        // target.PricingTypeProductLink = source.PricingTypeProductLink;
        // target.BusinessDiscount = source.BusinessDiscount;
        target.CustomerTypeLink = source.CustomerTypeLink;
        target.DefCurrencyLink = source.DefCurrencyLink;
        // target.VolumeDiscount = source.VolumeDiscount;
        // target.MaterialDefaultCoatingLink = source.MaterialDefaultCoatingLink;
        // target.MaterialDefaultBundleStrappingLink = source.MaterialDefaultBundleStrappingLink;
        // target.MaterialDefaultJointLink = source.MaterialDefaultJointLink;
        // target.MaterialDefaultTapesLink = source.MaterialDefaultTapesLink;
        // target.PricingTypeToolingQty = source.PricingTypeToolingQty;
    }
    public void CopyShiptoOtherProperties(CorrDataDbContext dbContext, Customer target)
    {
        var templateCust = dbContext.Customers.FirstOrDefault(cust => cust.CustomerLink == TEMPLATE_CUSTOMER_LINK);
        var templateShipto = templateCust.ShipToLocations.Any() ? templateCust.ShipToLocations.First() : null;
        if (templateShipto != null)
        {
            foreach (var shiptoCust in target.ShipToLocations)
            {
                // shiptoCust.PricingTypeToolingLink = templateShipto.PricingTypeToolingLink;
                // shiptoCust.PricingTypeProductLink = templateShipto.PricingTypeProductLink;
                // shiptoCust.BusinessDiscount = templateShipto.BusinessDiscount;
                shiptoCust.CustomerTypeLink = templateShipto.CustomerTypeLink;
                shiptoCust.DefCurrencyLink = templateShipto.DefCurrencyLink;
                // shiptoCust.VolumeDiscount = templateShipto.VolumeDiscount;
                // shiptoCust.MaterialDefaultCoatingLink = templateShipto.MaterialDefaultCoatingLink;
                // shiptoCust.MaterialDefaultBundleStrappingLink = templateShipto.MaterialDefaultBundleStrappingLink;
                // shiptoCust.MaterialDefaultJointLink = templateShipto.MaterialDefaultJointLink;
                // shiptoCust.MaterialDefaultTapesLink = templateShipto.MaterialDefaultTapesLink;
                // shiptoCust.PricingTypeToolingQty = templateShipto.PricingTypeToolingQty;

                // shiptoCust.MaterialDefaultUnitStrappingLink = templateShipto.MaterialDefaultUnitStrappingLink;
                // shiptoCust.MaterialDefaultDressingLink = templateShipto.MaterialDefaultDressingLink;
                // shiptoCust.ChargeOrderLink = templateShipto.ChargeOrderLink;
                // shiptoCust.ChargeSalesLink = templateShipto.ChargeSalesLink;
                // shiptoCust.ChargeAdministrativeLink = templateShipto.ChargeAdministrativeLink;
                // shiptoCust.PricingTypeFreightLink = templateShipto.PricingTypeFreightLink;
            }
        }
    }
}

public class CustomerSettingModel
{
    public int? ParentObjectType { get; set; }
    public int? ParentObjectLink { get; set; }
    public string? ParentObjectName { get; set; }
    public int? PricingTypeLink { get; set; }
    public string? PricingTypeName { get; set; }
    public int? BillingTermsLink { get; set; }
    public string? BillingTermsName { get; set; }
    public int? ToolPricingTypeLink { get; set; }
    public string? ToolPricingTypeName { get; set; }
    public int? PrimaryRepLink { get; set; }
    public string? PrimaryRepName { get; set; }
    public int? QuoteServiceRepLink { get; set; }
    public string? QuoteServiceRepName { get; set; }

    public int? MaxShipOver { get; set; }
    public int? ShipMinUnder { get; set; }
    public int? DefUnitizingTypeLink { get; set; }
    public string? DefUnitizingTypeName { get; set; }
    public int? DefPalletTypeLink { get; set; }
    public string? DefPalletTypeName { get; set; }
    public int? MaterialDefaultUnitStrappingLink { get; set; }
    public string? MaterialDefaultUnitStrappingName { get; set; }
    public int? MaterialDefaultDressingLink { get; set; }
    public string? MaterialDefaultDressingName { get; set; }
    public int? PlantShippingMethodLink { get; set; }
    public string? PlantShippingMethodName { get; set; }
    public int? PlantShipDefMaxOver { get; set; }
    public int? PlantShipDefPrefOver { get; set; }
    public int? PlantShipDefMinUnder { get; set; }
    public int? PlantUnitMaxStackHeight { get; set; }
    public int? PlantUnitNoOfTags { get; set; }
    public int? BusinessDiscountLink { get; set; }
    public string? BusinessDiscountName { get; set; }
    public string? GLCodeID { get; set; }
    public string? GLCodeName { get; set; }
    public int? PlantTaxCodeLink { get; set; }
    public string? PlantTaxCodeName { get; set; }

}

[Keyless]
[NotMapped]
public class CustomerSettingModelExt : CustomerSettingModel
{
    public string? MaxShipOverString { get; set; }
    public string? ShipMinUnderString { get; set; }
    public string? PlantShipDefMaxOverString { get; set; }
    public string? PlantShipDefPrefOverString { get; set; }
    public string? PlantShipDefMinUnderString { get; set; }
    public string? PlantUnitMaxStackHeightString { get; set; }
    public string? PlantUnitNoOfTagsString { get; set; }
}

public class CustomerInstructions
{
    #region Instructions
    public string SpecialInstructionsOrder { get; set; }
    public string SpecialInstructionsBilling { get; set; }
    public string SpecialInstructionsShip { get; set; }
    public string TagPlacement { get; set; }
    public string StrappingInfo { get; set; }
    #endregion
}

public class CustomerProperties
{
    #region InstructionsFlag
    public bool IsApplyInstructionsToNewOrders { get; set; }
    public bool IsApplyInstructionsToOpenOrders { get; set; }
    public bool IsAppendInstructions { get; set; }
    public List<InstructionsForAllShipTo> InstructionsForAllShipTo { get; set; }
    #endregion
}

public class InstructionsForAllShipTo : CustomerInstructions
{
    public string ShipToCustomerName { get; set; }
    public int ShipToCustomerLink { get; set; }
}