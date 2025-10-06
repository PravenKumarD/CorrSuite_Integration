using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model;


public partial class OrderHoldReason
{
    public static int ConfigERPHoldReasonLink(CorrDataDbContext dbContext)
    {
        return (int)ConfigSetting.GetConfigSettingFromDictionary(dbContext, ConfigSetting.OrderHoldReasonForERPHold);
    }
}