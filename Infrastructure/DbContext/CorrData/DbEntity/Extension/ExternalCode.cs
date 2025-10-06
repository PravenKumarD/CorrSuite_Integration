
using corr.ctidb.dbcontext;
using corr.integration.infrastructure.ctidbrepo;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace corr.integration.ctidb.model;

public partial class ExternalCode
{
    public class ExternalCodeDictionaryTypes
    {
        public const int SUBDIVISION = 24;
        public const int COUNTRY = 23;
    }
    public class ExternalCodeTypes
    {
        public const int PRODUCT = 2;
        public const int MATERIAL_TYPE = 3;
        public const int MATERIAL = 4;
        public const int TOOL = 5;
        public const int WORKCENTER = 6;
        public const int INVOICEITEM = 7;
        public const int INVOICEITEM_PRICE = 8;
        public const int INVOICEITEM_FREIGHT = 9;
        public const int INVOICE_BATCHID = 10;
        public const int DROPSHIP_BATCHID = 11;
        public const int INVOICEITEM_ADDQTY = 12;
        public const int INVOICEITEM_CREDIT = 13;
        public const int INVOICEITEM_VOID = 14;
        public const int SUPPLIER_TYPE = 15;
        public const int MATERIAL_PO_LINE = 16;
        public const int TOOL_SALE = 17;
        public const int TOOL_PURCHASE = 18;
        public const int PAYABLERCPT_BATCHID = 19;
        public const int PRODUCTSTYLEDESIGNGROUP_MAP = 20;
        public const int PRODUCT_UNITGLCODE = 21;
        public const int PRODUCT_STYLE = 22;
        public const int CUSTOMER = 23;
        public const int ADDRESS = 24;
        public const int SALESLINE = 25;
        public const int ORDER = 26;
        public const int EMPLOYEE = 27;
        public const int TOOL_CUSTOMERPO = 28;
        public const int LOCATION = 29;
        public const int PRODUCT_SECONDARYGLCODE = 30;
        public const int CUSTOMER_TAXID = 31;           // CTI-6862, used in Report Engine(MES)
        public const int PRODUCT_ESTIMATE = 32;        //Store Itemmaster externalcode
        public const int GLCODE_PRIMARY = 33;
        public const int GLCODE_SECONDARY = 34;
        public const int SCORE_TYPE = 35;                   //Store supplier Scores in ExternalCode table to map actual scores
        public const int CUSTOMER_BUYER_NUMBER_INSURANCE = 36;
        public const int ROLLSTOCK_INVENTORY = 37;
        public const int REPRESENTATIVE = 38;
        public const int CUSTOMER2ESKO = 39;
        public const int BOARDGRADE2ESKO = 40;
        public const int PRODUCTSTYLE2ESKO = 41;
        public const int BOARDGRADE = 42;
        public const int CUST_FISCAL_CLASSIFICATION = 43;
        public const int STOCKCOUNT = 44;
        public const int ADDON = 45;
        public const int ADDON2ESKO = 46;
        public const int CONTACT_ROLE = 47;
        public const int CONTACT = 48;
        public const int MATERIALPOHEAD = 49;
        public const int SUPPLIER = 50;
        public const int RECEIPT_HEAD = 51;
        public const int RECEIPT_LINE = 52;
        public const int PAYABLE_RECEIPT_HEAD = 53;
        public const int PAYABLE_RECEIPT_LINE = 54;
        public const int ROLLSTOCK_RECEIPT_HEAD = 55;
        public const int ROLLSTOCK_RECEIPT_LINE = 56;
    }

    
    public static string GetExternalISOCodeId(string externalDesc, int externalCodeType, CorrDataDbContext context)
    {
        if (string.IsNullOrEmpty(externalDesc))
            return string.Empty;

        if (externalCodeType == ExternalCodeDictionaryTypes.SUBDIVISION) //Time being return same externalDesc
            return externalDesc;

        var externalCodeDictionary = context.ExternalCodeDictionaries.Where(ecd => ecd.ExternalCodeDictionaryDescription == externalDesc &&
            ecd.ExternalCodeDictionaryType == externalCodeType).FirstOrDefault();

         if (externalCodeDictionary == null)
             return externalDesc;

        return externalCodeDictionary.ExternalCodeDictionaryId;
    }

    public static bool ResetExternalCodeStatus(int objectLink, int objectType, CorrDataDbContext context)
    {
        var externalcodes = context.ExternalCodes.Where(ex => ex.ObjectLink == objectLink && ex.ObjectType == objectType).ToList();
        externalcodes.ForEach(r => { r.IntegrationStatus = CTIDBModelConst.UPDATESYNC; });
        return true;
    }

    public static ExternalCode CreateMISExternalCode(int objectLink, int objectType, int system, CorrDataDbContext context, string warning = "", string substituteScore = "")
    {
        var externalCode = context.ChangeTracker.Entries<ExternalCode>()
            .Where(e => e.State == EntityState.Added)
            .Select(e => e.Entity)
            .FirstOrDefault(ec =>
                ec.ObjectLink == objectLink &&
                ec.ObjectType == objectType &&
                ec.SecondaryObjectLink == system)
            ??
            context.ExternalCodes.FirstOrDefault(ec =>
                ec.ObjectLink == objectLink &&
                ec.ObjectType == objectType &&
                ec.SecondaryObjectLink == system);

        if (externalCode == null)
        {
            externalCode = ExternalCode.Create(context);
            externalCode.ObjectLink = objectLink;
            externalCode.ObjectType = objectType;
            externalCode.SecondaryObjectLink = system;
            externalCode.PlantLink = -1;
        }
        if (!substituteScore.IsNullOrEmpty())
            externalCode.ExternalCodeId = substituteScore;
        externalCode.ReasonForFailure = warning;//in aknowledgment we can assign reason for failure
        return externalCode;
    }

    public static string GetExternalISOCodeDescription(string externalCode, int externalCodeType, CorrDataDbContext context)
    {
        if (string.IsNullOrEmpty(externalCode))
            return string.Empty;

        var externalCodeDictionary = context.ExternalCodeDictionaries.Where(ecd => ecd.ExternalCodeDictionaryId == externalCode &&
            ecd.ExternalCodeDictionaryType == externalCodeType).FirstOrDefault();

        if (externalCodeDictionary == null)
            return externalCode;
        return externalCodeDictionary.ExternalCodeDictionaryDescription;
    }

    public static string GetExternalCodeDictionaryDescription(string externalCode, int externalCodeType, CorrDataDbContext context)
    {
        if (string.IsNullOrEmpty(externalCode))
            return string.Empty;

        var externalCodeDictionary = context.ExternalCodeDictionaries.Where(ecd => ecd.ExternalCodeDictionaryId == externalCode &&
            ecd.ExternalCodeDictionaryType == externalCodeType).FirstOrDefault();

        if (externalCodeDictionary == null)
            return externalCode;
        return externalCodeDictionary.ExternalCodeDictionaryDescription;
    }

}