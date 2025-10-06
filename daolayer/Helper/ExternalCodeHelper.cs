using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace PBS.Utilities
{
    public enum ExternalCodeEnum
    {
        Unknown = -1,
        Autocount = 0,
        DigitalStoreFront = 1,
        ECRM = 3,
        EFlow = 4,
        IQuote = 5,
        Lector = 6,
        Monarch = 7,
        Radius = 8,
        Technique = 9,
        PBS = 10,
        ThirdParty = 11,
        SAGE = 12,
        BCD = 13,
    }
    public class ExternalCodeHelper
    {
        public static List<ExternalIDDto> GetExternalCodes(CorrDataDbContext dbContext, int? objectLink, int? objectType)
        {
            var externalIDs = new List<ExternalIDDto>();
            var externalCodes = dbContext.ExternalCodes.Where(ex => ex.ObjectLink == objectLink && ex.ObjectType == objectType).ToList();


            if (externalCodes != null)
            {
                foreach (var item in externalCodes)
                {
                    if (item.ExternalCodeId != null)                        
                        externalIDs.Add(new ExternalIDDto { ID = item.ExternalCodeId, Party = GetExternalCodeName(item.SecondaryObjectLink) });
                }
            }
            return externalIDs;

        }

        public static void CreateExternalCode(CorrDataDbContext dbContext, int? objectLink, int objectType, string ExternalCodeId, ExternalCodeEnum externalSystem)
        {
            var systemEnum = externalSystem;

            var externalCode = ExternalCode.Create(dbContext);
            externalCode.ObjectLink = objectLink;
            externalCode.ObjectType = (int?)objectType;
            externalCode.SecondaryObjectLink = (int)systemEnum;

            externalCode.ExternalCodeId = ExternalCodeId;

            dbContext.Add(externalCode);
            dbContext.SaveChanges();

        }

        public static string GetExternalCodeName(int? code)
        {
            if (code == null)
                return ExternalCodeEnum.Unknown.ToString();
            if (Enum.IsDefined(typeof(ExternalCodeEnum), code))
            {
                return Enum.GetName(typeof(ExternalCodeEnum), code); 
            }

            return ExternalCodeEnum.Unknown.ToString();
        }


    }
}