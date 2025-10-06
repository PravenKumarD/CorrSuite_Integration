
namespace corr.integration.ctidb.model;

public partial class Limit
{
    public enum TearTape { None = 0, TearTape = 1, }
    public enum TypeOfCoating { None = 0, Normal = 1, Double = 2, NonSkid = 3, }
    public enum ToolTypeUsed { None = 0, DieCut = 1, Print = 2, SauerCut = 4, BMC = 25, }
    public enum ColorShade { Light = 0, Medium = 1, Dark = 2, }
    public enum ColorMaintenance { Easy = 0, Medium = 1, Hard = 2, }
    /// <summary>
    /// Both: Both Inside and Outside.
    /// </summary>
    public enum TypeOfPrint { None = 0, Inside = 1, Outside = 2, BothDoublePass = 4, BothSinglePass = 5 }
    public enum PanelType { None = 0, SlotPanel = 1, }
    public enum TypeOfFold { None = 0, Inside = 1, Outside = 2, }
    public enum PrePrint { None = 0, Required = 1 } //mw
    public enum Slot { None = 0, Inside = 1, Outside = 2, }
    public enum JointType { None = 0, GlueInside = 1, GlueOutside = 2, FourCornerGluing = 3, SixCornerGluing = 4, OtherJoint = 5, DisplayReady = 6, TwoCornerGluing = 7, AutoLockBottom = 8, Stitched = 9, Taped = 10 } //PBSPS-76, added OtherJoint
    public enum LabelPlacement { None = 0, Inside = 1, Outside = 2, Both = 3 }
    public enum PrintQuality { Default = 0, UltraQuality = 1, HighQuality = 2, Quality = 3, Express = 4, Standard360x360 = 5, Standard360x720 = 6, High360x360 = 7, High360x720 = 8 }
    public const int CustomLimitType = 0;
}
