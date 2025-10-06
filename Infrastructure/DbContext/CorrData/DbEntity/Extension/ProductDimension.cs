namespace corr.integration.ctidb.model;

public partial class ProductDimension
{

    public virtual Score Score { get; set; }

     public virtual ProductRevision ProductRevision { get; set; }    

    public static string[] DimensionsWithoutConversion = new string[]
    {
        DimensionParameter.NO.ToString(),
        DimensionParameter.NU.ToString(),
        DimensionParameter.IB.ToString(),
        DimensionParameter.SF.ToString(),
        DimensionParameter.XC.ToString(),
        DimensionParameter.LE.ToString(),
        DimensionParameter.CA.ToString(),
        DimensionParameter.SA.ToString()
    };

    public static bool DimensionRequireConversion(string dimension)
    {
        return !DimensionsWithoutConversion.Contains(dimension);
    }

    public static bool DimensionRequireConversion(DimensionParameter dimension)
    {
        return DimensionRequireConversion(dimension.ToString());
    }

    public enum DimensionParameter
    {
        /// <summary>
        /// Sheet Width (0)
        /// </summary>
        SW = 0,
        /// <summary>
        /// Sheet Length (1)
        /// </summary>
        SL = 1,
        /// <summary>
        /// Finished Box Length (2)
        /// </summary>
        FL = 2,
        /// <summary>
        /// Finished Box Width (3)
        /// </summary>
        FW = 3,
        /// <summary>
        /// Finished Box Depth (4)
        /// </summary>
        FD = 4,
        /// <summary>
        /// Number Up (5)
        /// </summary>
        NU = 5,
        /// <summary>
        /// Number Out (6)
        /// </summary>
        NO = 6,
        /// <summary>
        /// Score With Corrugation (7)
        /// </summary>
        WS = 7,
        /// <summary>
        /// Score Across Corrugation (8)
        /// </summary>
        AS = 8,
        /// <summary>
        /// Panel Size (9)
        /// </summary>
        PL = 9,
        /// <summary>
        /// Panel Score Allowance (10)
        /// </summary>
        PA = 10,
        /// <summary>
        /// Tab Width (11)
        /// </summary>
        TW = 11,
        /// <summary>
        /// Tab Length (12)
        /// </summary>
        TL = 12,
        /// <summary>
        /// Tab Scoring Allowance (13)
        /// </summary>
        TA = 13,
        /// <summary>
        /// Tab Shy (14)
        /// </summary>
        TS = 14,
        /// <summary>
        /// Tab Extension (15)
        /// </summary>
        TE = 15,
        /// <summary>
        /// Gap Top (16)
        /// </summary>
        GT = 16,
        /// <summary>
        /// Gap Bottom (17)
        /// </summary>
        GB = 17,
        /// <summary>
        /// Overlap Top (18)
        /// </summary>
        OT = 18,
        /// <summary>
        /// Overlap Bottom (19)
        /// </summary>
        OB = 19,
        /// <summary>
        /// Bundle Length (20)
        /// </summary>
        BL = 20,
        /// <summary>
        /// Bundle Width (21)
        /// </summary>
        BW = 21,
        /// <summary>
        /// Bundle Height (22)
        /// </summary>
        BH = 22,
        /// <summary>
        /// Stitch Length (23)
        /// </summary>
        ST = 23,
        /// <summary>
        /// Stitch Spacing (24)
        /// </summary>
        SP = 24,    //PBSPS-75, stitch spacing, used to express the formula for stitch length, 
                    //a typical formula looks like the following:  //p.StitchFormula = "( TL / SP ) * 2 * TW ";
        /// <summary>
        /// Caliper (25)
        /// </summary> 
        CA = 25,
        /// <summary>
        /// Items Per Bundle (26)
        /// </summary>
        IB = 26,
        /// <summary>
        /// Skip Feed (27)
        /// </summary>
        SF = 27,
        /// <summary>
        /// Flap Score Allowance  (28)
        /// </summary>
        AA = 28,
        /// <summary>
        /// Default score allowance - panel (29)
        /// </summary>
        AP = 29,
        /// <summary>
        /// Default Score allowance - flap (30)
        /// </summary>
        AF = 30,
        /// <summary>
        /// Default Score allowance - tab (31)
        /// </summary>
        AT = 31,
        /// <summary>
        /// Reverse Corrugation (32)
        /// </summary>
        XC = 32,
        /// <summary>
        /// Lead edge (33)
        /// </summary>
        LE = 33,
        /// <summary>
        /// Internal Item Width (34)
        /// </summary>
        IW = 34,
        /// <summary>
        /// Internal Item Length (35)
        /// </summary>
        IL = 35,
        /// <summary>
        /// Dry Tare Weight (36)
        /// </summary>
        DT = 36,
        /// <summary>
        /// One sheet area
        /// </summary>
        SA = 37,

        // Lead Edge Trim Value
        // Trail Edge Trim Value
        // Close Trim Value
        // Tab Trim Value
        EL = 38,
        ET = 39,
        TC = 40,
        TT = 41,

        // Flange
        FG = 42,

        // Roll Dimensions
        RD = 43,    // Roll Diameter
        CS = 44,    // Core Size
        TR = 45,    // Trim Roll

        LC = 46, // Lineal CAD
        TP = 47,   // Tapes

        // Special case: ZFW/ZFL
        ZFW = 101,
        ZFL = 102
    }

}