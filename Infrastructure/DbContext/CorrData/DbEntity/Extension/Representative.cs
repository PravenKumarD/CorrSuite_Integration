using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model;

public partial class Representative
{
    public static Representative GetRepresentativeByUserID(CorrDataDbContext dbContext, string userID)
    {
        var repID = userID;
        StripOutDomain(ref repID);
        return dbContext.Representatives.FirstOrDefault(r => r.RepId == repID);
    }

    public static void StripOutDomain(ref string userID)
    {
        if (userID.Contains('\\'))
            userID = userID.Split('\\')[1];
    }

    public enum RepTypes
    {
        NA = 0, InsideRep = 1, Broker = 2, CommissionedRep = 3, CSR = 4,
    }
    public enum RepStatus
    {
        Active = 0, InActive = 1
    }
    

    private static Dictionary<int, String> _RepTypesDictionary;
    public static Dictionary<int, string> RepTypesDictionary
    {
        get
        {
            if (_RepTypesDictionary == null)
            {
                InitRepTypesDictionary();
            }
            return _RepTypesDictionary;
        }
    }
    private static void InitRepTypesDictionary()
    {
        _RepTypesDictionary = new Dictionary<int, string>();
        foreach (var entry in Enum.GetValues(typeof(RepTypes)))
        {
            _RepTypesDictionary.Add((int)entry,
                entry.ToString());
        }
    }
}