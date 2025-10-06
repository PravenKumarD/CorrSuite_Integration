using System.Diagnostics;
using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.common.model;
using corr.integration.ctidb.model;
using corr.integration.domain;
using CTI.RollStockManagementService.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json;
using static corr.integration.infrastructure.Units;

namespace corr.integration.infrastructure.ctidbrepo;

public class CustomerRepo : ImportBaseRepo, ICustomerRepo
{
    internal static class CustomerStringConstants
    {
        public const string Primary = "Primary";
        public const string Secondary = "Secondary";
        public const string CustomerService = "Customer Service";
        public const string OfficialQuote = "Official Quote";
        public const string Quote = "Quote";
        public const string SalesOrderAcknowledgement = "SalesOrderAcknowledgement";
        public const string BOL = "BOL";
        public const string ARInvoice = "ARInvoice";
        public const string Unknown = "Unknown";
    }

    private readonly CorrDataDbContext dbContext;
    private readonly IMapper _mapper;
    bool flag = false;

    public CustomerRepo(CorrDataDbContext ctiDbContext, IMapper mapper) : base(ctiDbContext)
    {
        dbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<CustomerDto>> UpdateCustomerAsync(List<CustomerDto> CustomersDto)
    {
        var _CustomersDto = new List<CustomerDto>();

        foreach (var _CustomerDto in CustomersDto)
        {
            var _Customer = await dbContext.Customers.Where(x => (x.CustomerLink == _CustomerDto.CustomerLink)).FirstOrDefaultAsync();
            if (_Customer is not null)
            {
                _Customer.UploadedFlag = 1;

            }
            //_CustomersDto.Add(_mapper.Map<CustomerDto>(_Customer));
        }
        await dbContext.SaveChangesAsync();
        return _CustomersDto;
    }

    public Task<ResponsePayload> ImportCustomer(CustomerImportDto CustomersDto)
    {
        return ProcessIncomingCustomerToDB(dbContext, CustomersDto);

    }

    private async Task<ResponsePayload> ProcessIncomingCustomerToDB(CorrDataDbContext dbContext, CustomerImportDto customersDto)
    {

        flag = GetSettingSystemWide("PBS;Use TemplateCustomer Default Values").ToString() == "1" ||
                    GetSetting("PBS;Use TemplateCustomer Default Values").ToString() == "1" ||
                    GetGeneralSetting("PBS;Use TemplateCustomer Default Values").ToString() == "1";

        foreach (var customerObj in customersDto.Customers)
        {
            try
            {
                Customer customerInDB = null;

                if (customerObj.CustomerLink > 0)
                {
                    customerInDB = dbContext.Customers.Where(c => c.CustomerLink == customerObj.CustomerLink && c.BillToLink == null).FirstOrDefault();
                }

                if (customerInDB == null && !string.IsNullOrEmpty(customerObj.CustID))
                {
                    customerInDB = dbContext.Customers.Where(c => c.CustId == customerObj.CustID && c.BillToLink == null).FirstOrDefault();
                }

                if (customerInDB == null)
                {
                    ExternalIDDto extObj = GetTexternalId(customerObj, string.Empty);
                    if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
                    {

                        var externalCode = dbContext.ExternalCodes.FirstOrDefault(e =>
                            e.ObjectType == ExternalCode.ExternalCodeTypes.CUSTOMER && e.SecondaryObjectLink == extObj.SystemValue && e.ExternalCodeId == extObj.ID);

                        if (externalCode != null)
                        {
                            int customerLink = externalCode.ObjectLink.GetValueOrDefault();
                            customerInDB = dbContext.Customers.Where(c => c.CustomerLink == customerLink && c.BillToLink == null).FirstOrDefault();
                        }
                    }
                }

                List<ModelError> errors = null;
                if (customerInDB == null) //If not exists then create new customer
                {
                    customerInDB = Customer.Create(dbContext);
                    customerObj.IsNew = true;

                    RemoveDefaultShiptoAndAddress(customerInDB, dbContext);

                    customerInDB.PopulateDefaultDataFromTemplateCustomer(dbContext, flag, Customer.TEMPLATE_CUSTOMER_LINK, false);

                    var result = MapcustomerObjMasterToCustomer(dbContext, customerObj, customerInDB);
                    if (flag)
                    {
                        customerInDB.CopyShiptoOtherProperties(dbContext, customerInDB);
                        OverrideOtherPropertiesFromTemplateCustomer(dbContext, Customer.TEMPLATE_CUSTOMER_LINK, customerInDB);//copy other properties from address
                    }
                    errors = result.Validate(dbContext);
                }
                else //if customer already exist in system then update values
                {
                    customerInDB = dbContext.Customers.Include(c => c.ShipToLocations).ThenInclude(a => a.Addresses).ThenInclude(a => a.ContactMaps).ThenInclude(cm => cm.Contact)
                        .Include(c => c.Addresses).ThenInclude(a => a.ContactMaps).ThenInclude(cm => cm.Contact)
                        .Include(CustomerType => CustomerType.CustomerType)
                        .Include(c => c.UnitizingType).Include(c => c.PalletType)
                        .Include(c => c.Currency)
                        .Where(m => m.CustomerLink == customerInDB.CustomerLink)
                        .FirstOrDefault(m => m.CustomerLink == customerInDB.CustomerLink);

                    var result = MapcustomerObjMasterToCustomer(dbContext, customerObj, customerInDB);
                    if (flag)
                    {
                        customerInDB.CopyShiptoOtherProperties(dbContext, customerInDB);
                        OverrideOtherPropertiesFromTemplateCustomer(dbContext, Customer.TEMPLATE_CUSTOMER_LINK, customerInDB);//copy other properties from address
                    }
                    errors = result.Validate(dbContext);
                }

                if (errors == null || errors.Count == 0)
                {
                    errors = DoOtherValidations(customerInDB, dbContext);

                }
                #region  Handle error      
                if (errors == null || errors.Count == 0)
                {

                    dbContext.SaveChanges();
                    var changedEntries = dbContext.ChangeTracker.Entries().ToList();
                    foreach (var entry in changedEntries)
                    {
                        entry.State = EntityState.Detached;
                    }

                    customerObj.CustID = customerInDB.CustId;
                    customerObj.CustomerLink = customerInDB.CustomerLink;
                    customerObj.CustomerShortName = customerInDB.CustomerShortName;
                    customerObj.CustomerTypeLink = customerInDB.CustomerTypeLink;
                    customerObj.CustomerTypeName = customerInDB.CustomerTypeName;
                    customerObj.DataInt2305 = customerInDB.UploadedFlag;
                    customerObj.Name = customerInDB.Name;
                    customerObj.IsActive = customerInDB.DeletedFlag != 1;
                    customerObj.Commercial = MapCommercialDtoInfo(customerInDB);
                    customerObj.Rep = MapRepresentativesDto(customerInDB);
                    customerObj.Address = MapAddressesDto(customerInDB.Addresses);
                    customerObj.Contacts = MapContactsDto(customerInDB.Contacts);
                    customerObj.ShipTo = MapShipToLocationsDto(customerInDB.ShipToLocations);
                    customerObj.ExternalID = ExternalCodeHelper.GetExternalCodes(dbContext, customerInDB.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER);
                    customerObj.ActionCode = CBSAPIStringConstants.Accepted;
                    customerObj.Errors = null;
                }
                else
                {
                    foreach (var error in errors)
                    {
                        ReportError(error.FieldID, error.TextID, "Customer");
                    }

                    var changedEntries = dbContext.ChangeTracker.Entries().ToList();
                    foreach (var entry in changedEntries)
                    {
                        entry.State = EntityState.Detached;
                    }

                }
                #endregion  handle error
            }

            catch (Exception ex)
            {
                customerObj.ActionCode = CBSAPIStringConstants.Rejected;
                customerObj.Errors = new List<ModelError>();
                customerObj.Errors.Add(new ModelError("Exception", ex.Message));

                ReportError("Exception", ex.Message + ex.InnerException?.Message, "Customer");

                var changedEntries = dbContext.ChangeTracker.Entries().ToList();
                foreach (var entry in changedEntries)
                {
                    entry.State = EntityState.Detached;
                }

                Debug.WriteLine(ex);
            }
            finally
            {
                var changedEntries = dbContext.ChangeTracker.Entries().ToList();
                foreach (var entry in changedEntries)
                {
                    entry.State = EntityState.Detached;
                }

            }
        }
        responsePayload.data = customersDto;
        return responsePayload;
    }

    private List<ModelError> DoOtherValidations(Customer customerInDB, CorrDataDbContext dbContext)
    {
        List<ModelError> errors = new List<ModelError>();

        var customerType = dbContext.CustomerTypes.FirstOrDefault(ct => ct.CustomerTypeLink == customerInDB.CustomerTypeLink);
        if (customerType == null)
        {
            errors.Add(new ModelError("CustomerTypeLink", "Customer Type does not exist in the database."));
        }

        //check PrimaryRepLink exists in Representatives
        if (customerInDB.PrimaryRepLink.HasValue && !dbContext.Representatives.Any(r => r.RepresentativeLink == customerInDB.PrimaryRepLink))
        {
            errors.Add(new ModelError("PrimaryRepLink", "Primary Representative does not exist in the database."));
        }

        //check SecondaryRepLink exists in Representatives  
        if (customerInDB.SecondaryRepLink.HasValue && !dbContext.Representatives.Any(r => r.RepresentativeLink == customerInDB.SecondaryRepLink))
        {
            errors.Add(new ModelError("SecondaryRepLink", "Secondary Representative does not exist in the database."));
        }

        //check CustomerServiceRepLink exists in Representatives
        if (customerInDB.CustomerServiceRepLink.HasValue && !dbContext.Representatives.Any(r => r.RepresentativeLink == customerInDB.CustomerServiceRepLink))
        {
            errors.Add(new ModelError("CustomerServiceRepLink", "Customer Service Representative does not exist in the database."));
        }
        //check OfficialQuoteRepLink exists in Representatives
        if (customerInDB.OfficialQuoteRepLink.HasValue && !dbContext.Representatives.Any(r => r.RepresentativeLink == customerInDB.OfficialQuoteRepLink))
        {
            errors.Add(new ModelError("OfficialQuoteRepLink", "Official Quote Representative does not exist in the database."));
        }

        errors.AddRange(dbContext.ValidateStringLengths());

        return errors;
    }

    private Customer MapcustomerObjMasterToCustomer(CorrDataDbContext dbContext, CustomerDto fromCustomer, Customer toCustomer)
    {
        #region Customer
        ExternalCode externalCode = null;

        ExternalIDDto extObj = GetTexternalId(fromCustomer, string.Empty);
        if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
        {
            externalCode = ExternalCode.CreateMISExternalCode(toCustomer.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER, extObj.SystemValue, dbContext, "", extObj.ID);
        }

        toCustomer.Name = fromCustomer.Name;
        toCustomer.CustomerShortName = fromCustomer.CustomerShortName;
        toCustomer.CustomerStatus = fromCustomer.IsActive ? (int)Customer.CustomerStatuses.Active : (int)Customer.CustomerStatuses.Inactive;
        toCustomer.CustomerTypeLink = fromCustomer.CustomerTypeLink;

        var commercial = fromCustomer.Commercial?.FirstOrDefault();

        if (commercial?.CreditLimit != null && commercial.CreditLimit > 0)
        {
            toCustomer.CreditLimit = Convert.ToDouble(commercial.CreditLimit);
        }

        if (!string.IsNullOrEmpty(commercial?.Currency))
        {
            var currency = dbContext.Currencies.FirstOrDefault(cur => cur.CurrType.Equals(commercial.Currency));
            if (currency != null)
                toCustomer.DefCurrencyLink = currency.CurrencyLink;
        }

        if (!string.IsNullOrEmpty(commercial?.TaxID))
            toCustomer.Siccode = commercial?.TaxID;

        toCustomer.InsuranceLimit = commercial?.InsuredLimit;
        toCustomer.ExternalCodeForCustomerBuyerInsuranceNumber = commercial?.InsuranceNumber;


        //if (!string.IsNullOrEmpty(fromCustomer.CustomerGroupID))  
        //    toCustomer.CustGroupingID = fromCustomer.CustomerGroupID;

        var PrimaryRep = fromCustomer.Rep.Find(r => r.Type == CustomerStringConstants.Primary);
        if (PrimaryRep != null)
        {
            //model.SecondaryRepName = secondaryRep.Name;
            toCustomer.PrimaryRepLink = PrimaryRep.RepLink;
        }

        var SecondarRep = fromCustomer.Rep.Find(r => r.Type == CustomerStringConstants.Secondary);
        if (SecondarRep != null)
        {
            //model.SecondaryRepName = secondaryRep.Name;
            toCustomer.SecondaryRepLink = SecondarRep.RepLink;
        }
        var customerServiceRep = fromCustomer.Rep.Find(r => r.Type == CustomerStringConstants.CustomerService);
        if (customerServiceRep != null)
        {
            //model.SecondaryRepName = secondaryRep.Name;
            toCustomer.CustomerServiceRepLink = customerServiceRep.RepLink;
        }
        var officialQuoteRep = fromCustomer.Rep.Find(r => r.Type == CustomerStringConstants.OfficialQuote);
        if (officialQuoteRep != null)
        {
            //model.SecondaryRepName = secondaryRep.Name;
            toCustomer.OfficialQuoteRepLink = officialQuoteRep.RepLink;
        }

        if (!string.IsNullOrEmpty(fromCustomer.CustID))
            toCustomer.CustId = fromCustomer.CustID;

        if (!toCustomer.CustomerTypeLink.HasValue)
            toCustomer.CustomerTypeLink = DefaultCustomerTypeConfig(dbContext);

        toCustomer.CustPriority = 1;
        toCustomer.ExportStatusFlag = 1;
        //toCustomer.DefManufacturingPlantLink = fromCustomer.

        if (externalCode != null)
            externalCode.IntegrationStatus = CTIDBModelConst.SYNCED;

        #endregion custommer


        #region Default customer billto address
        Address addressBillToInDB = MapCustomerBillToAddressFromRequest(fromCustomer.Address, toCustomer, dbContext);
        #endregion default customer billto address

        foreach (var contact in fromCustomer.Contacts)
        {
            MapContactToContact(dbContext, toCustomer, contact);
            //MapContactTypeToContact(contact, contactInDB, dbContext);
        }

        foreach (var shipTo in fromCustomer.ShipTo)
        {
            Address addressInDB = MapShipToAddress(dbContext, toCustomer, shipTo);
            MapAddressTypeToAddress(shipTo.Address, addressInDB, dbContext);
        }

        return toCustomer;
    }

    private void MapContactToContact(CorrDataDbContext dbContext, Customer toCustomer, ContactDto contact)
    {
        int addressLink = 0;
        ExternalIDDto extObj = null;
        ContactMap contactInDB = null;
        int pLink = toCustomer.Addresses.FirstOrDefault().AddressLink;

        if (contact.ContactLink > 0)
        {
            contactInDB = toCustomer.Contacts.Where(c => c.ContactMapLink == contact.ContactLink && c.ObjectLink == pLink).Select(a => a).FirstOrDefault();
        }

        if (contactInDB == null)
        {
            extObj = GetTexternalId(contact, string.Empty);
            if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
            {
                var externalCode = dbContext.ExternalCodes.FirstOrDefault(e =>
                    e.ObjectType == ExternalCode.ExternalCodeTypes.CONTACT && e.SecondaryObjectLink == extObj.SystemValue && e.ExternalCodeId == extObj.ID);
                if (externalCode != null)
                {
                    int contactLink = externalCode.ObjectLink.GetValueOrDefault();
                    contactInDB = toCustomer.Contacts.Where(a => contactLink != 0 && a.ContactMapLink == contactLink && a.ObjectLink == pLink).Select(a => a).FirstOrDefault();
                }

            }
        }

        if (contactInDB == null)
        {
            contactInDB = toCustomer.Contacts.Where(c => c.Contact.FirstName == contact.FirstName && c.ObjectLink == pLink).Select(a => a).FirstOrDefault();
        }

        if (contactInDB == null)
        {
            contactInDB = ContactMap.Create(dbContext);
            contactInDB.ObjectType = 0;
            contactInDB.ObjectLink = toCustomer.Addresses.FirstOrDefault().AddressLink;
        }
        if (contactInDB.Contact == null)
        {
            contactInDB.Contact = Contact.Create(dbContext);
            contactInDB.ContactLink = contactInDB.Contact.ContactLink;

            ///contactInDB.Contact = contactInDB.Contact ?? Contact.Create(dbContext);
        }
        contactInDB.Contact.FirstName = contact.FirstName;
        contactInDB.Contact.LastName = contact.LastName;
        contactInDB.Contact.Email = contact.EMail;
        contactInDB.Contact.PhoneNumber = contact.Phone;
        contactInDB.Contact.FaxNumber = contact.Fax;
        contactInDB.IsDefaultContact = contact.IsDefault == false ? 0 : 1;

        //refer MapNotifications and form contactInDB.PrimaryNotify from contact.
        if (contact.Notifications != null && contact.Notifications.PrimaryNotification != null)
            contactInDB.PrimaryNotify = BuildNotify(contact.Notifications.PrimaryNotification);
        if (contact.Notifications != null && contact.Notifications.Notification != null)
            contactInDB.Notify = BuildNotify(contact.Notifications.Notification);



        if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
        {
            ExternalCode.CreateMISExternalCode((int)contactInDB.ContactMapLink, ExternalCode.ExternalCodeTypes.CONTACT, extObj.SystemValue, dbContext, "", extObj.ID);
        }

    }

    private string BuildNotify(List<NotificationDto> notifications)
    {
        if (notifications == null || notifications.Count == 0)
            return string.Empty;

        var ids = notifications
            .Select(n => MapEventToNotifyType(n.Event))
            .Where(id => id >= 0) // optional: only include valid IDs
            .Select(id => id.ToString());

        return string.Join(",", ids);
    }

    private int MapEventToNotifyType(string eventName)
    {
        switch (eventName)
        {
            case CustomerStringConstants.Quote: return 0;
            case CustomerStringConstants.SalesOrderAcknowledgement: return 1;
            case CustomerStringConstants.BOL: return 2;
            case CustomerStringConstants.ARInvoice: return 3;
            default: return -1;
        }
    }

    private Address MapAddressTypeToAddress(AddressDto fromAddress, Address toAddress, CorrDataDbContext dbcontext)
    {
        short addressType = Address.AddressTypes.Ship;

        toAddress.DeletedFlag = 0;
        //Address details
        toAddress.Name = fromAddress.Name;
        //toAddress.Customer.Name = fromAddress.Name;
        toAddress.AddressType = addressType;
        toAddress.Address1 = fromAddress.Address1;
        toAddress.Address2 = fromAddress.Address2;
        toAddress.City = fromAddress.City;
        //toAddress.Email = fromAddress.Email;
        toAddress.Country = ExternalCode.GetExternalISOCodeDescription(fromAddress.Country, ExternalCode.ExternalCodeDictionaryTypes.COUNTRY, dbcontext);
        toAddress.State = ExternalCode.GetExternalISOCodeDescription(fromAddress.State, ExternalCode.ExternalCodeDictionaryTypes.SUBDIVISION, dbcontext);
        //toAddress.Fax = fromAddress.Fax;
        toAddress.Phone = fromAddress.Phone;
        toAddress.Zip = fromAddress.Zip;

        ExternalIDDto extObj = GetTexternalId(fromAddress, string.Empty);
        if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
        {

            toAddress.AddressId = string.IsNullOrEmpty(fromAddress.AddressID) ? extObj.ID : fromAddress.AddressID; //toAddress.AddressLink.ToString();
            var externalCode = ExternalCode.CreateMISExternalCode((int)toAddress.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS, extObj.SystemValue, dbcontext, "", extObj.ID);
            if (externalCode != null)
                externalCode.IntegrationStatus = CTIDBModelConst.SYNCED;
        }

        return toAddress;
    }


    private Address AddressObject(CorrDataDbContext dbcontext, Customer toCustomer, AddressDto address)
    {
        int addressLink = 0;
        Address addressInDB = null;
        string CBSAddressID = address.AddressID;
        ExternalIDDto extObj = GetTexternalId(address, string.Empty);

        if (address.AddressLink > 0)
        {
            addressInDB = toCustomer.Addresses.FirstOrDefault(a => a.AddressLink == address.AddressLink && a.CustomerLink == toCustomer.CustomerLink);
        }

        if (addressInDB == null && !string.IsNullOrEmpty(CBSAddressID))
        {
            addressInDB = toCustomer.Addresses.Where(a => a.AddressLink != 0 && a.AddressId == CBSAddressID && a.CustomerLink == toCustomer.CustomerLink).Select(a => a).FirstOrDefault();
        }

        if (addressInDB == null)
        {
            if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
            {
                //Thirdparty Primary key                    
                var externalCode = dbcontext.ExternalCodes.FirstOrDefault(e =>
                    e.ObjectType == ExternalCode.ExternalCodeTypes.ADDRESS && e.SecondaryObjectLink == extObj.SystemValue && e.ExternalCodeId == extObj.ID);
                if (externalCode != null)
                    addressLink = externalCode.ObjectLink.GetValueOrDefault();
                addressInDB = toCustomer.Addresses.Where(a => addressLink != 0 && a.AddressLink == addressLink && a.CustomerLink == toCustomer.CustomerLink).Select(a => a).FirstOrDefault();
            }
        }

        if (addressInDB == null)
            addressInDB = toCustomer.Addresses.Where(a => a.AddressLink != 0 && a.CustomerLink == toCustomer.CustomerLink).Select(a => a).FirstOrDefault();
        if (addressInDB == null)
        {
            addressInDB = toCustomer.AddAddress(dbcontext);

        }
        if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
            ExternalCode.CreateMISExternalCode(addressInDB.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS, extObj.SystemValue, dbcontext, "", extObj.ID);
        return addressInDB;
    }

    private Address MapShipToAddress(CorrDataDbContext dbcontext, Customer toCustomer, ShipToDto shipTo)
    {
        int ShiptoCustLink = 0;
        Address addressInDB = null;
        Customer shiptoCustomer = null;
        string CBSShipToId = shipTo.ID;

        ExternalIDDto extObj = GetTexternalId(shipTo, string.Empty);

        if (shipTo.CustomerLink > 0)
        {
            shiptoCustomer = toCustomer.ShipToLocations.FirstOrDefault(a => a.CustomerLink == shipTo.CustomerLink);
        }
        if (shiptoCustomer == null && !string.IsNullOrEmpty(CBSShipToId))
        {
            shiptoCustomer = toCustomer.ShipToLocations.Where(a => a.CustId == CBSShipToId).Select(a => a).FirstOrDefault();
        }

        if (shiptoCustomer == null && extObj != null && !string.IsNullOrEmpty(extObj.ID))
        {
            var externalCode = dbcontext.ExternalCodes.FirstOrDefault(e =>
                e.ObjectType == ExternalCode.ExternalCodeTypes.CUSTOMER && e.SecondaryObjectLink == extObj.SystemValue && e.ExternalCodeId == extObj.ID);
            if (externalCode != null)
                ShiptoCustLink = externalCode.ObjectLink.GetValueOrDefault();

            shiptoCustomer = toCustomer.ShipToLocations.Where(c => ShiptoCustLink != 0 && c.CustomerLink == ShiptoCustLink).Select(a => a).FirstOrDefault();
        }

        //If none of the above mathes, check for Shiptoname
        if (shiptoCustomer == null && !string.IsNullOrEmpty(shipTo.Name))
        {
            shiptoCustomer = toCustomer.ShipToLocations.FirstOrDefault(a => a.Name == shipTo.Name && a.BillToLink == toCustomer.CustomerLink);
        }

        if (shiptoCustomer == null)
        {

            shiptoCustomer = toCustomer.AddShipToLocation(dbcontext);
            shiptoCustomer.PopulateDefaultDataFromTemplateCustomer(dbcontext, flag, Customer.TEMPLATE_SHIPTO_CUSTOMER_LINK, false);
        }
        shiptoCustomer.Name = shipTo.Name;
        shiptoCustomer.CustomerStatus = toCustomer.CustomerStatus;
        addressInDB = shiptoCustomer.CustomerShipToAddress;
        addressInDB.AddressType = (short)Address.AddressTypes.Ship;

        // Assign DefManufacturingPlantLink from Config settings.        
        int DefaultPlantLink = 0;
        var defaultPlantLinkSetting = GetSetting("PBS;DefaultPlantLinkToShipToOnImportCustomer");
        if (defaultPlantLinkSetting != null && int.TryParse(defaultPlantLinkSetting.ToString(), out int parsedPlantLink))
        {
            DefaultPlantLink = parsedPlantLink;
        }

        shiptoCustomer.DefManufacturingPlantLink = DefaultPlantLink > 0 ? DefaultPlantLink : 1;

        shiptoCustomer.CorrChainDestinationId = shipTo.CorrChainDestinationID;
        shiptoCustomer.ShipMinUnder = shipTo.Shipping?.MinUnder;
        shiptoCustomer.MaxShipOver = shipTo.Shipping?.MaxOver;
        shiptoCustomer.DefWarehouseStorageTime = shipTo.Shipping?.DefaultWarehouseStorageTime;
        shiptoCustomer.DefStorageTimeLimit = shipTo.Shipping?.DefaultWarehouseStorageTimeLimit;
        shiptoCustomer.RestrictDeliveryOrderFlag = shipTo.Delivery?.RestrictDeliveryOrder;
        shiptoCustomer.DefShippingAppointmentNeeded = shipTo.Delivery?.ShippingAppointmentNeeded;
        shiptoCustomer.DefShippingAppointmentMethod = shipTo.Delivery?.ShippingAppointmentMethod;
        shiptoCustomer.DefAdvanceTimeReqdForAppt = shipTo.Delivery?.AdvanceTimeRequiredForAppointmentNeeded;
        shiptoCustomer.DefAdvanceAppointmentTime = shipTo.Delivery?.AdvanceTimeRequiredForAppointmentHours;
        shiptoCustomer.DefPartialShipmentAllowed = shipTo.Delivery?.PartialShipmentAllowed;
        shiptoCustomer.DefDeliveryHoursStartTime = shipTo.Delivery?.DeliveryHoursStartTime;
        shiptoCustomer.DefDeliveryHoursEndTime = shipTo.Delivery?.DeliveryHoursEndTime;
        shiptoCustomer.DefLatestDeliveryArrivalTime = shipTo.Delivery?.LatestDeliveryArrivalTime;
        shiptoCustomer.LoadTagFormat = shipTo.Unitizing?.LoadTagFormat;
        shiptoCustomer.DefStrappinginfo = shipTo.Unitizing?.DefaultStrappingInstructions;
        shiptoCustomer.DefAcceptLooseUnits = !shipTo.Unitizing?.DefaultAcceptFullUnitsOnly;
        shiptoCustomer.DefAcceptTallUnits = shipTo.Unitizing?.DefaultAcceptTallUnits;
        shiptoCustomer.DefAcceptShortUnits = shipTo.Unitizing?.DefaultAcceptShortUnits;
        shiptoCustomer.NotAllowedOverHang = shipTo.Unitizing?.OverhangForbidden;
        shiptoCustomer.DefUnitizingTypeLink = shipTo.Unitizing?.DefaultStackingPattern.FirstOrDefault()?.ID;
        //shiptoCustomer.DefUnitizingTypeName = shipTo.Unitizing?.DefaultStackingPattern.FirstOrDefault()?.Name;

        //shiptoCustomer.MaterialDefaultUnitStrappingName = shipTo.Unitizing?.DefaultStrappingType.FirstOrDefault()?.Name;
        shiptoCustomer.DefPalletTypeLink = shipTo.Unitizing?.DefaultPalletType.FirstOrDefault()?.ID;
        //shiptoCustomer.DefPalletTypeName = shipTo.Unitizing?.DefaultPalletType.FirstOrDefault()?.Name;

        //shiptoCustomer.MaterialDefaultDressingName = shipTo.Unitizing?.DefaultDressingStyle.FirstOrDefault()?.Name;


        /*FIX shiptoCustomer.MaterialDefaultDressingLink = shipTo.Unitizing?.DefaultDressingStyle.FirstOrDefault()?.ID;
        shiptoCustomer.MaterialDefaultUnitStrappingLink = shipTo.Unitizing?.DefaultStrappingType.FirstOrDefault()?.ID;*/
        //loop through shipTo.ManufacturingPlant
        foreach (var plant in shipTo.ManufacturingPlant)
        {
            shiptoCustomer.DefShippingMethodLink = plant.DefaultShippingMethod?.ID;
            shiptoCustomer.TaxTypeLink = plant.TaxType?.ID;
            shiptoCustomer.CustomerShipToAddress.DrivingDuration = plant.DrivingDurationHours;
            //shiptoCustomer.CustomerShipToAddress.DrivingDistance = plant.DrivingDistance.Distance;
            shiptoCustomer.CustomerShipToAddress.DrivingDistance = UnitConversion.Save_AsUnit(Units.UnitDataTypes.DISTANCE, plant.DrivingDistance.Distance);
            shiptoCustomer.CustomerShipToAddress.LeadTimeDuration = plant.LeadTimeDurationHours;
            shiptoCustomer.DefMaxOver = plant.Shipping.DefaultTrimMaxOver;
            shiptoCustomer.DefMinUnder = plant.Shipping.DefaultTrimMinUnder;
            shiptoCustomer.DefPreFover = plant.Shipping.DefaultTrimPreferredOver;
            shiptoCustomer.DefTargetPercentage = plant.Shipping.DefaultTargetPercentage;
            shiptoCustomer.DefOverTargetAllowed = plant.Shipping.DefaultTargetAllowed;
            shiptoCustomer.DefUnderTargetAllowed = plant.Shipping.DefaultUnderTargetAllowed;

            //shiptoCustomer.MaxStackHeight = plant.Unitizing.MaxStackHeight?.Height;
            shiptoCustomer.MaxStackHeight = UnitConversion.ConvertFromUserInput(plant.Unitizing.MaxStackHeight?.Height, Units.UnitDataTypes.BOARD_DIMENSION);
            shiptoCustomer.DefTagPlacementInstructions = plant.Unitizing.DefaultTagPlacementInstructions;
            shiptoCustomer.TagsPerLoad = (short?)plant.Unitizing.TagsPerLoad;

            shiptoCustomer.Freightcharge = plant.Costing.DefaultFreightCharge?.Charge;
            shiptoCustomer.DefShipInstructions = plant.Shipping.DefaultShippingInstructions;
            shiptoCustomer.SpecialInstructionsOrder = plant.Shipping.DefaultOrderSpecialInstructions;
            shiptoCustomer.DefWarehouseLink = plant.Shipping.DefaultWarehouse?.ID;

            /*Fix shiptoCustomer.MaterialDefaultBundleStrappingLink = plant.Unitizing.DefaultBundleMaterial?.ID;
            shiptoCustomer.ChargeSalesLink = plant.Costing.DefaultSalesCharge?.ID;
            shiptoCustomer.ChargeAdministrativeLink = plant.Costing.DefaultAdminCharge?.ID;
            shiptoCustomer.ChargeOrderLink = plant.Costing.DefaultOrderCharge?.ID;
            shiptoCustomer.PricingTypeFreightLink = plant.Costing.DefaultFreightPricingMethod?.ID;*/


        }


        foreach (var contact in shipTo.Contact)
        {
            MapContactToContact(dbContext, shiptoCustomer, contact);
            //MapContactTypeToContact(contact, contactInDB, dbContext);
        }

        if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
            ExternalCode.CreateMISExternalCode(addressInDB.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS, extObj.SystemValue, dbcontext, "", extObj.ID);
        return addressInDB;
    }

    private Address MapCustomerBillToAddressFromRequest(AddressDto fromCustomerAddress, Customer toCustomer, CorrDataDbContext dbcontext)
    {
        if (fromCustomerAddress == null)
            return null;

        Address addressInDB = AddressObject(dbcontext, toCustomer, fromCustomerAddress);

        ExternalIDDto extObj = GetTexternalId(fromCustomerAddress, string.Empty);

        //Address details
        addressInDB.AddressType = Address.AddressTypes.Def;
        addressInDB.Name = fromCustomerAddress.Name;
        addressInDB.Address1 = fromCustomerAddress.Address1;
        addressInDB.Address2 = fromCustomerAddress.Address2;
        addressInDB.City = fromCustomerAddress.City;
        //addressInDB.Email = fromCustomerAddress.ContactEmail;
        addressInDB.Country = ExternalCode.GetExternalISOCodeDescription(fromCustomerAddress.Country, ExternalCode.ExternalCodeDictionaryTypes.COUNTRY, dbcontext);
        addressInDB.State = ExternalCode.GetExternalISOCodeDescription(fromCustomerAddress.State, ExternalCode.ExternalCodeDictionaryTypes.SUBDIVISION, dbcontext);
        //addressInDB.Fax = fromCustomer.Fax;
        addressInDB.Phone = fromCustomerAddress.Phone;
        addressInDB.Zip = fromCustomerAddress.Zip;
        addressInDB.AddressId = fromCustomerAddress.AddressID; //addressInDB.AddressLink.ToString();//Local CBSAddressID vs Addresslink Primary key

        if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
        {
            addressInDB.AddressId = string.IsNullOrEmpty(fromCustomerAddress.AddressID) ? extObj.ID : addressInDB.AddressId;
            var externalCode = ExternalCode.CreateMISExternalCode((int)addressInDB.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS, extObj.SystemValue, dbcontext, "", extObj.ID);
            if (externalCode != null)
                externalCode.IntegrationStatus = CTIDBModelConst.SYNCED;
        }
        return addressInDB;
    }

    private int DefaultCustomerTypeConfig(CorrDataDbContext dbContext)
    {
        try
        {
            string custTypeStr = "OTHER";
            //Read this entry value from configuration
            // var readValue = System.Configuration.ConfigurationManager.AppSettings["DefaultCustomerType"];
            // if (readValue != null)
            //     custTypeStr = readValue;

            CustomerType custType = dbContext.CustomerTypes.Where(ct => ct.CustomerTypeId.ToUpper().Equals(custTypeStr)).FirstOrDefault();
            if (custType != null)
                return custType.CustomerTypeLink;
        }
        catch { }
        return -100;
    }

    private bool OverrideOtherPropertiesFromTemplateCustomer(CorrDataDbContext dbContext, int templateCustomerLink, Customer inComingCustomer)
    {
        var templateCust = dbContext.Customers.FirstOrDefault(cust => cust.CustomerLink == templateCustomerLink);
        if (templateCust != null)
        {
            //Assign missing fields from address because we are not copying address object on incoming address object 
            //but we have to copy few field values
            if (templateCust.ShipToLocations.Any())
            {
                var templateShipToLocation = templateCust.ShipToLocations.FirstOrDefault();
                if (templateShipToLocation != null && templateShipToLocation.Addresses.Any())
                {
                    var templateShipToAddress = templateShipToLocation.Addresses.FirstOrDefault(ad => ad.AddressType == Address.AddressTypes.Ship);
                    foreach (var shipto in inComingCustomer.ShipToLocations)
                    {
                        foreach (var addr in shipto.Addresses)
                        {
                            //copy only allzone checkbox property and allow user to select shipzone while saving customer from customer screen
                            addr.ShipZoneCosting = templateShipToAddress.ShipZoneCosting;

                        }
                    }
                }
            }
        }
        return true;
    }

    private bool RemoveDefaultShiptoAndAddress(Customer customerInDB, CorrDataDbContext dbContext)
    {
        //remove billtos for customer
        List<Address> addr = customerInDB.Addresses.ToList();
        for (int i = addr.Count - 1; i >= 0; --i)
        {
            customerInDB.Addresses.Remove(addr[i]);
            dbContext.Addresses.Remove(addr[i]);
        }
        //remove shiptos /addresses
        foreach (var item in customerInDB.ShipToLocations.ToList())
        {
            List<Address> lst = item.Addresses.ToList();
            for (int i = lst.Count - 1; i >= 0; --i)
            {
                item.Addresses.Remove(lst[i]);
                dbContext.Addresses.Remove(lst[i]);
            }
            customerInDB.ShipToLocations.Remove(item);
            dbContext.Customers.Remove(item);
        }
        return true;
    }


    #region write
    public CustomerDto GetCustomers(int id)
    {
        var model = dbContext.Customers.Include(c => c.ShipToLocations).ThenInclude(a => a.Addresses).ThenInclude(a => a.ContactMaps).ThenInclude(cm => cm.Contact)
            .Include(c => c.Addresses).ThenInclude(a => a.ContactMaps).ThenInclude(cm => cm.Contact)
            .Include(CustomerType => CustomerType.CustomerType)
            .Include(c => c.UnitizingType).Include(c => c.PalletType)
            .Include(c => c.Currency)
            .Where(m => m.CustomerLink == id && m.DeletedFlag != 1)
        .FirstOrDefault(m => m.CustomerLink == id);
        if (model == null) return null;

        // Defensive: update ShipToLocations and related fields
        if (model.ShipToLocations != null && model.ShipToLocations.Count > 0)
        {
            int nIndex = 0;
            foreach (var stl in model.ShipToLocations)
            {
                stl.ShipToLocationIndex = nIndex++;
                stl.MaxStackHeight = UnitConversion.Display_AsUnit(UnitDataTypes.BOARD_DIMENSION, stl.MaxStackHeight);
                stl.CustomerShipToAddress.DrivingDistance = UnitConversion.Display_AsUnit(UnitDataTypes.DISTANCE, stl.CustomerShipToAddress.DrivingDistance);
            }
        }
        if (!string.IsNullOrEmpty(model.CustomerProperties))
        {
            var prop = JsonConvert.DeserializeObject<CustomerProperties>(model.CustomerProperties);
            model.IsAppendInstructions = prop.IsAppendInstructions;
            model.IsApplyInstructionsToNewOrders = prop.IsApplyInstructionsToNewOrders;
            model.IsApplyInstructionsToOpenOrders = prop.IsApplyInstructionsToOpenOrders;
        }
        bindCustomerGlobalSettings(model);
        // Ensure reps are set if missing
        if (model.PrimaryRepLink.GetValueOrDefault() <= 0 || model.OfficialQuoteRepLink.GetValueOrDefault() <= 0)
        {
            var currentUser = GetCurrentUser();
            var representative = Representative.GetRepresentativeByUserID(dbContext, currentUser);
            if (representative != null)
            {
                var currentUserActiveRep = dbContext.Representatives.FirstOrDefault(r => r.RepId.ToUpper() == representative.RepId.ToUpper() && r.RepType != (int)Representative.RepTypes.NA && (r.RepDeactive == null || r.RepDeactive != (int)Representative.RepStatus.InActive));
                if (currentUserActiveRep != null)
                {
                    if (model.PrimaryRepLink.GetValueOrDefault() <= 0)
                        model.PrimaryRepLink = currentUserActiveRep.RepresentativeLink;
                    if (model.OfficialQuoteRepLink.GetValueOrDefault() <= 0)
                        model.OfficialQuoteRepLink = currentUserActiveRep.RepresentativeLink;
                }
            }
            // if (model.PrimaryRepLink.GetValueOrDefault() <= 0 || model.OfficialQuoteRepLink.GetValueOrDefault() <= 0)
            // {
            //     var customerGlobalSettings = model.CustomerGlobalSettings;
            //     if (model.PrimaryRepLink.GetValueOrDefault() <= 0)
            //         model.PrimaryRepLink = customerGlobalSettings.PrimaryRepLink;
            //     if (model.OfficialQuoteRepLink.GetValueOrDefault() <= 0)
            //         model.OfficialQuoteRepLink = customerGlobalSettings.QuoteServiceRepLink;
            // }
        }

        // --- Refactored mapping logic ---
        var customerDto = MapCustomerToDto(model);
        return customerDto;
    }

    private string GetCurrentUser()
    {
        return "currentUser"; // Placeholder for actual user retrieval logic
    }

    private CustomerDto MapCustomerToDto(Customer model)
    {

        var dto = new CustomerDto
        {
            CustID = model.CustId,
            CustomerLink = model.CustomerLink,
            CustomerShortName = model.CustomerShortName,
            CustomerTypeLink = model.CustomerTypeLink,
            CustomerTypeName = model.CustomerTypeName,
            DataInt2305 = model.UploadedFlag,
            Name = model.Name,
            IsActive = model.DeletedFlag != 1,
            BillToLink=model.BillToLink,
            Commercial = MapCommercialDtoInfo(model),
            Rep = MapRepresentativesDto(model),
            Address = MapAddressesDto(model.Addresses),
            Contacts = MapContactsDto(model.Contacts),
            ShipTo = MapShipToLocationsDto(model.ShipToLocations),
            ExternalID = ExternalCodeHelper.GetExternalCodes(dbContext, model.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER)
        };

        return dto;
    }
    public enum CustomerStatuses
    {
        // New = 1, PBSCUS-138, remove New as a Customer status option
        Prospect = 2, Active, Inactive, OnHold
    }
    private void bindCustomerGlobalSettings(Customer cst)
    {
        // CustomerSettings customerSettings = new CustomerSettings(dbContext);
        // try
        // {
        //     CustomerSettingModelExt customerGlobalSettings = customerSettings.GetCustomerSettingsForPlantForDisplay(this.DefaultPlantLink);
        //     cst.CustomerGlobalSettings = customerGlobalSettings;
        // }
        // catch (Exception exp)
        // {
        //     cst.CustomerGlobalSettings = customerSettings.GetDefaultCustomerSettingsForDisplay();
        //     Debug.WriteLine(exp.Message);
        // }

    }

    private CustomerDto MapBasicCustomerDtoInfo(Customer model)
    {
        return new CustomerDto
        {
            CustID = model.CustId,
            CustomerLink = model.CustomerLink,
            CustomerShortName = model.CustomerShortName,
            CustomerTypeLink = model.CustomerTypeLink,
            CustomerTypeName = model.CustomerTypeName,
            DataInt2305 = model.UploadedFlag,
            Name = model.Name,
            IsActive = model.DeletedFlag != 1
        };
    }



    private List<CommercialDto> MapCommercialDtoInfo(Customer model)
    {
        return new List<CommercialDto>
            {
                new CommercialDto
                {
                    CreditLimit = model.CreditLimit,
                    CreditLimitAvailable = model.CreditAvailable,
                    Currency = model.Currency?.CurrType,
                    CreditLimitCurrency = model.Currency?.CurrDescription,
                    TaxID = model.Siccode,
                    InsuredLimit = model.InsuranceLimit,
                    //InsuranceNumber = model.ExternalCodeForCustomerBuyerInsuranceNumber
                }
            };
    }

    private List<RepDto> MapRepresentativesDto(Customer model)
    {
        return new List<RepDto>
            {
                new RepDto { Type = CustomerStringConstants.Primary, Name = model.PrimaryRepName(dbContext), RepLink = model.PrimaryRepLink },
                new RepDto { Type = CustomerStringConstants.Secondary, Name = model.SecondaryRepName(dbContext), RepLink = model.SecondaryRepLink },
                new RepDto { Type = CustomerStringConstants.CustomerService, Name = model.CustomerServiceRepName(dbContext), RepLink = model.CustomerServiceRepLink },
                new RepDto { Type = CustomerStringConstants.OfficialQuote, Name = model.OfficialQuoteRepName(dbContext), RepLink = model.OfficialQuoteRepLink }
            };
    }

    public AddressDto MapAddressesDto(IEnumerable<Address> addresses)
    {

        var address = addresses?.Select(a => new AddressDto
        {
            Name = a.Name ?? string.Empty,
            Country = ExternalCode.GetExternalISOCodeId(a.Country, ExternalCode.ExternalCodeDictionaryTypes.COUNTRY, dbContext),
            City = a.City ?? string.Empty,
            State = ExternalCode.GetExternalISOCodeId(a.State, ExternalCode.ExternalCodeDictionaryTypes.SUBDIVISION, dbContext),
            Address1 = a.Address1 ?? string.Empty,
            Address2 = a.Address2 ?? string.Empty,
            Zip = a.Zip ?? string.Empty,
            Phone = a.Phone ?? string.Empty,
            AddressLink = a.AddressLink,
            AddressID = a.AddressId,
            ExternalID = ExternalCodeHelper.GetExternalCodes(dbContext, a.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS)
        }).FirstOrDefault();

        return address;



    }

    private List<ContactDto> MapContactsDto(IEnumerable<ContactMap> contacts)
    {
        return contacts.Select(c => new ContactDto
        {
            FirstName = c.Contact.FirstName ?? string.Empty,
            LastName = c.Contact.LastName ?? string.Empty,
            Phone = c.Contact.PhoneNumber ?? string.Empty,
            Fax = c.Contact.FaxNumber ?? string.Empty,
            EMail = c.Contact.Email ?? string.Empty,
            Mobile = c.Contact.MobileNumber ?? string.Empty,
            RoleLink = c.Contact.RoleLink,
            IsDefault = c.IsDefaultContact == 1,
            ContactLink = c.ContactLink,
            Role = GetRoleName(c.Contact.RoleLink),
            Salutation = GetRoleName(c.Contact.RoleLink),
            Notifications = new NotificationsContainerDto
            {
                Notification = MapNotifications(c.Notify),
                PrimaryNotification = MapNotifications(c.PrimaryNotify)
            },
            ExternalID = ExternalCodeHelper.GetExternalCodes(dbContext, c.ContactLink, ExternalCode.ExternalCodeTypes.CONTACT)

        }).ToList();

    }
    private string GetRoleName(int? roleLink)
    {
        if (roleLink != null)
        {
            var role = dbContext.ExternalCodeDictionaries.First(e => e.ExternalType == ExternalCode.ExternalCodeTypes.CONTACT_ROLE && e.ExternalCodeDictionaryLink == roleLink);
            if (role != null)
                return role.ExternalCodeDictionaryDescription;
        }

        return "";
    }

    private List<NotificationDto> MapNotifications(string cnotify)
    {
        var notifications = new List<NotificationDto>();


        if (!string.IsNullOrWhiteSpace(cnotify))
        {
            notifications.AddRange(cnotify
                .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id =>
                {
                    int num;
                    return int.TryParse(id.Trim(), out num) && num >= 0 ? num : -1;
                })
                .Where(id => id >= 0)
                .Select(id => new NotificationDto
                {
                    Event = MapNotifyTypeToEvent(id)
                })
                .ToList());
        }


        return notifications;

    }

    private string MapNotifyTypeToEvent(int typeId)
    {
        switch (typeId)
        {
            case 0: return CustomerStringConstants.Quote;
            case 1: return CustomerStringConstants.SalesOrderAcknowledgement;
            case 2: return CustomerStringConstants.BOL;
            case 3: return CustomerStringConstants.ARInvoice;
            default: return $"{CustomerStringConstants.Unknown}({typeId})";
        }
    }

    private List<ShipToDto> MapShipToLocationsDto(IEnumerable<Customer> shipTos)
    {
        return shipTos.Select(shipTo => new ShipToDto
        {
            ID = shipTo.CustId,
            Name = shipTo.Name,
            CorrChainDestinationID = shipTo.CorrChainDestinationId,
            CustomerLink = shipTo.CustomerLink,
            Address = MapAddressesDto(shipTo.Addresses),
            Contact = MapContactsDto(shipTo.Contacts),
            Shipping = MapShippingDto(shipTo),
            Delivery = MapDeliveryDto(shipTo),
            Unitizing = MapUnitizingDto(shipTo),
            ManufacturingPlant = MapManufacturingPlantDto(shipTo),
            ExternalID = ExternalCodeHelper.GetExternalCodes(dbContext, shipTo.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER)
        }).ToList();
    }

    private List<ManufacturingPlantDto> MapManufacturingPlantDto(Customer shipTo)
    {
        List<ManufacturingPlantDto> manufacturingPlants = new List<ManufacturingPlantDto>();

        try
        {
            var result = GetShipToPlants(shipTo.CustomerLink.ToString(), "", 1, 100, null, shipTo.CustomerLink);


            foreach (var row in result.rows)
            {
                var trailerFleet = dbContext.TrailerFleets.FirstOrDefault(i => i.TrailerFleetLink == row.DefTrailerFleetLink);
                var wareHouse = dbContext.Warehouses.FirstOrDefault(i => i.WarehouseLink == row.DefWarehouseLink);
                var taxTypes = dbContext.TaxTypes.FirstOrDefault(i => i.TaxTypeLink == row.TaxTypeLink);
                var shippingMethod = dbContext.ShippingMethods.FirstOrDefault(i => i.ShippingMethodLink == row.ShippingMethodLink);
                manufacturingPlants.Add(new ManufacturingPlantDto()
                {
                    Plant =
                    new IPlantDto
                    {
                        ID = row.PlantLink,
                        Name = row.PlantName
                    },

                    Shipping = new PlantShippingDto
                    {
                        DefaultTrimMaxOver = row.DefMaxOver,
                        DefaultTrimMinUnder = row.DefMinUnder,
                        DefaultTrimPreferredOver = row.DefPreFOver,
                        DefaultTargetPercentage = row.DefTargetPercentage,
                        DefaultTargetAllowed = row.DefOverTargetAllowed,
                        DefaultUnderTargetAllowed = row.DefUnderTargetAllowed,
                        DefaultTrailerType =
                        new DefaultTrailerTypeDto
                        {
                            ID = row.DefTrailerFleetLink,
                            Name = trailerFleet != null ? trailerFleet.TrailerFleetId : string.Empty
                        },
                        DefaultShippingInstructions = row.DefShipInstructions,
                        DefaultOrderSpecialInstructions = row.SpecialInstructionsOrder,
                        DefaultWarehouse =
                        new DefaultWarehouseDto
                        {
                            ID = row.DefWarehouseLink,
                            Name = wareHouse!=null? wareHouse.WarehouseId:string.Empty
                        }
                    },
                    DrivingDurationHours = row.DrivingDuration.HasValue ? row.DrivingDuration.Value : 0,
                    DrivingDistance =
                    new DrivingDistanceDto
                    {
                        Distance = row.DrivingDistance.HasValue ? row.DrivingDistance.Value : 0,
                        UOM = "Miles"
                    },
                    LeadTimeDurationHours = row.LeadTimeDuration,
                    DefaultShippingMethod =
                    new DefaultShippingMethodDto
                    {
                        ID = row.ShippingMethodLink,
                        Name = shippingMethod != null ? shippingMethod.ShippingMethodId : string.Empty
                    },
                    TaxType =
                    new TaxTypeDto
                    {
                        ID = row.TaxTypeLink,
                        Name = taxTypes != null ? taxTypes.TaxTypeId : string.Empty
                    },
                    Unitizing = new PlantUnitizingDto
                    {
                        DefaultBundleMaterial =
                        new DefaultBundleMaterialDto
                        {
                            ID = row.MaterialDefaultBundleStrappingLink,
                            Name = dbContext.Materials
                                .Where(m => m.MaterialLink == shipTo.GetMaterialDefaultBundleStrappingLink(dbContext))
                                .Select(m => m.MaterialId)
                                .FirstOrDefault() ?? string.Empty
                        },
                        MaxStackHeight =
                        new MaxStackHeightDto
                        {
                            Height = row.MaxStackHeight.HasValue ? row.MaxStackHeight.Value : 0,
                            UOM = row.MaxStackHeight.HasValue ? row.Uom : ""
                        },
                        DefaultTagPlacementInstructions = row.DefTagPlacementInstructions,
                        TagsPerLoad = row.TagsPerLoad
                    },
                    Costing = new PlantCostingDto
                    {
                        DefaultOrderCharge =
                        new DefaultOrderChargeDto
                        {
                            ID = row.ChargeOrderLink,
                            Name = row.AutoChargeOrder
                        },
                        DefaultSalesCharge =
                        new DefaultSalesChargeDto
                        {
                            ID = row.ChargeSalesLink,
                            Name = row.AutoChargeSale
                        },
                        DefaultAdminCharge =
                        new DefaultAdminChargeDto
                        {
                            ID = row.ChargeAdministrativeLink,
                            Name = row.AutoChargeAdministrative
                        },
                        DefaultFreightPricingMethod =
                        new DefaultFreightPricingMethodDto
                        {
                            ID = row.PricingTypeFreightLink,
                            Name = row.AutoDefFreightPricingMethod
                        },
                        DefaultFreightCharge =
                        new DefaultFreightChargeDto
                        {
                            Charge = row.Freightcharge,
                            Currency = row.Currency
                        }
                    }
                });
            }



        }
        catch
        {
            //return null;
        }

        return manufacturingPlants;
    }


    private ShippingDto MapShippingDto(Customer shipTo)
    {
        return
            new ShippingDto
            {
                MinUnder = shipTo.ShipMinUnder,
                MaxOver = shipTo.MaxShipOver,
                DefaultWarehouseStorageTime = shipTo.DefWarehouseStorageTime,
                DefaultWarehouseStorageTimeLimit = shipTo.DefStorageTimeLimit
            };
    }

    private DeliveryDto MapDeliveryDto(Customer shipTo)
    {
        return new DeliveryDto
        {
            RestrictDeliveryOrder = shipTo.RestrictDeliveryOrderFlag,
            ShippingAppointmentNeeded = shipTo.DefShippingAppointmentNeeded,
            ShippingAppointmentMethod = shipTo.DefShippingAppointmentMethod,
            AdvanceTimeRequiredForAppointmentNeeded = shipTo.DefAdvanceTimeReqdForAppt,
            AdvanceTimeRequiredForAppointmentHours = shipTo.DefAdvanceAppointmentTime,
            PartialShipmentAllowed = shipTo.DefPartialShipmentAllowed,
            DeliveryHoursStartTime = shipTo.DefDeliveryHoursStartTime,
            DeliveryHoursEndTime = shipTo.DefDeliveryHoursEndTime,
            LatestDeliveryArrivalTime = shipTo.DefLatestDeliveryArrivalTime,
            AllowedDeliveryDays = shipTo.Addresses.FirstOrDefault()?.AllowedDeliveryDays != null
                ? new List<AllowedDeliveryDaysDto>
                {
                        GetAllowedDaysBitmask(shipTo.Addresses.FirstOrDefault().AllowedDeliveryDays.Value)
                }
                : null
        };
    }

    public ShipToResponseDto GetShipToPlants(string sidx, string sord, int page, int rows, string[] filters, int selectedShipToLink)
    {
        int pageIndex = Convert.ToInt32(page) - 1;
        int pageSize = rows;

        var shipCustomer = dbContext.Customers.First(c => c.CustomerLink == selectedShipToLink);

        var shipToQuery = dbContext.Customers.Where(c => c.CustId == shipCustomer.CustId && c.BillToLink == shipCustomer.BillToLink).Include(s => s.ShippingMethod).Where(Customer.CustomerDeletedFlag.AllNotDeleted()).OrderBy(x => x.Name);
        IEnumerable<Customer> shipToCustomers = null;
        int totalPages = 0;

        int totalRecords = shipToQuery.Count();
        totalPages = (int)System.Math.Ceiling((float)totalRecords / (float)pageSize);

        shipToCustomers = shipToQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize).ToArray();

        var plantsDictionary = dbContext.Plants.ToDictionary(x => x.Plantlink, y => y.PlantName);


        var shipToResponseDto = new ShipToResponseDto
        {
            total = totalPages,
            page = page,
            records = totalRecords,
            rows = (
                from item in shipToCustomers
                let plantName = item.DefManufacturingPlantLink != null && item.DefManufacturingPlantLink > 0
                                ? plantsDictionary[item.DefManufacturingPlantLink.Value]
                                : GetPlantName(item)
                let shippingMethodId = item.ShippingMethod?.ShippingMethodId
                let currencyLink = item.DefCurrencyLink
                where item.DeletedFlag != 1
                select new ShipPlantDto
                {
                    ShipToCustomerLink = item.CustomerLink,
                    PlantLink = item.DefManufacturingPlantLink.GetValueOrDefault().ToString(),
                    PlantName = plantName,
                    //TaxTypeName = item.TaxTypeName,
                    TaxTypeLink = item.TaxTypeLink,
                    ShippingMethodLink = item.DefShippingMethodLink,
                    ShippingMethodID = shippingMethodId,
                    DrivingDuration = item.CustomerShipToAddress.DrivingDuration,
                    DrivingDistance = UnitConversion.Display_AsUnit(Units.UnitDataTypes.DISTANCE, item.CustomerShipToAddress.DrivingDistance),
                    LeadTimeDuration = item.CustomerShipToAddress.LeadTimeDuration,
                    ChargeOrderLink = item.GetCustomerChargeTypeLink(ChargeType.ChargeTypeTypes.Order, dbContext),
                    AutoChargeOrder = item.GetCustomerChargeType(ChargeType.ChargeTypeTypes.Order, dbContext)?.ChargeType?.ChargeTypeID ?? string.Empty,
                    ChargeSalesLink = item.GetCustomerChargeTypeLink(ChargeType.ChargeTypeTypes.Sales, dbContext),
                    AutoChargeSale = item.GetCustomerChargeType(ChargeType.ChargeTypeTypes.Sales, dbContext)?.ChargeType?.ChargeTypeID ?? string.Empty,
                    ChargeAdministrativeLink = item.GetCustomerChargeTypeLink(ChargeType.ChargeTypeTypes.Administrative, dbContext),
                    AutoChargeAdministrative = item.GetCustomerChargeType(ChargeType.ChargeTypeTypes.Administrative, dbContext)?.ChargeType?.ChargeTypeID ?? string.Empty,
                    PricingTypeFreightLink = item.GetCustomerPricingTypeLink(PricingType.PricingTypes.Freight, dbContext),
                    Freightcharge = item.Freightcharge,
                    Currency = getCurrencyByPlantLink(item.DefManufacturingPlantLink),
                    AutoDefFreightPricingMethod = item.GetPricingType(PricingType.PricingTypes.Freight, dbContext) ?? string.Empty,
                    TagsPerLoad = item.TagsPerLoad,
                    DefTagPlacementInstructions = item.DefTagPlacementInstructions,
                    MaxStackHeight = UnitConversion.Display_AsUnit(UnitDataTypes.BOARD_DIMENSION, item.MaxStackHeight),
                    Uom = Units.GetUnitSystem()== UnitSystems.Metric ? "Milimeter" : "Inch",
                    MaterialDefaultBundleStrappingLink = item.GetMaterialDefaultBundleStrappingLink(dbContext),
                    DefMaxOver = item.DefMaxOver,
                    DefPreFOver = item.DefPreFover,
                    DefMinUnder = item.DefMinUnder,
                    DefTargetPercentage = item.DefTargetPercentage,
                    DefOverTargetAllowed = item.DefOverTargetAllowed,
                    DefUnderTargetAllowed = item.DefUnderTargetAllowed,
                    DefManufacturingPlantLink = item.DefManufacturingPlantLink,
                    DefTrailerFleetLink = item.DefTrailerFleetLink,
                    DefShipInstructions = item.DefShipInstructions,
                    DefWarehouseLink = item.DefWarehouseLink,
                    SpecialInstructionsOrder = item.SpecialInstructionsOrder,
                    //AutoDefTrailerFleet = item.DefTrailerFleetName,
                    //AutoDefWarehouse = item.WarehouseName,
                    AllowToDelete = false
                }).ToList()
        };
        return shipToResponseDto;

    }

    private string getCurrencyByPlantLink(int? plantLink)
    {
        var plant = dbContext.Plants.FirstOrDefault(p => p.Plantlink == plantLink);
        if (plant == null || plant.FunctionalCurrencyLink == null)
            return string.Empty;

        var currency = dbContext.Currencies.FirstOrDefault(c => c.CurrencyLink == plant.FunctionalCurrencyLink);
        return currency?.CurrSymbol ?? string.Empty;
    }

    private string GetPlantName(Customer customer)
    {
        // if (customer != null)
        // {
        //     var plantslist = getPlantSelectList(dbContext);
        //     if (customer.DefManufacturingPlantLink == Plant.ALL_PLANTS)
        //     {

        //         var plantListWithoutDefault = plantslist.Where(a => Convert.ToInt32(a.Value) > 0).ToList();
        //         if (plantListWithoutDefault.Count > 0)
        //             return plantListWithoutDefault.First().Text;
        //         else
        //             return "";
        //     }
        //     else if (customer.DefManufacturingPlantLink != null)
        //     {
        //         var plant = plantslist.Where(a => a.Value == customer.DefManufacturingPlantLink.ToString()).FirstOrDefault();
        //         return plant == null ? string.Empty : plant.Text;
        //     }
        //     ;
        // }
        return "";
    }

    // protected IEnumerable<SelectListItem> getPlantSelectList(CorrDataDbContext context, bool excludeDefault = false, int? selectedValue = null)
    // {
    //     initializeMultiplant(context);
    //     var query =
    //         context.Plants
    //         .Where(p => p.PlantLink == DefaultPlantLink || DefaultPlantLink <= 0)
    //         .OrderBy(c => c.PlantName)
    //         .Select(c => new { Text = c.PlantName, Value = c.PlantLink })
    //         .ToList();

    //     if (excludeDefault)
    //     {
    //         query = query.Where(q => q.Text.ToUpper() != "DEFAULT").ToList();
    //     }

    //     return query.Select(c =>
    //             new SelectListItem
    //             {
    //                 Text = c.Text,
    //                 Value = c.Value.ToString(),
    //                 Selected = selectedValue.HasValue ? c.Value == selectedValue : DefaultPlantLink == c.Value
    //             }
    //         ).ToList();
    // }

    // protected List<Plant> getPlantList(CTIDBEntities context, bool excludeDefault = false)
    // {
    //     initializeMultiplant(context);
    //     var query =
    //         context.Plants
    //         .Where(p => p.PlantLink == DefaultPlantLink || DefaultPlantLink <= 0)
    //         .OrderBy(c => c.PlantName)
    //         .ToList();

    //     if (excludeDefault)
    //     {
    //         query = query.Where(q => q.PlantName.ToUpper() != "DEFAULT").ToList();
    //     }

    //     return query;
    // }

    public AllowedDeliveryDaysDto GetAllowedDaysBitmask(int bitmask)
    {
        return new AllowedDeliveryDaysDto
        {
            Sunday = ((bitmask & 1) > 0).ToString().ToLower(),
            Monday = ((bitmask & 2) > 0).ToString().ToLower(),
            Tuesday = ((bitmask & 4) > 0).ToString().ToLower(),
            Wednesday = ((bitmask & 8) > 0).ToString().ToLower(),
            Thursday = ((bitmask & 16) > 0).ToString().ToLower(),
            Friday = ((bitmask & 32) > 0).ToString().ToLower(),
            Saturday = ((bitmask & 64) > 0).ToString().ToLower()
        };
    }

    private UnitizingDto MapUnitizingDto(Customer shipTo)
    {
        var unitizingType = dbContext.UnitizingTypes.FirstOrDefault(x => x.UnitizingTypeLink == shipTo.DefUnitizingTypeLink);
        var palletisationType = dbContext.PalletTypes.FirstOrDefault(x => x.PalletTypeLink == shipTo.DefPalletTypeLink);
        var unitizingTypeId = unitizingType?.UnitizingTypeId ?? string.Empty;
        var palletTypeId = palletisationType?.PalletId ?? string.Empty;
        var unitizing = new UnitizingDto
        {
            LoadTagFormat = shipTo.LoadTagFormat,
            DefaultStrappingInstructions = shipTo.DefStrappinginfo,
            DefaultAcceptFullUnitsOnly = !shipTo.DefAcceptLooseUnits,
            DefaultAcceptTallUnits = shipTo.DefAcceptTallUnits,
            DefaultAcceptShortUnits = shipTo.DefAcceptShortUnits,
            OverhangForbidden = shipTo.NotAllowedOverHang,
            DefaultStackingPattern = new List<DefaultStackingPatternDto>
                {
                    new DefaultStackingPatternDto
                    {
                        ID = shipTo.DefUnitizingTypeLink,
                        Name = unitizingTypeId
                    }
                },
            // DefaultStrappingType = new List<DefaultStrappingTypeDto>
            //     {
            //         new DefaultStrappingTypeDto
            //         {
            //             ID = shipTo.MaterialDefaultUnitStrappingLink,
            //             Name = shipTo.MaterialDefaultUnitStrappingName
            //         }
            //     },
            DefaultPalletType = new List<DefaultPalletTypeDto>
                {
                    new DefaultPalletTypeDto
                    {
                        ID = shipTo.DefPalletTypeLink,
                        Name = shipTo.DefPalletTypeName
                    }
                },
            // DefaultDressingStyle = new List<DefaultDressingStyleDto>
            //     {
            //         new DefaultDressingStyleDto
            //         {
            //             ID = shipTo.MaterialDefaultDressingLink,
            //             Name = shipTo.MaterialDefaultDressing?.MaterialDescription
            //         }
            //     }
        };

        return unitizing;
    }
    #endregion  write
}