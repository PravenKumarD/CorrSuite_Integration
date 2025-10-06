using corr.integration.infrastructure;

namespace corr.integration.ctidb.model;

public partial class EstimatePrice
{

    private static Dictionary<int, String> _PricingUnitsDictionary;
    public static Dictionary<int, string> PricingUnitsDictionary
    {
        get
        {
            if (_PricingUnitsDictionary == null)
            {
                InitPricingUnitsDictionary();
            }

            _PricingUnitsDictionary[(int)PricingUnits.PerAreaLarge] = Units.GetUnitSystem() == Units.UnitSystems.Metric ? ("MSM") : ("MSF");
            _PricingUnitsDictionary[(int)PricingUnits.PerWeight] = Units.GetUnitSystem() == Units.UnitSystems.Metric ? ("PerKg") : ("PerPound");
            _PricingUnitsDictionary[(int)PricingUnits.PerWeightLarge] = Units.GetUnitSystem() == Units.UnitSystems.Metric ? ("PerWeightLargeMetric") : ("PerWeightLargeImperial");


            return _PricingUnitsDictionary;
        }
    }

    private static void InitPricingUnitsDictionary()
    {
        _PricingUnitsDictionary = Enum.GetValues(typeof(PricingUnits))
            .Cast<PricingUnits>()
            .ToDictionary(pu => (int)pu, pu => pu.ToString());
    }

    public enum PricingUnits
    {
        PerOneThousand = 1,
        PerOne = 2,
        PerAreaLarge = 3,
        PerWeight = 4,
        PerWeightLarge = 5
    }

    public enum PricingStrategyEnum
    {
        Any = 0,
        SinglePrice = 1,
        PricePerUnitPlusSetupPrice = 2,
        RangePricing = 3,
        MixedPricing = 4,
        ComparisonPricing = 5
    }

    public static class PricingStrategies
    {        

        public static bool RequireMultipleEstimate(int strategy)
        {
            return strategy == (int)PricingStrategyEnum.RangePricing || strategy == (int)PricingStrategyEnum.MixedPricing || strategy == (int)PricingStrategyEnum.ComparisonPricing;
        }
        public static bool AllowSetupPrice(int strategy)
        {
            return strategy == (int)PricingStrategyEnum.PricePerUnitPlusSetupPrice;
        }
    }    

}

public static class PricingUnits
{
    public const int PerOneThousand = 1;
    public const int PerOne = 2;
    public const int PerAreaLarge = 3;
    public const int PerWeight = 4;
    public const int PerWeightLarge = 5;
}
