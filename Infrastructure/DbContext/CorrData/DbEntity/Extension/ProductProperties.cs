namespace corr.integration.ctidb.model;

public class PropertiesDefault
{
    public double Hours { get; set; }

    public bool DoneOnTheForm { get; set; }
}

public class PropertyCoating : PropertiesDefault
{
    public string Placement { get; set; }

    public Limit.TypeOfCoating TypeOfCoating { get; set; }

    public bool IsCorrugatorPrinting { get; set; }

    /// <summary>
    /// bitmask for each medium ( so 1 is single wall or B in BC, 2 is C in doublewall, 3 is both flutes in doublewall, etc...)
    /// </summary>
    public int CoatMediumBitmask { get; set; }
}

public class PropertyPrinting : PropertiesDefault
{
    protected int _toolType;
    public Limit.TypeOfPrint TypeOfPrint { get; set; }
    public virtual bool IsCorrugatorPrinting { get; set; }
    public int NumberOfColors { get; set; }
    public string PrintChanges { get; set; }
    public int BMCToolLink { get; set; }
    public virtual bool AllowSelectToolType { get { return true; } }
    public virtual int ToolTypeForPrint
    {
        get
        {
            if (_toolType == 0)
                return (int)Limit.ToolTypeUsed.Print;
            else
                return _toolType;
        }
        set
        {
            _toolType = value;
        }

    }
    public string ToolTypeDescription { get; set; }
    public virtual bool CanBeDigital()
    {
        return false;
    }
    public virtual bool CanBeAnalog()
    {
        return true;
    }
}

public class PropertyMaterialInk : PropertiesDefault
{
    public PropertyMaterialInk(double? setupWastedAmount = null, double dDefaultPercentCoverage = 0.0)
    {
        NumberOfCostUnitWasted = setupWastedAmount.GetValueOrDefault();
        PercentCoverage = dDefaultPercentCoverage;

    }

    public double PercentCoverage { get; set; }
    public double NumberOfCostUnitWasted { get; set; }
    public bool IsInside { get; set; }

}