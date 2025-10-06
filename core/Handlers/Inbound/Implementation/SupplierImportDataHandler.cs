using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using com.efi.eflow.netclient.data;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.common.model;
using corr.integration.ctidb.model;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using CTI.RollStockManagementService.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public interface ISupplierImportDataHandler : IImportDataHandler<SupplierDto>
{
}

public class SupplierImportDataHandler : ImportBaseRepo, ISupplierImportDataHandler
{
    private readonly ILogger<SupplierImportDataHandler> _logger;
    private IConfiguration _configuration;
    CorrDataDbContext dbContext;
    ISupplierDao supplierDao;

    public SupplierImportDataHandler(ILogger<SupplierImportDataHandler> logger, IConfiguration configuration, CorrDataDbContext ctiDbContext, ISupplierDao _supplierDao) : base(ctiDbContext)
    {
        _logger = logger;
        _configuration = configuration;
        dbContext = ctiDbContext;
        supplierDao = _supplierDao;
    }


    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation("Importing Supplier data");

        string SupplierResponse = string.Empty;

        if (message.Payload != null)
        {
            try
            {
                var suppliers = JsonSerializer.Deserialize<SupplierImportDto>(message.Payload, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (suppliers != null)
                {
                    var result = ImportSupplier(suppliers);

                    if (responsePayload.Status == "REJECTED")
                    {
                        SupplierResponse = JsonSerializer.Serialize(responsePayload, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                        return new ImportRetValue()
                        {
                            EntityName = "Supplier",
                            Extra = new Dictionary<string, string>() {
                                    { "ResponsePayload", SupplierResponse }
                                },
                            status = ImportIntegrationMessageStatus.PermanentlyFailed
                        };
                    }
                    else
                    {
                        SupplierResponse = JsonSerializer.Serialize(responsePayload.data, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                    }

                }
                return new ImportRetValue()
                {
                    EntityName = "Supplier",
                    Extra = new Dictionary<string, string>() {
                            { "ResponsePayload", SupplierResponse }
                        },
                    status = ImportIntegrationMessageStatus.Processed
                };
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing RollStock data");
                throw ex;
            }
        }
        else
        {            
            throw new JsonException("Message payload is null or empty");
        }

    }

    public ResponsePayload ImportSupplier(SupplierImportDto suppliers)
    {
        try
        {
            if (suppliers == null)
            {
                ReportError("Suppliers", "Suppliers data is null or empty", "ImportSupplier");
                return responsePayload;
            }

            var result = new List<SupplierExportDto>();
            foreach (var supplier in suppliers.Suppliers)
            {
                var updatedSupplier = UpdateSupplier(supplier);

                var changedEntries = dbContext.ChangeTracker.Entries().ToList();
                foreach (var entry in changedEntries)
                {
                    entry.State = EntityState.Detached;
                }

                result.Add(updatedSupplier);
            }
            responsePayload.data = suppliers;
            return responsePayload;
        }
        catch (Exception ex)
        {
            ReportError("Suppliers", $"An error occurred while importing suppliers: {ex.Message}", "ImportSupplier");
            return responsePayload;
        }

    }
    public SupplierExportDto UpdateSupplier(SupplierExportDto supplierDto)
    {
        try
        {
            ExternalIDDto extObj = null;

            // Find the existing supplier in the database
            var dbSupplier = dbContext.Suppliers.Where(s => supplierDto.SupplierLink > 0 && s.SupplierLink == supplierDto.SupplierLink).FirstOrDefault();
            if (dbSupplier == null)
            {
                //try using supplier code
                dbSupplier = dbContext.Suppliers.Where(s => s.SupplierId == supplierDto.SupplierCode).FirstOrDefault();
                if (dbSupplier == null)
                {
                    //try with external id
                    extObj = GetTexternalId(supplierDto, string.Empty);
                    if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
                    {
                        var externalCode = dbContext.ExternalCodes.FirstOrDefault(e =>
                            e.ObjectType == ExternalCode.ExternalCodeTypes.SUPPLIER && e.SecondaryObjectLink == extObj.SystemValue && e.ExternalCodeId == extObj.ID);
                        if (externalCode != null)
                        {
                            dbSupplier = dbContext.Suppliers.Where(s => s.SupplierLink == externalCode.ObjectLink).FirstOrDefault();
                        }
                    }
                }
            }

            ResponsePayload res = SupplierValidation(supplierDto);
            if (res.IsError)
            {
                supplierDto.ActionCode = "Rejected";
                res.data = supplierDto;
                return supplierDto;
            }

            //if exstingsupplier is null, create a new supplier
            if (dbSupplier == null)
            {
                dbSupplier = Supplier.Create(dbContext);
                dbSupplier.GeneratePrimaryKey(dbContext);

            }
            // Valiatiions  

            //update supplier properties
            dbSupplier.SupplierId = supplierDto.SupplierCode;
            dbSupplier.SecondarySupplierCode = supplierDto.SecondarySupplierCode;
            dbSupplier.Name = supplierDto.Name;
            dbSupplier.SupplierType = GetSupplierType(supplierDto.SupplierType); // Convert string to enum
            dbSupplier.EnableEdi = supplierDto.EDIActive ? "1" : "0";
            dbSupplier.CurrencyLink = dbContext.Currencies.FirstOrDefault(c => c.CurrType == supplierDto.Currency)?.CurrencyLink;
            dbSupplier.CustomerLink = dbContext.Customers.FirstOrDefault(c => c.CustId == supplierDto.MappedCustomerID)?.CustomerLink;
            dbSupplier.DataInt2301 = supplierDto.AllowBoardCollection ? 1 : 0;
            dbSupplier.DataStr2301 = supplierDto.FiscalClassificationCode;
            dbSupplier.PlantLink = dbContext.Plants.FirstOrDefault(p => p.PlantID == supplierDto.Plant.ID)?.Plantlink;
            dbSupplier.MinUnder = supplierDto.DeliveryTerms.MinUnder;
            dbSupplier.MaxOver = supplierDto.DeliveryTerms.MaxOver;
            dbSupplier.LeadTime1 = (short?)supplierDto.DeliveryTerms.LeadTime;
            dbSupplier.DataInt2302 = (int?)supplierDto.Warehouse.DrivingDistance;
            dbSupplier.DataInt2303 = supplierDto.Warehouse.DrivingDuration;
            dbSupplier.DataInt2304 = dbContext.Shipzones.FirstOrDefault(s => s.ShipzoneCode == supplierDto.Warehouse.ShipZoneID)?.ShipzoneLink;
            dbSupplier.Address1 = supplierDto.Address.Address1;
            dbSupplier.Address2 = supplierDto.Address.Address2;
            dbSupplier.City = supplierDto.Address.City;
            dbSupplier.State = ExternalCode.GetExternalISOCodeDescription(supplierDto.Address.State, ExternalCode.ExternalCodeDictionaryTypes.SUBDIVISION, dbContext);
            dbSupplier.Zip = supplierDto.Address.Zip;
            dbSupplier.Country = ExternalCode.GetExternalISOCodeDescription(supplierDto.Address.Country, ExternalCode.ExternalCodeDictionaryTypes.COUNTRY, dbContext);
            dbSupplier.Phone = supplierDto.Address.Phone;
            dbSupplier.Email = supplierDto.Contact.EMail;
            dbSupplier.Fax = supplierDto.Contact.Fax;

            var existingGradeList = dbContext.SupplierGradePriceLists
                .Where(x => x.SupplierLink == dbSupplier.SupplierLink)
                .ToList();
            var newGradeLinks = new HashSet<int>(supplierDto.GradePriceList?.Select(x => x.PriceListID ?? 0) ?? Enumerable.Empty<int>());

            // Remove grades not in new list
            foreach (var oldItem in existingGradeList)
            {
                if (!newGradeLinks.Contains(oldItem.PlgradeLink))
                {
                    //remove the grade price list from the supplier
                    var gradePriceList = dbContext.SupplierGradePriceLists.FirstOrDefault(x => x.PlgradeLink == oldItem.PlgradeLink && x.SupplierLink == dbSupplier.SupplierLink);
                    if (gradePriceList != null)
                    {
                        //dbSupplier.SupplierGradePriceLists.Remove(gradePriceList);
                        gradePriceList.SupplierLink = 0; // Set the SupplierLink to 0 to remove the association                            
                    }
                }
            }

            // Add new grades not in existing list
            foreach (var newGradeId in newGradeLinks)
            {
                if (!existingGradeList.Any(x => x.PlgradeLink == newGradeId))
                {
                    var gradeToAdd = dbContext.SupplierGradePriceLists.FirstOrDefault(x => x.PlgradeLink == newGradeId && x.SupplierLink == 0);
                    if (gradeToAdd != null)
                    {
                        gradeToAdd.SupplierLink = dbSupplier.SupplierLink; // Associate the grade with the supplier
                        //dbSupplier.SupplierGradePriceLists.Add(gradeToAdd);
                    }
                }
                //edit the start and end date of the grade price list
                var gradePriceList = dbContext.SupplierGradePriceLists.FirstOrDefault(x => x.PlgradeLink == newGradeId);
                if (gradePriceList != null)
                {
                    gradePriceList.EffectiveStartDate = supplierDto.GradePriceList.FirstOrDefault(x => x.PriceListID == newGradeId)?.StartDate;
                    gradePriceList.EffectiveEndDate = supplierDto.GradePriceList.FirstOrDefault(x => x.PriceListID == newGradeId)?.EndDate;
                }
            }

            // Update SupplierAdderPriceLists            
            var existingAdderList = dbContext.SupplierAdderPriceLists
                .Where(p => p.SupplierLink == dbSupplier.SupplierLink)
                .ToList();
            var newAdderLinks = new HashSet<int>(supplierDto.PriceList?.Select(x => x.PriceListID) ?? Enumerable.Empty<int>());

            // Remove adders not in new list
            foreach (var oldItem in existingAdderList)
            {
                if (!newAdderLinks.Contains(oldItem.PladderLink))
                {
                    oldItem.SupplierLink = 0;
                }
            }

            // Add new adders not in existing list
            foreach (var newAdderId in newAdderLinks)
            {
                if (!existingAdderList.Any(x => x.PladderLink == newAdderId))
                {
                    var adderToAdd = dbContext.SupplierAdderPriceLists.FirstOrDefault(x => x.PladderLink == newAdderId);
                    if (adderToAdd != null)
                    {
                        adderToAdd.SupplierLink = dbSupplier.SupplierLink; // Associate the adder with the supplier
                        //dbSupplier.SupplierAdderPriceLists.Add(adderToAdd);
                    }
                }
                //edit the start and end date of the adder price list
                var adderPriceList = dbContext.SupplierAdderPriceLists.FirstOrDefault(x => x.PladderLink == newAdderId && x.SupplierLink == dbSupplier.SupplierLink);
                if (adderPriceList != null)
                {
                    adderPriceList.EffectiveStartDate = supplierDto.PriceList.FirstOrDefault(x => x.PriceListID == newAdderId)?.StartDate;
                    adderPriceList.EffectiveEndDate = supplierDto.PriceList.FirstOrDefault(x => x.PriceListID == newAdderId)?.EndDate;
                }
            }

            // Update the shipping methods
            dbSupplier.DataStr2302 = Newtonsoft.Json.JsonConvert.SerializeObject(supplierDto.ShippingMethod.Select(x => new Supplier.ShippingMethodInfo
            {
                ShippingMethodLink = dbContext.ShippingMethods.Where(s => s.ShippingMethodId == x.ShippingMethodID).Select(s => s.ShippingMethodLink).FirstOrDefault(),
                IsDefault = x.IsDefault
            }).ToList());

            //external id

            if (extObj != null && !string.IsNullOrEmpty(extObj.ID))
            {
                ExternalCode.CreateMISExternalCode(dbSupplier.SupplierLink, ExternalCode.ExternalCodeTypes.SUPPLIER, extObj.SystemValue, dbContext, "", extObj.ID);
            }


            // Save the changes to the database
            dbContext.SaveChanges();

            // Return the updated supplier object by getsupplier method
            var updatedSupplier = supplierDao.GetSupplier(dbSupplier.SupplierLink);
            if (updatedSupplier != null)
            {
                updatedSupplier.ActionCode = "Accepted";
                return updatedSupplier;
            }
            return supplierDto;


        }
        catch (Exception ex)
        {
            // Handle the exception and return an error response

            supplierDto.ActionCode = "Rejected";
            supplierDto.Errors = new List<ModelError>() { new ModelError("Exception", ex.Message) };            
            ReportError("Exception", ex.Message + ex.InnerException?.Message, "Supplier");
            return supplierDto;
        }
    }

    private ResponsePayload SupplierValidation(SupplierExportDto supplierDto)
    {


        if (string.IsNullOrEmpty(supplierDto.SupplierCode))
        {
            ReportError("SupplierCode", "Supplier code is required.", "Supplier");
            supplierDto.ActionCode = "Rejected";
            supplierDto.Errors.Add(new ModelError("SupplierCode", "Supplier code is required."));

        }

        if (string.IsNullOrEmpty(supplierDto.Name))
        {
            ReportError("Name", "Supplier name is required.", "Supplier");
            supplierDto.ActionCode = "Rejected";
            supplierDto.Errors.Add(new ModelError("Name", "Supplier name is required."));

        }

        /*if (string.IsNullOrEmpty(supplierDto.SecondarySupplierCode))
        {
            errors.Add(new ModelError("SecondarySupplierCode", "Secondary supplier code is required."));
        }*/

        //ceck if the suppliername is already exists in the database
        var existingSupplier = dbContext.Suppliers.FirstOrDefault(s => s.Name == supplierDto.Name && s.SupplierLink != supplierDto.SupplierLink);
        if (existingSupplier != null)
        {
            ReportError("Name", "Supplier name already exists.", "Supplier");
            supplierDto.ActionCode = "Rejected";
            supplierDto.Errors.Add(new ModelError("Name", "Supplier name already exists."));

        }

        List<ModelError>  errors = dbContext.ValidateStringLengths();
        if (errors != null && errors.Count > 0)
        {
            foreach (var error in errors)
            {
                ReportError(error.FieldID, error.TextID, "Supplier");
                supplierDto.ActionCode = "Rejected";
                supplierDto.Errors.Add(error);
            }
        }


        return responsePayload;


    }

    private ExternalIDDto GetTexternalId<T>(T entity, string party) where T : SyncEntityDto
    {
        var extEntity = entity.ExternalID.FirstOrDefault();   //check party when more clarity is available
        if (extEntity != null)
        {
            extEntity.SystemValue = IntegrationHelper.GetPartySystemID(extEntity.Party);

        }
        return extEntity;
    }

    private static int GetSupplierType(string supplierTypeName)
    {
        switch (supplierTypeName)
        {
            case "RollStock":
                return (int)Supplier.SupplierTypes.RollStock;
            case "RollStockMill":
                return (int)Supplier.SupplierTypes.RollStockMill;
            case "RollStockOther":
                return (int)Supplier.SupplierTypes.RollStockOther;
            case "Board":
                return (int)Supplier.SupplierTypes.Board;
            case "Tool":
                return (int)Supplier.SupplierTypes.Tool;
            case "OtherMaterials":
                return (int)Supplier.SupplierTypes.OtherMaterials;
            default:
                return 0; // RollStock
        }
    }
}
