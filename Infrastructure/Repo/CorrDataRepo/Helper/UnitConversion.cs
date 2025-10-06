using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.InteropServices;
using System.Reflection;
using System.IO;
using corr.integration.infrastructure;
using System.Globalization;
using corr.ctidb.dbcontext;

namespace CTI.RollStockManagementService.Utilities
{
    public class UnitConversion
    {
        public static Units.UnitSystems? UnitSystemSetting;
        public static Units.Precision Fraction = Units.Precision.AS_16ths;

        public const string IN = "IN";
        public const string FT = "FT";
        public const string LB = "LB";
        public const string MSF = "MSF";
        public const string CSF = "CSF";
        public const string LF = "LF";
        public const string TN = "TN";
        public const string TS = "TS";
        public const string MM = "MM";
        public const string POUND = "POUND";
        public const string UOM_COST_PER_MSF = "$/MSF";
        public const string M = "M";

        [DllImport("kernel32.dll", EntryPoint = "LoadLibrary")]
        static extern int LoadLibrary([MarshalAs(UnmanagedType.LPStr)] string lpLibFileName);

        [DllImport("kernel32.dll", EntryPoint = "GetProcAddress")]
        static extern IntPtr GetProcAddress(int hModule, [MarshalAs(UnmanagedType.LPStr)] string lpProcName);

        [DllImport("kernel32.dll", EntryPoint = "FreeLibrary")]
        static extern bool FreeLibrary(int hModule);

        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        delegate double ConvertIntoCostPerArea(double Input, bool IsImperial);
        delegate double ConvertFromPricePerTonDelegate(double PricePerTon, double WeightPerArea, bool IsImperial);

        public static double? Save_AsUnit(Units.UnitDataTypes UOM, double? value)
        {
            return value.HasValue ? (double)Units.SaveAsUnit(UOM, value.GetValueOrDefault().ToString()) : value;
        }

        public static decimal? Save_AsUnit(Units.UnitDataTypes UOM, decimal? value)
        {
            return value.HasValue ? (decimal)Units.SaveAsUnit(UOM, value.GetValueOrDefault().ToString()) : value;
        }

        public static Units.UnitDataTypes GetUOM(Units.UnitDataTypes uom)
        {
            if (Fraction != Units.Precision.AS_16ths && uom == Units.UnitDataTypes.BOARD_DIMENSION)
                uom = Units.UnitDataTypes.PRECISE_BOARD_DIMENSION;
            return uom;
        }
        public static Units.UnitDataTypes GetUOM(int uom)
        {
            return GetUOM((Units.UnitDataTypes)uom);
        }

        public static double? ConvertFromUserInput(double? value, Units.UnitDataTypes UOM)
        {
            var result = Units.SaveAsUnit(UnitConversion.GetUOM(UOM), value.GetValueOrDefault().ToString(CultureInfo.InvariantCulture));

            if (result == null)
                return null;
            return (double?)result;
        }

        public static double? ConvertToMetric(string uom, double? value)
        {
            double? rValue = value;
            switch (uom.ToUpper())
            {
                case IN:
                    rValue = Units.SaveAsBoardDimension(Convert.ToDouble(value), Units.UnitSystems.Imperial, Units.Precision.AS_100ths);
                    break;
                case FT:
                case LF:
                    rValue = Save_AsUnit(Units.UnitDataTypes.LINEAL, value);
                    break;
                case LB:
                    rValue = Save_AsUnit(Units.UnitDataTypes.WEIGHT_OF_ROLL, value);
                    break;
                case MSF:
                    rValue = Save_AsUnit(Units.UnitDataTypes.AREA_LARGE, value);
                    break;
                case CSF:
                case TS:
                case TN:
                case UOM_COST_PER_MSF:
                    rValue = Save_AsUnit(Units.UnitDataTypes.COST_PER_AREA_ROLL, value);
                    break;
                case MM:
                    rValue = Units.SaveAsBoardDimension(Convert.ToDouble(value), Units.UnitSystems.Metric, Units.Precision.AS_100ths);
                    break;
                default:
                    break;
            }

            return rValue;
        }
        public static double ConvertToMetric(string uom, double value)
        {
            double rValue = value;
            if (string.IsNullOrEmpty(uom))
                return rValue;
            switch (uom.ToUpper())
            {
                case IN:
                    rValue = Units.SaveAsBoardDimension(value, Units.UnitSystems.Imperial, Units.Precision.AS_100ths);
                    break;
                case FT:
                case LF:
                    rValue = Save_AsUnit(Units.UnitDataTypes.LINEAL, value).Value;
                    break;
                case LB:
                case POUND:
                    rValue = Save_AsUnit(Units.UnitDataTypes.WEIGHT_OF_ROLL, value).Value;
                    break;
                case MSF:
                    rValue = Save_AsUnit(Units.UnitDataTypes.AREA_LARGE, value).Value;
                    break;
                case CSF:
                case TS:
                case TN:
                case UOM_COST_PER_MSF:
                    rValue = Save_AsUnit(Units.UnitDataTypes.COST_PER_AREA_ROLL, value).Value;
                    break;
                case MM:
                    rValue = Units.SaveAsBoardDimension(Convert.ToDouble(value), Units.UnitSystems.Metric, Units.Precision.AS_100ths);
                    break;
                default:
                    break;
            }

            return rValue;
        }

        public static double ConvertToMetricCostEXT(double cost, double? millWidth, double lineal)
        {
            if (millWidth == null || millWidth == 0 || lineal == 0)
                return 0;
            return cost / (lineal * millWidth.Value);
        }

        public static double? Display_AsUnit(Units.UnitDataTypes UOM, double? value)
        {
            if (!value.HasValue)
            {
                return value;
            }

            double displayValue = value.GetValueOrDefault();

            switch (UOM)
            {
                case Units.UnitDataTypes.WEIGHT_LARGE:
                    displayValue = Units.AsWeightLarge(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.WEIGHT_SMALL:
                    displayValue = Units.AsWeightSmall(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.BASIS_WEIGHT:
                    displayValue = Units.AsBasisWeight(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.WEIGHT_OF_ROLL:
                    displayValue = Units.AsWeightOfRoll(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.AREA_LARGE:
                    displayValue = Units.AsAreaLarge(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.AREA_SMALL:
                    displayValue = Units.AsAreaSmall(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.LINEAL:
                    displayValue = Units.AsLineal(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.LINEAL_LARGE:
                    displayValue = Units.AsLinealLarge(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.GLUE_LINE_LARGE:
                    displayValue = Units.AsGlueLineLarge(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.BOARD_DIMENSION:
                case Units.UnitDataTypes.PRECISE_BOARD_DIMENSION:
                    displayValue = Units.AsBoardDimension(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.VOLUME:
                    displayValue = Units.AsVolume(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.DISTANCE:
                    displayValue = Units.AsDistance(value.GetValueOrDefault());
                    break;
                case Units.UnitDataTypes.COST_PER_AREA_ROLL:
                    displayValue = Units.AsCostPerAreaRoll(value.GetValueOrDefault());
                    break;
            }
            return displayValue;
        }
        public static double ConvertFromPricePerTon(double PricePerTon, double WeightPerArea, bool IsImperial)

        {

            string codeBase = Assembly.GetExecutingAssembly().CodeBase;
            UriBuilder uri = new UriBuilder(codeBase);
            string path = Uri.UnescapeDataString(uri.Path);
            string ExecutionPath = Path.GetDirectoryName(path);
            string delphiDLLName = Path.Combine(ExecutionPath, "ConversionUtilityDLL.dll");
            string functionName = "ConvertFromPricePerTon";
            double CostPerArea = -1;

            int libHandle = 0;
            try
            {
                libHandle = LoadLibrary(delphiDLLName);


                try
                {

                    var ConvertFromPricePerTonAddress = GetProcAddress(libHandle, functionName);
                    if (ConvertFromPricePerTonAddress == IntPtr.Zero)
                    {

                        return -1;
                    }

                    var exportFunction = (ConvertFromPricePerTonDelegate)System.Runtime.InteropServices.Marshal.GetDelegateForFunctionPointer(ConvertFromPricePerTonAddress, typeof(ConvertFromPricePerTonDelegate));
                    CostPerArea = exportFunction(PricePerTon, WeightPerArea, IsImperial);

                }
                catch (Exception exception)
                {

                }
            }
            finally
            {
                if (libHandle != 0)
                {
                    FreeLibrary(libHandle);
                }

            }


            return CostPerArea;
        }


        public static double ConverToCostPerArea(double Input, bool IsImperial)
        {
            string codeBase = Assembly.GetExecutingAssembly().CodeBase;
            UriBuilder uri = new UriBuilder(codeBase);
            string path = Uri.UnescapeDataString(uri.Path);
            string ExecutionPath = Path.GetDirectoryName(path);
            string delphiDLLName = Path.Combine(ExecutionPath, "ConversionUtilityDLL.dll");
            string functionName = "ConvertIntoCostPerArea";
            double CostPerArea = -1;

            int libHandle = 0;
            try
            {
                libHandle = LoadLibrary(delphiDLLName);

                try
                {

                    var ConvertIntoCostPerAreaAddress = GetProcAddress(libHandle, functionName);
                    if (ConvertIntoCostPerAreaAddress == IntPtr.Zero)
                    {

                        return -1;
                    }

                    var exportFunction = (ConvertIntoCostPerArea)System.Runtime.InteropServices.Marshal.GetDelegateForFunctionPointer(ConvertIntoCostPerAreaAddress, typeof(ConvertIntoCostPerArea));
                    CostPerArea = exportFunction(Input, IsImperial);

                }
                catch (Exception exception)
                {

                }
            }
            finally
            {
                if (libHandle != 0)
                {
                    FreeLibrary(libHandle);
                }

            }


            return CostPerArea;
        }

        public static int GetPowerOfTenMultiple(int defDollarDecimalPlaces = 4)
        {
            return (int)System.Math.Pow(10.0, defDollarDecimalPlaces);
        }

        public static string ConvertToUserDisplay(double? value, Units.UnitDataTypes UOM)
        {
            return Convert.ToDouble(Units.DisplayAsUnit(UnitConversion.GetUOM(UOM), value.GetValueOrDefault())).ToString(CultureInfo.InvariantCulture);
        }

        static int defDollarDecimalPlaces;
        static string defCurrSymbol;
        static bool isCurrencySet;
        static int defMetricTwoDecimalPlaces = 2;

        public static void setDefaultCurrency(CorrDataDbContext context, int defaultPlantLink)
        {
            if (!isCurrencySet)
            {
                var settings = context.ConfigSettings.Where(p => p.Item == "PBS;Configuration;Default Dollar Decimal Places").FirstOrDefault();
                defDollarDecimalPlaces = settings != null ? Convert.ToInt32(settings.Setting) : 4;
                var defCurrencyLink = context.Plants.FirstOrDefault(p => p.Plantlink == defaultPlantLink)?.FunctionalCurrencyLink ?? 0;
                var defCurrency = context.Currencies.FirstOrDefault(p => p.CurrencyLink == defCurrencyLink);
                defCurrSymbol = defCurrency?.CurrSymbol;
                isCurrencySet = true;
            }
        }

        public static string getDefaultCurrency()
        {
            return isCurrencySet ? defCurrSymbol : string.Empty;
        }
    }
}