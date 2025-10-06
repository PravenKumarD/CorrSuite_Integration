using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Diagnostics;

namespace corr.integration.infrastructure
{
    public class Math
    {
        public const double VERY_SMALL_DOUBLE = 0.0000001;

        public Math()
        {
        }

        public static double DoubleRound(double d)
        {
            return System.Math.Floor(d + 0.5);
        }

        public static int RoundBy(int x, int p)
        {
            return (x / p) * p;
        }

        public static double DoublePrecision(double d, int iPrecision)
        {
            int pow10 = (int)System.Math.Pow(10, iPrecision);
            return System.Math.Floor(d * pow10 + 0.5) / pow10;
        }

        public static decimal DecimalPrecision(decimal d1, int iPrecision)
        {
            decimal d = (decimal)d1;
            int pow10 = (int)System.Math.Pow(10, iPrecision);
            return System.Math.Floor(d * pow10 + 0.5m) / pow10;
        }

        public static decimal DecimalPrecision(double d, int iPrecision)
        {
            return DecimalPrecision((decimal)d, iPrecision);
        }

        public static bool AboutEqual(double a, double b, double p)
        {
            if (System.Math.Abs(a - b) <= p)
                return true;

            return false;
        }

        public static bool AboutEqual(double a, double b)
        {
            return AboutEqual(a, b, VERY_SMALL_DOUBLE);
        }

        public static int MinMax(int originalValue, int lowerBoundary, int upperBoundary)
        {
            if (originalValue > upperBoundary)
                return upperBoundary;
            if (originalValue < lowerBoundary)
                return lowerBoundary;
            return originalValue;
        }

        public static double MinMax(double originalValue, double lowerBoundary, double upperBoundary)
        {
            if (originalValue > upperBoundary)
                return upperBoundary;
            if (originalValue < lowerBoundary)
                return lowerBoundary;
            return originalValue;
        }


        public static bool GoodInteger(string I, bool bSignAllowed, out int validInt)
        {
            double d;
            bool Result;
            if (bSignAllowed)
                Result = Double.TryParse(I, System.Globalization.NumberStyles.Integer, System.Globalization.NumberFormatInfo.CurrentInfo, out d);
            else
                Result = Double.TryParse(I, System.Globalization.NumberStyles.AllowTrailingWhite | System.Globalization.NumberStyles.AllowLeadingWhite, System.Globalization.NumberFormatInfo.CurrentInfo, out d);
            validInt = (int)d;
            return Result;
        }

        public static bool GoodInteger(string I, bool bSignAllowed)
        {
            int tmp;
            return GoodInteger(I, bSignAllowed, out tmp);
        }

        public static bool GoodInteger(string I)
        {
            return GoodInteger(I, true);
        }

        public static bool GoodInteger(string I, out int validInt)
        {
            return GoodInteger(I, true, out validInt);
        }


        public static bool GoodDouble(string I)
        {
            double d;
            return GoodDouble(I, out d);
        }

        public static bool GoodDouble(string I, out double validDouble)
        {
            try
            {
                return Double.TryParse(I, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out validDouble);
            }
            catch
            {
                validDouble = 0;
                return false;
            }
        }

        /// <summary>
        /// Formats a value as a Standard Double (with forced "." for delimiter and no thousands delimiter)
        /// </summary>
        /// <param name="dValue"></param>
        /// <returns></returns>
        public static string FormatStandardDouble(double dValue)
        {
            string sFormatted;

            if (dValue == System.Math.Round(dValue))
                sFormatted = string.Format("{0}", System.Math.Round(dValue));
            else
                sFormatted = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0000000000}", dValue);

            return sFormatted;
        }
        /// <summary>
        /// Checks if the string is a Standard Double (with forced "." for delimiter and no thousands delimiter)
        /// </summary>
        /// <param name="asText"></param>
        /// <returns></returns>
        public static bool GoodStandardDouble(string asText)
        {
            if (asText == "") return false;

            string asInt;
            string asDec;

            int iPos = asText.IndexOf(".");

            if (iPos == -1)
            {
                asInt = asText;
                asDec = "";
            }
            else
            {
                asInt = asText.Substring(1, iPos - 1);
                asDec = asText.Substring(iPos + 1, asText.Length - iPos);
            }

            if (asInt == "" && asDec == "")
                return false;

            if (asInt != "" && !GoodInteger(asInt))
                return false;

            if (asDec != "" && !GoodInteger(asDec, false))
                return false;

            return true;

        }

        public static double ToStandardDouble(string asText)
        {
            double dResult = 0;

            try
            {
                asText.Replace(".", System.Globalization.NumberFormatInfo.CurrentInfo.NumberDecimalSeparator);

                dResult = Convert.ToDouble(asText);
            }
            catch
            {
                throw new Exception("Invalid standard double: " + asText);
            }

            return dResult;
        }
        static public double ConvertToDouble(object val, double defaultVal = 0)
        {
            double value = defaultVal;
            string inputValue = val != null ? val.ToString().Replace(",", ".") : "0";
            if (inputValue != null && !double.TryParse(inputValue, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out value))
            {
                Debug.WriteLine(string.Format("Errors in converting to double {0} ", inputValue));
            }
            return value;
        }
        public static double ToStandardDoubleDef(string asText, double dDefault)
        {
            if (!GoodStandardDouble(asText))
                return dDefault;

            double dResult = dDefault;

            try
            {
                asText.Replace(".", System.Globalization.NumberFormatInfo.CurrentInfo.NumberDecimalSeparator);

                dResult = Math.ToDoubleDef(asText, dDefault);
            }
            catch
            {
                dResult = dDefault;
            }

            return dResult;
        }

        public static double ToDoubleDef(string asText, double dDefault)
        {
            double dResult;

            if (!GoodDouble(asText, out dResult))
                dResult = dDefault;

            return dResult;
        }

        public static int ToIntDef(string asText, int iDefault)
        {
            int iResult;

            if (!GoodInteger(asText, out iResult))
                iResult = iDefault;

            return iResult;
        }
        //---------------------------------------------------------------------------

        public static double GetLinealForDiameters(double d1, double d2, double caliper)
        {
            double lineal;
            double d3;

            if (d2 > d1)
            { d3 = d1; d1 = d2; d2 = d3; }

            if (caliper > 0)
                lineal = ((d1 * d1) - (d2 * d2)) * 0.78009 / caliper;
            else
                lineal = 0;

            if (lineal < 0) lineal = 0;

            return lineal;
        }

        public static double GetDiameterForLineal(double lineal, double d2, double caliper)
        {
            double diameter;

            double q = (d2 * d2) + caliper * lineal / 0.78009;

            if (q > 0)
            {
                diameter = System.Math.Sqrt(q);
            }
            else
            {
                diameter = 0;
            }
            return diameter;
        }

        public static double GetWeightForLineal(double lineal, double width, double weightperarea)
        {
            double weight = (((lineal * width) / 1000) * weightperarea);
            return weight;
        }

        public static double GetLinealForDiametersAndInitData(double d1, double d2, double il, double id)
        {
            //d1 - Current Diameter
            //d2 - Core Diamter
            //id - Ininital Diameter
            //il - Initial Lineal

            double d3;

            if (d2 > d1)
            { d3 = d1; d1 = d2; d2 = d3; }

            double lineal = ((double)il * (d1 * d1 - d2 * d2)) / (id * id - d2 * d2);

            return lineal;
        }

        public static double GetDiameterForLinealAndInitData(double lineal, double d2, double il, double id)
        {
            //lineal - Current Lineal
            //d2 - Core Diamter
            //id - Ininital Diameter
            //il - Initial Lineal

            double d1 = System.Math.Sqrt(d2 * d2 + lineal * (id * id - d2 * d2) / il);

            return d1;
        }


        public static string ToFraction(double input, int fractionBase)
        {
            return ToFraction(input, fractionBase, false);
        }
        public static string ToFraction(double input, int fractionBase, bool useIrreducibleFraction)
        {
            if (fractionBase <= 0)
                throw new Exception(string.Format("Invalid fraction base: {0}", fractionBase));

            bool isInputNegative = false;
            string result;

            if (input < 0)
            {
                isInputNegative = true;
                input = -input;
            }

            double partInt = System.Math.Floor(input);
            double partFraction = input - partInt;

            int wholeBaseParts = Convert.ToInt32(System.Math.Round(partFraction * fractionBase));

            while (wholeBaseParts >= fractionBase)
            {
                partInt++;
                wholeBaseParts -= fractionBase;
            }

            if (useIrreducibleFraction && wholeBaseParts > 0)
            {
                int hcf = FindHCF(wholeBaseParts, fractionBase);
                wholeBaseParts = wholeBaseParts / hcf;
                fractionBase = fractionBase / hcf;
            }

            if (partInt > 0 && wholeBaseParts > 0)
                result = string.Format("{0} {1}/{2}", partInt, wholeBaseParts, fractionBase);
            else if (partInt > 0)
                result = string.Format("{0}", partInt);
            else if (wholeBaseParts > 0)
                result = string.Format("{0}/{1}", wholeBaseParts, fractionBase);
            else
                result = "0";

            if (isInputNegative)
                result = "-" + result;


            return result;
        }

        public static int FindHCF(int x, int y)
        {
            if (x == 0 || y == 0)
                return 0;

            int a = System.Math.Abs(x);
            int b = System.Math.Abs(y);

            if (a < b)
            {
                int z = a;
                a = b;
                b = z;
            }

            int t = 1;

            while (b != 0)
            {
                t = b;
                b = a % b;
                a = t;
            }

            return t;
        }
    }

	/// <summary>
    /// This class converts units and displays specific labels
    /// </summary>
    public class Units
    {
        /// <summary>
        ///  Units: Metric or Imperial 
        /// </summary>
        public enum UnitSystems { Metric, Imperial };

        /// <summary>
        /// Precision
        /// </summary>
        public enum Precision
        {
            AS_ANY = -1,
            AS_INTEGER = 0,
            AS_10ths = 1,
            AS_100ths = 2,
            AS_1000ths = 3,
            AS_10000ths = 4,
            AS_100000ths = 5,
            AS_1000000ths = 6,
            AS_16ths = 0x0401,
            AS_32nds = 0x0402,
            AS_8ths = 0x0403,
            AS_16ths_Fraction = 0x0411,
            AS_32nds_Fraction = 0x0412,
            AS_8ths_Fraction = 0x0413,
            AS_16ths_Fraction_RF = 0x0421,
            AS_32nds_Fraction_RF = 0x0422,
            AS_8ths_Fraction_RF = 0x0423,
            AS_Decimal = 0x0431,
        };

        /// <summary>
        /// 
        /// </summary>
        public enum UnitDataTypes
        {
            OTHER = 0,
            INTEGER = 1,
            FLOAT = 2,
            STRING = 3,
            CHAR = 4,
            BOOLEAN = 5,
            AREA_LARGE = 1001,
            AREA_SMALL = 1002,
            BOARD_DIMENSION = 2001,
            LINEAL = 2002,
            CALIPER = 2003,
            SCORE_GAP = 2004,
            SCORE_OFFSET = 2005,
            LINEAL_LARGE = 2006,
            PRECISE_BOARD_DIMENSION = 2007,
            VOLUME = 3001,
            WEIGHT_LARGE = 4001,
            WEIGHT_SMALL = 4002,
            BASIS_WEIGHT = 4004,
            MOISTURE = 5001,
            COST_PER_AREA_LARGE = 6001,
            COST_PER_AREA_SMALL = 6002,
            FIXED_COST = 6003,
            COST_PER_LINEAL = 6004,
            COST_PER_WEIGHT_LARGE = 6005,
            COST_PER_AREA_ROLL = 6006,
            COST_PER_AREA_ROLL_PRECISE = 6007,
            DATE = 8001,
            TIME = 8002,
            DATETIME = 8003,
            DURATION = 9001,
            FILENAME = 10001,
            PATH = 10002,
            FILE = 10003,
            COLOR = 11001,
            LINEAL_SPEED = 12001,
            WEIGHT_OF_ROLL = 12002,
            PASSWORD = 12003,
            STRING_INTEGERS = 12004,
            REPORTTYPE = 12005,
            WIDTH_OF_ROLL = 12006,
            WEIGHT_PER_WIDTH = 12007,

            GLUE_LINE_LARGE = 13001, // Thousand Glue Line inch/cm
            PER_UNIT = 14001,
            DISTANCE = 14002, //Distance store in database as km, display miles for imperial.
            PREREQ_CHECK = 15001
        }

        /// <summary>
        /// Current system
        /// </summary>
        static UnitSystems gblUnitSystem = UnitSystems.Metric;

        public static int INCHES_PER_FOOT = 12;
        public static double METERS_PER_INCH = 0.0254;
        public static double SQMETER_PER_SQFEET = 0.09290304;
        public static double CUBICMETER_PER_CUBICFEET = 0.028316846592;
        public static double LBS_PER_KG = 2.2046226;
        public static double IMPTON_PER_TON = (2 / LBS_PER_KG);
        public static double KM_PER_MILE = 1.609344;

        /// <summary>
        /// Creates DateTime format string of the type MM/dd or dd/MM or similar
        /// depending on the provided DateTimeFormatInfo.
        /// Use System.Globalization.DateTimeFormatInfo.CurrentInfo for current DateTimeFormatInfo.
        /// </summary>
        /// <param name="di"></param>
        /// <returns></returns>
        public static string ShortDateNoYearFormat(System.Globalization.DateTimeFormatInfo di)
        {
            string sShortDate_System = di.ShortDatePattern;
            string sDateSeparator_System = di.DateSeparator;
            string sShortDate_CTI = "";

            int iPosDay = sShortDate_System.IndexOf("dd");
            if (iPosDay < 0) iPosDay = sShortDate_System.IndexOf("d");

            int iPosMonth = sShortDate_System.IndexOf("MM");
            if (iPosMonth < 0) iPosDay = sShortDate_System.IndexOf("M");

            if (iPosDay > iPosMonth)
                sShortDate_CTI = "M" + sDateSeparator_System + "dd";
            else
                sShortDate_CTI = "dd" + sDateSeparator_System + "M";

            return sShortDate_CTI;
        }

        public static DateTime ParseBorlandTime(double borlandValue)
        {
            DateTime dateTime;
            try
            {
                dateTime = new DateTime(1899, 12, 30) + TimeSpan.FromDays(borlandValue);
            }
            catch
            {
                dateTime = DateTime.Today;
            }

            return dateTime;
        }
        public static double FormatBorlandTime(DateTime dateTimeValue)
        {
            TimeSpan timeSpan = (dateTimeValue - new DateTime(1899, 12, 30));
            return timeSpan.TotalDays;
        }

        static string[,] asFormatDigits = new string[8, 2];

        static string asCurrencySymbol = "$";
        static string asCurrencySymbol_Default = "$";

        static string asValue;

        static Units()
        {
            InitializeDisplayNamesPRC();
            SetCurrencySymbol(System.Globalization.RegionInfo.CurrentRegion.CurrencySymbol);
        }

        /// <summary>
        ///  Sets current unit system
        /// </summary>
        /// <param name="UnitSystem">Current Unit System</param>
        /// <returns>New unit System </returns>
        public static UnitSystems SetUnitSystem(UnitSystems UnitSystem)
        {
            UnitSystems result = gblUnitSystem;
            gblUnitSystem = UnitSystem;
            return result;
        }

        public static void SetCurrencySymbol(string currencySumbol)
        {
            asCurrencySymbol = currencySumbol;
        }
        /// <summary>
        ///  Gets current unit system
        /// </summary>
        /// <returns>Current unit system</returns>
        public static UnitSystems GetUnitSystem()
        {
            return gblUnitSystem;
        }

        /// <summary>
        /// Initialize all names, should be only called from constructor and only ones.
        /// </summary>
        static void InitializeDisplayNamesPRC()
        {
            int idxShort = 0;
            int idxLong = 1;

            asFormatDigits[0, idxShort] = "0";
            asFormatDigits[0, idxLong] = "#,##0";
            asFormatDigits[1, idxShort] = "0.0";
            asFormatDigits[1, idxLong] = "#,##0.0";
            asFormatDigits[2, idxShort] = "0.00";
            asFormatDigits[2, idxLong] = "#,##0.00";
            asFormatDigits[3, idxShort] = "0.000";
            asFormatDigits[3, idxLong] = "#,##0.000";
            asFormatDigits[4, idxShort] = "0.0000";
            asFormatDigits[4, idxLong] = "#,##0.0000";
            asFormatDigits[5, idxShort] = "0.00000";
            asFormatDigits[5, idxLong] = "#,##0.00000";
            asFormatDigits[6, idxShort] = "0.000000";
            asFormatDigits[6, idxLong] = "#,##0.000000";
            asFormatDigits[7, idxShort] = "0.####";
            asFormatDigits[7, idxLong] = "#,##0.####";
        }

        public static int GetNumberOfDigitsForPrecision(Precision p)
        {
            int numberOfDigits = 0;
            switch (p)
            {
                case Precision.AS_INTEGER:
                case Precision.AS_ANY:
                case Precision.AS_8ths_Fraction:
                case Precision.AS_8ths_Fraction_RF:
                case Precision.AS_16ths_Fraction:
                case Precision.AS_16ths_Fraction_RF:
                case Precision.AS_32nds_Fraction:
                case Precision.AS_32nds_Fraction_RF:
                    numberOfDigits = 0;
                    break;
                case Precision.AS_10ths:
                case Precision.AS_8ths:
                    numberOfDigits = 1;
                    break;
                case Precision.AS_16ths:
                case Precision.AS_32nds:
                case Precision.AS_100ths:
                    numberOfDigits = 2;
                    break;
                case Precision.AS_1000ths:
                    numberOfDigits = 3;
                    break;
                case Precision.AS_10000ths:
                    numberOfDigits = 4;
                    break;
                case Precision.AS_100000ths:
                    numberOfDigits = 5;
                    break;
                case Precision.AS_1000000ths:
                    numberOfDigits = 6;
                    break;
                case Precision.AS_Decimal:
                    numberOfDigits = 7;
                    break;
            }

            return numberOfDigits;
        }

        public static string GetUnitFormat(UnitDataTypes unitType, bool longFormat)
        {
            return GetUnitFormat(UnitPrecision(unitType), gblUnitSystem, longFormat);
        }

        public static string GetUnitFormat(Precision precision, bool longFormat)
        {
            return GetUnitFormat(precision, gblUnitSystem, longFormat);
        }

        public static string GetUnitFormat(Precision precision, UnitSystems unitSystem, bool longFormat)
        {
            string result = "";
            int idx = (longFormat ? 1 : 0);

            int numberOfDigits = GetNumberOfDigitsForPrecision(precision);

            if (numberOfDigits >= 0 && numberOfDigits < asFormatDigits.Length)
                result = asFormatDigits[numberOfDigits, idx];
            else
                result = "0.";

            return result;
        }

        /// <summary>
        /// Get Precision for units for configuration dialog
        /// </summary>
        /// <param name="UnitType">Unit Type</param>
        /// <param name="UnitSystem">Unit System</param>
        /// <returns>Precision</returns>
        public static Precision UnitPrecision(UnitDataTypes UnitType)
        {
            return UnitPrecisionPRC(UnitType, gblUnitSystem);
        }

        public static Precision UnitPrecisionPRC(UnitDataTypes UnitType, UnitSystems UnitSystem)
        {
            Precision iPrecision = Precision.AS_INTEGER;

            switch (UnitType)
            {
                case UnitDataTypes.AREA_LARGE: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.AREA_SMALL: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.BOARD_DIMENSION: iPrecision = (UnitSystem == UnitSystems.Metric) ? Precision.AS_INTEGER : Precision.AS_16ths; break;
                case UnitDataTypes.PRECISE_BOARD_DIMENSION: iPrecision = (UnitSystem == UnitSystems.Metric) ? Precision.AS_10ths : Precision.AS_Decimal; break;
                case UnitDataTypes.LINEAL: iPrecision = Precision.AS_INTEGER; break;
                case UnitDataTypes.COST_PER_LINEAL: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.CALIPER: iPrecision = (UnitSystem == UnitSystems.Metric) ? Precision.AS_1000ths : Precision.AS_1000ths; break;
                case UnitDataTypes.SCORE_GAP: iPrecision = Precision.AS_1000ths; break;
                case UnitDataTypes.SCORE_OFFSET: iPrecision = (UnitSystem == UnitSystems.Metric) ? Precision.AS_INTEGER : Precision.AS_16ths; break;
                case UnitDataTypes.WEIGHT_LARGE: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.WEIGHT_SMALL: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.BASIS_WEIGHT: iPrecision = Precision.AS_10ths; break;
                case UnitDataTypes.MOISTURE: iPrecision = Precision.AS_10ths; break;
                case UnitDataTypes.COST_PER_AREA_LARGE: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.COST_PER_AREA_SMALL: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.COST_PER_AREA_ROLL: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.COST_PER_AREA_ROLL_PRECISE: iPrecision = Precision.AS_10000ths; break;
                case UnitDataTypes.COST_PER_WEIGHT_LARGE: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.FIXED_COST: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.LINEAL_SPEED: iPrecision = Precision.AS_INTEGER; break;
                case UnitDataTypes.WEIGHT_OF_ROLL: iPrecision = Precision.AS_INTEGER; break;
                case UnitDataTypes.WEIGHT_PER_WIDTH: iPrecision = Precision.AS_100ths; break;
                case UnitDataTypes.WIDTH_OF_ROLL: iPrecision = (UnitSystem == UnitSystems.Metric) ? Precision.AS_INTEGER : Precision.AS_8ths; break;
                case UnitDataTypes.VOLUME: iPrecision = Precision.AS_INTEGER; break;
                case UnitDataTypes.GLUE_LINE_LARGE: iPrecision = Precision.AS_1000ths; break;
                case UnitDataTypes.PER_UNIT: iPrecision = Precision.AS_INTEGER; break;
                case UnitDataTypes.DISTANCE: iPrecision = Precision.AS_1000ths; break;
            }

            return iPrecision;
        }

        public static string UnitName(UnitDataTypes UnitType, bool longDescription)
        {
            return UnitNamePRC(UnitType, longDescription, gblUnitSystem);
        }

        private static StringDictionary dictionaryCachedUnitNames = new StringDictionary();
        public static string UnitNamePRC(UnitDataTypes UnitType, bool longDescription, UnitSystems UnitSystem)
        {
            var unitNameResource =
                string.Format("Units_{0}_{1}_{2}",
                longDescription ? "Long" : "Short",
                UnitSystem == UnitSystems.Metric ? "Metric" : "Imperial",
                Enum.GetName(typeof(UnitDataTypes), UnitType));

            if (dictionaryCachedUnitNames.ContainsKey(unitNameResource))
                return dictionaryCachedUnitNames[unitNameResource];

            var unitName = unitNameResource;
            if (string.IsNullOrEmpty(unitName))
            {
                unitName = "";
            }

            if (asCurrencySymbol_Default != asCurrencySymbol)
            {
                bool bCheckForCurrency = false;
                switch (UnitType)
                {
                    case UnitDataTypes.COST_PER_AREA_LARGE: bCheckForCurrency = true; break;
                    case UnitDataTypes.COST_PER_AREA_SMALL: bCheckForCurrency = true; break;
                    case UnitDataTypes.COST_PER_WEIGHT_LARGE: bCheckForCurrency = true; break;
                    case UnitDataTypes.COST_PER_AREA_ROLL: bCheckForCurrency = true; break;
                    case UnitDataTypes.COST_PER_AREA_ROLL_PRECISE: bCheckForCurrency = true; break;
                }
                if (bCheckForCurrency)
                {
                    unitName = unitName.Replace(asCurrencySymbol_Default, asCurrencySymbol);
                }
            }

            dictionaryCachedUnitNames[unitNameResource] = unitName;

            return unitName;
        }

        static double AsAreaLargePRC(UnitSystems Units, double dInput)
        {
            // thousand square meters for input
            // returns MSF for imperial, MSM for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return (dInput / SQMETER_PER_SQFEET);

        }

        static double AsAreaSmallPRC(UnitSystems Units, double dInput)
        {
            // thousand square meters for input
            // returns square feet for imperial, Square meters for metric

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
                return (dInput * 1000 / SQMETER_PER_SQFEET);
        }

        static double AsBasisWeightPRC(UnitSystems Units, double dInput)
        {
            // kilgrams per MSM for input
            // returns pounds per MSF for imperial, kg per MSM for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return (dInput * LBS_PER_KG * SQMETER_PER_SQFEET);

        }

        static int AsBoardDimensionIntPRC(UnitSystems Units, double dInput, Precision Fraction)
        {
            // meters for input
            // return 16ths (or 32nds) for imperial, mm for metric
            if (Units == UnitSystems.Metric)
                return (int)System.Math.Round(dInput * 1000);
            else
            {
                double dInches = dInput / METERS_PER_INCH;
                if (Fraction == Precision.AS_16ths || Fraction == Precision.AS_16ths_Fraction || Fraction == Precision.AS_16ths_Fraction_RF)
                    return (int)System.Math.Round(dInches * 16);
                else if (Fraction == Precision.AS_32nds || Fraction == Precision.AS_32nds_Fraction || Fraction == Precision.AS_32nds_Fraction_RF)
                    return (int)System.Math.Round(dInches * 32);
                else
                    return 0;  //not supported
            }
        }

        static double AsBoardDimensionPRC(UnitSystems Units, double dInputOriginal, Precision Fraction)
        {
            // meters for input
            // Fraction decides where imperial return value is
            // as decimal 16ths, decimal 32nds or decimal 10ths, 100ths etc.
            // returns inches for imperial, mm for metric

            bool isNegative = (dInputOriginal < 0);
            double dInput = System.Math.Abs(dInputOriginal);
            double dResult;

            if (Units == UnitSystems.Metric)
            {
                dResult = dInput * 1000;
            }
            else
            {
                double dInches = dInput / METERS_PER_INCH;
                int iWholeInches = (int)System.Math.Floor(dInches);
                double dFractionInches = dInches - iWholeInches;

                if (Fraction == Precision.AS_ANY || Fraction == Precision.AS_Decimal)
                {
                    dResult = iWholeInches + dFractionInches;
                }
                else if (Fraction == Precision.AS_10ths)
                {
                    dResult = iWholeInches + Math.DoublePrecision(dFractionInches, 2);
                }
                else if (Fraction == Precision.AS_100ths)
                {
                    dResult = iWholeInches + Math.DoublePrecision(dFractionInches, 3);
                }
                else if (Fraction == Precision.AS_1000ths)
                {
                    dResult = iWholeInches + Math.DoublePrecision(dFractionInches, 4);
                }
                else if (Fraction == Precision.AS_10000ths)
                {
                    dResult = iWholeInches + Math.DoublePrecision(dFractionInches, 5);
                }
                else if (Fraction == Precision.AS_100000ths)
                {
                    dResult = iWholeInches + Math.DoublePrecision(dFractionInches, 6);
                }
                else if (Fraction == Precision.AS_16ths || Fraction == Precision.AS_16ths_Fraction || Fraction == Precision.AS_16ths_Fraction_RF)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches * 16 / 100, 2);

                    if (dFraction >= 0.16)
                    {
                        iWholeInches = iWholeInches + 1;
                        dFraction = 0;
                    }

                    dResult = iWholeInches + dFraction;
                }
                else if (Fraction == Precision.AS_32nds || Fraction == Precision.AS_32nds_Fraction || Fraction == Precision.AS_32nds_Fraction_RF)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches * 32 / 100, 2);

                    if (dFraction >= 0.32)
                    {
                        iWholeInches = iWholeInches + 1;
                        dFraction = 0;
                    }

                    dResult = iWholeInches + dFraction;
                }
                else if (Fraction == Precision.AS_INTEGER)
                {
                    dResult = iWholeInches;
                }
                else
                {
                    dResult = 0;
                }
            }

            return (isNegative) ? (0 - dResult) : (dResult);
        }

        static double AsCaliperPRC(UnitSystems Units, double dInput)
        {
            // meters for input
            // returns inches for imperial, or millimeters for metric

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
                return dInput / METERS_PER_INCH;
        }

        static double AsCostPerLinealPRC(UnitSystems Units, double dInput)
        {
            // $/MSM for input
            // returns $/MSF for imperial, $/MSM for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * METERS_PER_INCH * INCHES_PER_FOOT;
        }

        static double AsCostPerAreaLargePRC(UnitSystems Units, double dInput)
        {
            // $/MSM for input
            // returns $/MSF for imperial, $/MSM for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return (dInput * SQMETER_PER_SQFEET);
        }

        static double AsCostPerAreaRollPRC(UnitSystems Units, double dInput)
        {
            // $/MSM for input
            // returns $/MSF for imperial, $/MSM for metric

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
                return (dInput * SQMETER_PER_SQFEET * 1000);
        }

        static double AsCostPerAreaSmallPRC(UnitSystems Units, double dInput)
        {
            // $/MSM for input
            // returns $/SF for imperial, $/SM for metric

            if (Units == UnitSystems.Metric)
                return dInput / 1000;
            else
                return dInput * SQMETER_PER_SQFEET / 1000;
        }

        static double AsCostPerAreaRollPrecisePRC(UnitSystems Units, double dInput)
        {
            // $/MSM for input
            // returns $/MSF for imperial, $/MSM for metric

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
                return (dInput * SQMETER_PER_SQFEET * 1000);
        }

        static double AsCostPerWeightLargePRC(UnitSystems Units, double dInput)
        {
            // $/Ton for input
            // returns $/Ton(imperial) for imperial, $/Ton for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return (dInput * IMPTON_PER_TON);
        }

        static double AsLinealPRC(UnitSystems Units, double dInput)
        {
            // meters for input
            // returns feet for imperial, meters for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / METERS_PER_INCH / INCHES_PER_FOOT;
        }

        static double AsLinealLargePRC(UnitSystems Units, double dInput)
        {
            // meters for input
            // returns 1000 feet for imperial, 1000 meters for metric

            if (Units == UnitSystems.Metric)
                return dInput / 1000;
            else
                return dInput / METERS_PER_INCH / INCHES_PER_FOOT / 1000;
        }

        // Thousand Glue Line inch/cm
        static double AsGlueLineLargePRC(UnitSystems Units, double dInput)
        {
            // meters for input
            // returns 1000 inch for imperial, 1000 cm for metric

            if (Units == UnitSystems.Metric)
                return dInput * 100.0 / 1000;
            else
                return dInput / METERS_PER_INCH / 1000;
        }

        static double AsDistancePRC(UnitSystems Units, double dInput)
        {
            // kilometers for input
            // returns miles for imperial, kilometer for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / KM_PER_MILE;
        }

        static double AsMoisturePRC(UnitSystems Units, double dInput)
        {
            // percentage for input
            // returns percentage for imperial, percentage for metric
            // divide the number by 100 in both cases...

            return dInput / 100;
        }

        static double AsScoreGapPRC(UnitSystems Units, double dInput, Precision Fraction)
        {
            // meters for input
            // returns inches for imperial, or millimeters for metric

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
                return dInput / METERS_PER_INCH;
        }

        static double AsScoreOffsetPRC(UnitSystems Units, double dInput, Precision Fraction)
        {
            // meters for input
            // Fraction decides where imperial return value is
            // as decimal 16ths or decimal 10ths.
            // returns inches for imperial, mm for metric

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
            {
                double dInches = Math.DoublePrecision(dInput / METERS_PER_INCH, 2);
                int iWholeInches = Convert.ToInt32(System.Math.Floor(dInches));
                double dFractionInches = dInches - iWholeInches;

                if (Fraction == Precision.AS_10ths)
                {
                    return iWholeInches + Math.DoublePrecision(dFractionInches, 2);
                }
                else if (Fraction == Precision.AS_16ths)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches * 16 / 100, 2);

                    if (dFraction > 0.15)
                    {
                        iWholeInches = iWholeInches + 1;
                        dFraction = 0;
                    }

                    return iWholeInches + dFraction;
                }
                return 0;
            }
        }

        static double AsWeightLargePRC(UnitSystems Units, double dInput)
        {
            // kilgrams for input
            // returns imperial tons for imperial, metric tons for metric

            if (Units == UnitSystems.Metric)
                return dInput / 1000;
            else
                return (dInput * LBS_PER_KG / 2000);
        }

        static double AsWeightSmallPRC(UnitSystems Units, double dInput)
        {
            // kilgrams for input
            // returns pounds for imperial, KG for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * LBS_PER_KG;
        }

        static double AsLinealSpeedPRC(UnitSystems Units, double dInput)
        {
            // meters/minute for input
            // returns feet/minute for imperial, meters/minute for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / METERS_PER_INCH / INCHES_PER_FOOT;
        }

        static double AsWeightOfRollPRC(UnitSystems Units, double dInput)
        {
            // kg for input
            // returns lb for imperial, kg for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * LBS_PER_KG;
        }

        static double AsWeightPerWidthPRC(UnitSystems Units, double dInput)
        {
            // kg/M for input
            // returns lb/inch for imperial, kg/M for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * LBS_PER_KG * METERS_PER_INCH;
        }


        static double AsWidthOfRollPRC(UnitSystems Units, double dInput, Precision Fraction)
        {
            // meters for input
            // Fraction decides where imperial return value is
            // as decimal 16ths or decimal 10ths.
            // returns inches for imperial, mm for metric

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
            {
                double dInches = Math.DoublePrecision(dInput / METERS_PER_INCH, 2);
                int iWholeInches = Convert.ToInt32(System.Math.Floor(dInches));
                double dFractionInches = dInches - iWholeInches;

                if (Fraction == Precision.AS_ANY)
                {
                    return dInput / METERS_PER_INCH;
                }
                else if (Fraction == Precision.AS_10ths)
                {
                    return iWholeInches + Math.DoublePrecision(dFractionInches, 1);
                }
                else if (Fraction == Precision.AS_100ths)
                {
                    return iWholeInches + Math.DoublePrecision(dFractionInches, 2);
                }
                else if (Fraction == Precision.AS_8ths)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches * 8 / 10, 1);

                    if (dFraction > 0.8)
                    {
                        iWholeInches = iWholeInches + 1;
                        dFraction = 0;
                    }

                    return iWholeInches + dFraction;
                }
                else if (Fraction == Precision.AS_16ths)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches * 16 / 100, 2);

                    if (dFraction > 0.15)
                    {
                        iWholeInches = iWholeInches + 1;
                        dFraction = 0;
                    }

                    return iWholeInches + dFraction;
                }
                return 0;
            }
        }

        static double AsVolumePRC(UnitSystems Units, double dInput)
        {
            // cubic meters for input
            // returns cubic feet for imperial, cubic meters for metric

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / CUBICMETER_PER_CUBICFEET;
        }


        static string DisplayAsAreaLargePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsAREA_LARGE on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.
            if (bDisplayOnly)
                asValue = AsAreaLargePRC(Units, dInput).ToString(asFormatDigits[2, 1]);
            else
                asValue = AsAreaLargePRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsAreaSmallPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsAREA_SMALL on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsAreaSmallPRC(Units, dInput).ToString(asFormatDigits[2, 1]);
            else
                asValue = AsAreaSmallPRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsBasisWeightPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsBASIS_WEIGHT on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.
            if (bDisplayOnly)
                asValue = AsBasisWeightPRC(Units, dInput).ToString(asFormatDigits[1, 1]);
            else
                asValue = AsBasisWeightPRC(Units, dInput).ToString(asFormatDigits[1, 0]);

            return asValue;
        }

        static string DisplayAsBoardDimensionPRC(UnitSystems Units, double dInput, Precision Fraction, bool bDisplayOnly)
        {
            // Calls AsBOARD_DIMENSION on input and returns formatted value
            // Fraction decides where imperial return value is
            // as decimal 16ths, 32nds, 10ths, 100ths etc.
            // returns '%0.#f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            int iDisplayIndex;

            if (bDisplayOnly)
                iDisplayIndex = 1;
            else
                iDisplayIndex = 0;

            if (Units == UnitSystems.Metric)
            {
                asValue = AsBoardDimensionPRC(Units, dInput, Fraction).ToString(asFormatDigits[0, iDisplayIndex]); //restored back to original 0 decimal place from 2
            }
            else
            {
                switch (Fraction)
                {
                    case Precision.AS_16ths_Fraction:
                    case Precision.AS_16ths_Fraction_RF:
                    case Precision.AS_32nds_Fraction:
                    case Precision.AS_32nds_Fraction_RF:
                        double dFormattedValue = AsBoardDimensionPRC(Units, dInput, Precision.AS_ANY);
                        int fractionBase = ((Fraction == Precision.AS_16ths_Fraction || Fraction == Precision.AS_16ths_Fraction_RF) ? 16 : 32);
                        bool rf = (Fraction == Precision.AS_16ths_Fraction_RF || Fraction == Precision.AS_32nds_Fraction_RF);
                        asValue = Math.ToFraction(dFormattedValue, fractionBase, rf);
                        break;
                    default:
                        asValue = AsBoardDimensionPRC(Units, dInput, Fraction).ToString(asFormatDigits[GetNumberOfDigitsForPrecision(Fraction), iDisplayIndex]);
                        break;
                }
            }

            return asValue;
        }

        static string DisplayAsCaliperPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsCaliper on input and returns formatted value
            // returns '%0.3f' for imperial,'%0.3f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (Units == UnitSystems.Metric)
            {
                if (bDisplayOnly)
                    asValue = AsCaliperPRC(Units, dInput).ToString(asFormatDigits[3, 1]);
                else
                    asValue = AsCaliperPRC(Units, dInput).ToString(asFormatDigits[3, 0]);
            }
            else
            {
                if (bDisplayOnly)
                    asValue = AsCaliperPRC(Units, dInput).ToString(asFormatDigits[3, 1]);
                else
                    asValue = AsCaliperPRC(Units, dInput).ToString(asFormatDigits[3, 0]);
            }

            return asValue;
        }

        static string DisplayAsCostPerLinealPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsCOST_PER_LINEAL on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.2f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                //asValue = AsCostPerLinealPRC(Units, dInput).ToString(asFormatDigits[2,1]);
                asValue = AsCostPerLinealPRC(Units, dInput).ToString("C");
            else
                asValue = AsCostPerLinealPRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsCostPerAreaLargePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsCOST_PER_AREA_LARGE on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.2f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                //asValue = AsCostPerAreaLargePRC(Units, dInput).ToString(asFormatDigits[2,1]);
                asValue = AsCostPerAreaLargePRC(Units, dInput).ToString("C");
            else
                asValue = AsCostPerAreaLargePRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsCostPerAreaRollPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsCOST_PER_AREA_LARGE on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.2f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                //				asValue = AsCostPerAreaRollPRC(Units, dInput).ToString(asFormatDigits[2,1]);
                asValue = AsCostPerAreaRollPRC(Units, dInput).ToString("C");
            else
                asValue = AsCostPerAreaRollPRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsCostPerAreaRollPrecisePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsCOST_PER_AREA_SMALL_PRICISE on input and returns formatted value
            // returns '%0.4f' for imperial,'%0.4f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsCostPerAreaRollPrecisePRC(Units, dInput).ToString(asFormatDigits[4, 1]);
            else
                asValue = AsCostPerAreaRollPrecisePRC(Units, dInput).ToString(asFormatDigits[4, 0]);

            return asValue;
        }

        static string DisplayAsCostPerWeightLargePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsCOST_PER_WEIGHT_LARGE on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.2f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                //				asValue = AsCostPerWeightLargePRC(Units, dInput).ToString(asFormatDigits[2,1]);
                asValue = AsCostPerWeightLargePRC(Units, dInput).ToString("C");
            else
                asValue = AsCostPerWeightLargePRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsCostPerAreaSmallPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsCOST_PER_AREA_SMALL on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.2f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                //				asValue = AsCostPerAreaSmallPRC(Units, dInput).ToString(asFormatDigits[2,1]);
                asValue = AsCostPerAreaSmallPRC(Units, dInput).ToString("C");
            else
                asValue = AsCostPerAreaSmallPRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsLinealPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsLineal on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsLinealPRC(Units, dInput).ToString(asFormatDigits[0, 1]);
            else
                asValue = AsLinealPRC(Units, dInput).ToString(asFormatDigits[0, 0]);

            return asValue;
        }

        static string DisplayAsLinealLargePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsLineal on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsLinealLargePRC(Units, dInput).ToString(asFormatDigits[0, 1]);
            else
                asValue = AsLinealLargePRC(Units, dInput).ToString(asFormatDigits[0, 0]);

            return asValue;
        }

        static string DisplayAsGlueLineLargePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsGlueLineLargePRC on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsGlueLineLargePRC(Units, dInput).ToString(asFormatDigits[0, 1]);
            else
                asValue = AsGlueLineLargePRC(Units, dInput).ToString(asFormatDigits[0, 0]);

            return asValue;
        }

        static string DisplayAsDistancePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsDistancePRC on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsDistancePRC(Units, dInput).ToString(asFormatDigits[0, 1]);
            else
                asValue = AsDistancePRC(Units, dInput).ToString(asFormatDigits[0, 0]);

            return asValue;
        }
        static string DisplayAsMoisturePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsMoisture on input and returns formatted value
            // returns '%0.1f' for imperial,'%0.1f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsMoisturePRC(Units, dInput).ToString(asFormatDigits[1, 1]);
            else
                asValue = AsMoisturePRC(Units, dInput).ToString(asFormatDigits[1, 0]);

            return asValue;
        }

        static string DisplayAsScoreGapPRC(UnitSystems Units, double dInput, Precision Fraction, bool bDisplayOnly)
        {
            // Calls AsCaliper on input and returns formatted value
            // returns '%0.3f' for imperial,'%0.3f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (Units == UnitSystems.Metric)
            {
                if (bDisplayOnly)
                    asValue = AsScoreGapPRC(Units, dInput, Fraction).ToString(asFormatDigits[3, 1]);
                else
                    asValue = AsScoreGapPRC(Units, dInput, Fraction).ToString(asFormatDigits[3, 0]);
            }
            else
            {
                if (bDisplayOnly)
                    asValue = AsScoreGapPRC(Units, dInput, Fraction).ToString(asFormatDigits[3, 1]);
                else
                    asValue = AsScoreGapPRC(Units, dInput, Fraction).ToString(asFormatDigits[3, 0]);
            }

            return asValue;
        }

        static string DisplayAsScoreOffsetPRC(UnitSystems Units, double dInput, Precision Fraction, bool bDisplayOnly)
        {
            // Calls AsSCORE_OFFSET on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (Units == UnitSystems.Metric)
            {
                if (bDisplayOnly)
                    asValue = AsScoreOffsetPRC(Units, dInput, Fraction).ToString(asFormatDigits[1, 1]);
                else
                    asValue = AsScoreOffsetPRC(Units, dInput, Fraction).ToString(asFormatDigits[1, 0]);
            }
            else
            {
                if (bDisplayOnly)
                    asValue = AsScoreOffsetPRC(Units, dInput, Fraction).ToString(asFormatDigits[2, 1]);
                else
                    asValue = AsScoreOffsetPRC(Units, dInput, Fraction).ToString(asFormatDigits[2, 0]);
            }

            return asValue;
        }

        static string DisplayAsWeightLargePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsWEIGHT_LARGE on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.2f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsWeightLargePRC(Units, dInput).ToString(asFormatDigits[2, 1]);
            else
                asValue = AsWeightLargePRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsWeightSmallPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsWEIGHT_SMALL on input and returns formatted value
            // returns '%0.2f' for imperial,'%0.2f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsWeightSmallPRC(Units, dInput).ToString(asFormatDigits[2, 1]);
            else
                asValue = AsWeightSmallPRC(Units, dInput).ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static string DisplayAsLinealSpeedPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsLineal on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsLinealPRC(Units, dInput).ToString(asFormatDigits[0, 1]);
            else
                asValue = AsLinealPRC(Units, dInput).ToString(asFormatDigits[0, 0]);

            return asValue;
        }

        static string DisplayAsWeightOfRollPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsWeight on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsWeightOfRollPRC(Units, dInput).ToString(asFormatDigits[0, 1]);
            else
                asValue = AsWeightOfRollPRC(Units, dInput).ToString(asFormatDigits[0, 0]);

            return asValue;
        }

        static string DisplayAsWeightPerWidthPRC(UnitSystems Units, double dInput, Precision Fraction, bool bDisplayOnly)
        {
            // Calls AsWeight on input and returns formatted value
            // returns '%0f' for imperial,'%0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.
            int iDisplayIndex;

            if (bDisplayOnly)
                iDisplayIndex = 1;
            else
                iDisplayIndex = 0;

            asValue = AsWeightPerWidthPRC(Units, dInput).ToString(asFormatDigits[GetNumberOfDigitsForPrecision(Fraction), iDisplayIndex]);

            return asValue;
        }

        static string DisplayAsWidthOfRollPRC(UnitSystems Units, double dInput, Precision Fraction, bool bDisplayOnly)
        {
            // Calls AsWeight on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.
            int iDisplayIndex;

            if (bDisplayOnly)
                iDisplayIndex = 1;
            else
                iDisplayIndex = 0;

            if (Units == UnitSystems.Metric)
            {
                asValue = AsWidthOfRollPRC(Units, dInput, Fraction).ToString(asFormatDigits[0, iDisplayIndex]);
            }
            else
            {
                switch (Fraction)
                {
                    case Precision.AS_8ths_Fraction:
                    case Precision.AS_8ths_Fraction_RF:
                    case Precision.AS_16ths_Fraction:
                    case Precision.AS_16ths_Fraction_RF:
                        double dFormattedValue = AsWidthOfRollPRC(Units, dInput, Precision.AS_ANY);
                        int fractionBase = ((Fraction == Precision.AS_8ths_Fraction || Fraction == Precision.AS_8ths_Fraction_RF) ? 8 : 16);
                        bool rf = (Fraction == Precision.AS_8ths_Fraction_RF || Fraction == Precision.AS_8ths_Fraction_RF);
                        asValue = Math.ToFraction(dFormattedValue, fractionBase, rf);
                        break;
                    default:
                        asValue = AsWidthOfRollPRC(Units, dInput, Fraction).ToString(asFormatDigits[GetNumberOfDigitsForPrecision(Fraction), iDisplayIndex]);
                        break;
                }
            }
            return asValue;
        }

        static string DisplayAsVolumePRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsVolume on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = AsVolumePRC(Units, dInput).ToString(asFormatDigits[0, 1]);
            else
                asValue = AsVolumePRC(Units, dInput).ToString(asFormatDigits[0, 0]);

            return asValue;
        }

        static string DisplayAsIntegerPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsInteger on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = dInput.ToString(asFormatDigits[0, 1]);
            else
                asValue = dInput.ToString(asFormatDigits[0, 0]);

            return asValue;
        }

        static string DisplayAsFloatPRC(UnitSystems Units, double dInput, bool bDisplayOnly)
        {
            // Calls AsFloat on input and returns formatted value
            // returns '%0.0f' for imperial,'%0.0f' for metric
            // If DisplayOnly is set to TRUE, then format for reporting
            // i.e. use commas, etc.

            if (bDisplayOnly)
                asValue = dInput.ToString(asFormatDigits[2, 1]);
            else
                asValue = dInput.ToString(asFormatDigits[2, 0]);

            return asValue;
        }

        static double SaveAsVolumePRC(UnitSystems Units, double dInput)
        {
            // input of MSF for imperial, MSM for metric
            // returns thousand square meters

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * CUBICMETER_PER_CUBICFEET;
        }

        static double SaveAsAreaLargePRC(UnitSystems Units, double dInput)
        {
            // input of MSF for imperial, MSM for metric
            // returns thousand square meters

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * SQMETER_PER_SQFEET;
        }

        static double SaveAsAreaSmallPRC(UnitSystems Units, double dInput)
        {
            // input of SF for imperial, SM for metric
            // returns MSM

            if (Units == UnitSystems.Metric)
                return dInput / 1000;
            else
                return dInput / 1000 * SQMETER_PER_SQFEET;
        }

        static double SaveAsBasisWeightPRC(UnitSystems Units, double dInput)
        {
            // input of pounds per MSF for imperial, kg per MSM for metric
            // returns kg per thousand square meter

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / SQMETER_PER_SQFEET / LBS_PER_KG;
        }

        static double SaveAsBoardDimensionIntPRC(UnitSystems Units, int iInput, Precision Fraction)
        {
            //mm or 16ths for input
            //return meters
            if (Units == UnitSystems.Metric)
                return iInput / 1000.0;
            else
            {
                double dInches;
                if (Fraction == Precision.AS_16ths)
                    dInches = iInput / 16.0;
                else
                    dInches = 0;  //not supported
                return dInches * METERS_PER_INCH;
            }
        }

        static double SaveAsBoardDimensionPRC(UnitSystems Units, double dInput, Precision Fraction)
        {
            // Input of inches for imperial, mm for metric
            // Fraction determines if imperial input value is
            // as decimal 16ths or decimal 10ths.
            // returns meters

            if (Units == UnitSystems.Metric)
            {
                return dInput / 1000;
            }
            else
            {
                double dInches = 0;
                int iWholeInches = (int)System.Math.Floor(dInput);
                double dFractionInches = dInput - iWholeInches;

                if (Fraction == Precision.AS_10ths)
                {
                    dInches = iWholeInches + Math.DoublePrecision(dFractionInches, 2);
                }
                else if (Fraction == Precision.AS_16ths)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches, 2) * 100 / 16;

                    dInches = iWholeInches + dFraction;
                }
                else
                {
                    dInches = dInput;
                }

                return dInches * METERS_PER_INCH;
            }

        }

        static double SaveAsCaliperPRC(UnitSystems Units, double dInput)
        {
            // input of inches for imperial, millimeters for metric
            // returns meters

            if (Units == UnitSystems.Metric)
                return dInput / 1000;
            else
                return dInput * METERS_PER_INCH;
        }

        static double SaveAsCostPerLinealPRC(UnitSystems Units, double dInput)
        {
            // input of $/F for imperial, $/M for metric
            // returns $/M

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * METERS_PER_INCH * INCHES_PER_FOOT;
        }

        static double SaveAsCostPerAreaLargePRC(UnitSystems Units, double dInput)
        {
            // input of $/MSF for imperial, $/MSM for metric
            // returns $/MSM

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / SQMETER_PER_SQFEET;
        }

        static double SaveAsCostPerAreaRollPRC(UnitSystems Units, double dInput)
        {
            // input of $/SF for imperial, $/SM for metric
            // returns $/SM

            if (Units == UnitSystems.Metric)
                return dInput / 1000;
            else
                return dInput / SQMETER_PER_SQFEET / 1000;
        }

        static double SaveAsCostPerAreaRollPrecisePRC(UnitSystems Units, double dInput)
        {
            // input of $/SF for imperial, $/SM for metric
            // returns $/SM

            if (Units == UnitSystems.Metric)
                return dInput / 1000;
            else
                return dInput / SQMETER_PER_SQFEET / 1000;
        }

        static double SaveAsCostPerAreaSmallPRC(UnitSystems Units, double dInput)
        {
            // input of $/MSF for imperial, $/MSM for metric
            // returns $/SM

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
                return dInput / SQMETER_PER_SQFEET * 1000;
        }

        static double SaveAsCostPerWeightLargePRC(UnitSystems Units, double dInput)
        {
            // input of $/Ton for imperial, $/Ton for metric
            // returns $/Ton

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / IMPTON_PER_TON;
        }

        static double SaveAsLinealPRC(UnitSystems Units, double dInput)
        {
            // input of feet for imperial, meters for metric
            // returns meters

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * METERS_PER_INCH * INCHES_PER_FOOT;
        }

        static double SaveAsLinealLargePRC(UnitSystems Units, double dInput)
        {
            // input of 1000 feet for imperial, 1000 meters for metric
            // returns meters

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
                return dInput * METERS_PER_INCH * INCHES_PER_FOOT * 1000;
        }

        static double SaveAsGlueLineLargePRC(UnitSystems Units, double dInput)
        {
            // input of 1000 inch for imperial, 1000 cm for metric
            // returns meters

            if (Units == UnitSystems.Metric)
                return dInput * 1000.0 / 100.0;
            else
                return dInput * METERS_PER_INCH * 1000;
        }

        static double SaveAsDistancePRC(UnitSystems Units, double dInput)
        {
            // input of mile for imperial, kilometers for metric
            // returns kilometers

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * KM_PER_MILE;
        }

        static double SaveAsMoisturePRC(UnitSystems Units, double dInput)
        {
            // input of percentage for imperial, percentage for metric
            // multiply the number by 100 in both cases...
            // returns percentage

            return dInput * 100;
        }

        static double SaveAsScoreGapPRC(UnitSystems Units, double dInput, Precision Fraction)
        {
            // input of inches for imperial, millimeters for metric
            // returns meters

            if (Units == UnitSystems.Metric)
                return dInput / 1000;
            else
                return dInput * METERS_PER_INCH;
        }

        static double SaveAsScoreOffsetPRC(UnitSystems Units, double dInput, Precision Fraction)
        {
            // Input of inches for imperial, mm for metric
            // returns meters

            if (Units == UnitSystems.Metric)
            {
                return dInput / 1000;
            }
            else
            {
                double dInches = 0;
                int iWholeInches = (int)System.Math.Floor(dInput);
                double dFractionInches = dInput - iWholeInches;

                if (Fraction == Precision.AS_10ths)
                {
                    dInches = iWholeInches + Math.DoublePrecision(dFractionInches, 2);
                }
                else if (Fraction == Precision.AS_16ths)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches, 2) * 100 / 16;

                    dInches = iWholeInches + dFraction;
                }

                return dInches * METERS_PER_INCH;
            }
        }

        static double SaveAsWeightLargePRC(UnitSystems Units, double dInput)
        {
            // input of imperial tons for imperial, metric tons for metric
            // returns kilograms

            if (Units == UnitSystems.Metric)
                return dInput * 1000;
            else
                return dInput * 2000 / LBS_PER_KG;
        }

        static double SaveAsWeightSmallPRC(UnitSystems Units, double dInput)
        {
            // input of pounds for imperial, KG for metric
            // returns kilograms

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / LBS_PER_KG;
        }

        static double SaveAsLinealSpeedPRC(UnitSystems Units, double dInput)
        {
            // input of feet/minute for imperial, meters/minute for metric
            // returns meters/minute

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput * METERS_PER_INCH * INCHES_PER_FOOT;
        }

        static double SaveAsWeightOfRollPRC(UnitSystems Units, double dInput)
        {
            // input of lb for imperial, kg for metric
            // returns meters/minute

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / LBS_PER_KG;
        }

        static double SaveAsWeightPerWidthPRC(UnitSystems Units, double dInput)
        {
            // input of lb/inch for imperial, kg/M for metric
            // returns kg/M

            if (Units == UnitSystems.Metric)
                return dInput;
            else
                return dInput / LBS_PER_KG / METERS_PER_INCH;
        }

        static double SaveAsWidthOfRollPRC(UnitSystems Units, double dInput, Precision Fraction)
        {
            // Input of inches for imperial, mm for metric
            // returns meters

            if (Units == UnitSystems.Metric)
            {
                return dInput / 1000;
            }
            else
            {
                double dInches = 0;
                int iWholeInches = (int)System.Math.Floor(dInput);
                double dFractionInches = dInput - iWholeInches;

                if (Fraction == Precision.AS_ANY)
                {
                    dInches = iWholeInches + dFractionInches;
                }
                else if (Fraction == Precision.AS_10ths)
                {
                    dInches = iWholeInches + Math.DoublePrecision(dFractionInches, 1);
                }
                else if (Fraction == Precision.AS_100ths)
                {
                    dInches = iWholeInches + Math.DoublePrecision(dFractionInches, 2);
                }
                else if (Fraction == Precision.AS_8ths)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches, 1) * 10 / 8;

                    dInches = iWholeInches + dFraction;
                }
                else if (Fraction == Precision.AS_16ths)
                {
                    double dFraction = Math.DoublePrecision(dFractionInches, 2) * 100 / 16;

                    dInches = iWholeInches + dFraction;
                }

                return dInches * METERS_PER_INCH;
            }
        }

        static double SaveAsIntegerPRC(UnitSystems Units, double dInput)
        {
            // returns number

            return Convert.ToInt32(dInput);
        }

        static double SaveAsFloatPRC(UnitSystems Units, double dInput)
        {
            // returns number

            return dInput;
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsAreaLargePRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.AREA_LARGE, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsAreaSmallPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.AREA_SMALL, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsBasisWeightPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.BASIS_WEIGHT, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsBoardDimensionPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.BOARD_DIMENSION, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsCaliperPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.CALIPER, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsCostPerLinealPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.COST_PER_LINEAL, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsCostPerAreaLargePRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.COST_PER_AREA_LARGE, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsCostPerAreaRollPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.COST_PER_AREA_ROLL, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsCostPerAreaRollPrecisePRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.COST_PER_AREA_ROLL_PRECISE, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsCostPerAreaSmallPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.COST_PER_AREA_SMALL, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsCostPerWeightLargePRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.COST_PER_WEIGHT_LARGE, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsLinealPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.LINEAL, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsLinealLargePRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.LINEAL_LARGE, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsMoisturePRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.MOISTURE, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsScoreGapPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.SCORE_GAP, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsScoreOffsetPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.SCORE_OFFSET, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsWeightLargePRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.WEIGHT_LARGE, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsWeightSmallPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.WEIGHT_SMALL, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsLinealSpeedPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.LINEAL_SPEED, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsWeightOfRollPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.WEIGHT_OF_ROLL, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsWeightPerWidthPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.WEIGHT_PER_WIDTH, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsWidthOfRollPRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.WIDTH_OF_ROLL, bLongDescription, Units);
        }

        [Obsolete("Please use UnitNamePRC(...)")]
        static string UnitsAsVolumePRC(UnitSystems Units, bool bLongDescription)
        {
            return UnitNamePRC(UnitDataTypes.VOLUME, bLongDescription, Units);
        }


        static bool ValidateAsAreaLargePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            // input of MSF for imperial, MSM for metric
            // returns square meters

            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsAreaSmallPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            // input of square feet for imperial, Square meters for metric
            // returns square meters

            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsBasisWeightPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            // input of pounds per MSF for imperial, kg per MSM for metric
            // returns kg per square meter

            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsBoardDimensionPRC(UnitSystems Units, string asInput, Precision Fraction, out string ProperFormatMessage, out double validDouble)
        {
            // Input of inches for imperial, mm for metric
            // Fraction determines if imperial input value is
            // as decimal 16ths or decimal 10ths.
            // returns meters
            ProperFormatMessage = "";

            string I = asInput.Trim();

            if (Units == UnitSystems.Metric)
            {
                return Math.GoodDouble(I, out validDouble);
            }
            else if (Units == UnitSystems.Imperial)
            {
                if (!Math.GoodDouble(I, out validDouble))
                    return false;

                if (Fraction == Precision.AS_16ths)
                {
                    var fractional = validDouble - System.Math.Truncate(validDouble);

                    if (fractional < 0 || fractional > 15)
                    {
                        ProperFormatMessage = string.Format("Invalid 16ths \"{0}\" - digits after decimal do not represent 16th", asInput);
                        return false;
                    }

                }

                return true;
            }
            else
            {
                validDouble = 0;
                ProperFormatMessage = "Undefined unit system";
            }

            return false;
        }

        static bool ValidateAsCaliperPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";

            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsCostPerAreaLargePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";

            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsCostPerAreaRollPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";

            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsCostPerAreaRollPrecisePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";

            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsCostPerWeightLargePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";

            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsCostPerAreaSmallPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";

            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsCostPerLinealPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsLinealPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsLinealLargePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsGlueLineLargePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsDistancePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsMoisturePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsScoreGapPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsScoreOffsetPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsWeightLargePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsWeightSmallPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsLinealSpeedPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsWeightOfRollPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsWeightPerWidthPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsWidthOfRollPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsIntegerPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out int validInt)
        {
            ProperFormatMessage = "Error";
            return Math.GoodInteger(asInput, out validInt);
        }

        static bool ValidateAsFloatPRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";
            return Math.GoodDouble(asInput, out validDouble);
        }

        static bool ValidateAsVolumePRC(UnitSystems Units, string asInput, out string ProperFormatMessage, out double validDouble)
        {
            ProperFormatMessage = "Error";

            return Math.GoodDouble(asInput, out validDouble);
        }

        public static double AsAreaLarge(double dInput)
        {
            return AsAreaLargePRC(gblUnitSystem, dInput);
        }

        public static double AsAreaSmall(double dInput)
        {
            return AsAreaSmallPRC(gblUnitSystem, dInput);
        }

        public static double AsBasisWeight(double dInput)
        {
            return AsBasisWeightPRC(gblUnitSystem, dInput);
        }

        public static int AsBoardDimensionInt(double dInput, Precision Fraction)
        {
            return AsBoardDimensionIntPRC(gblUnitSystem, dInput, Fraction);
        }

        public static double AsBoardDimension(double dInput, Precision Fraction)
        {
            return AsBoardDimensionPRC(gblUnitSystem, dInput, Fraction);
        }

        public static double AsBoardDimension(double dInput)
        {
            return AsBoardDimensionPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.BOARD_DIMENSION, gblUnitSystem));
        }

        public static double AsCaliper(double dInput)
        {
            return AsCaliperPRC(gblUnitSystem, dInput);
        }

        public static double AsCostPerAreaLarge(double dInput)
        {
            return AsCostPerAreaLargePRC(gblUnitSystem, dInput);
        }

        public static double AsCostPerAreaRoll(double dInput)
        {
            return AsCostPerAreaRollPRC(gblUnitSystem, dInput);
        }

        public static double AsCostPerAreaRollPrecisePRC(double dInput)
        {
            return AsCostPerAreaRollPrecisePRC(gblUnitSystem, dInput);
        }

        public static double AsCostPerWeightLarge(double dInput)
        {
            return AsCostPerWeightLargePRC(gblUnitSystem, dInput);
        }

        public static double AsCostPerLineal(double dInput)
        {
            return AsCostPerLinealPRC(gblUnitSystem, dInput);
        }

        public static double AsCostPerAreaSmall(double dInput)
        {
            return AsCostPerAreaSmallPRC(gblUnitSystem, dInput);
        }

        public static double AsLineal(double dInput)
        {
            return AsLinealPRC(gblUnitSystem, dInput);
        }

        public static double AsLinealLarge(double dInput)
        {
            return AsLinealLargePRC(gblUnitSystem, dInput);
        }

        public static double AsGlueLineLarge(double dInput)
        {
            return AsGlueLineLargePRC(gblUnitSystem, dInput);
        }

        public static double AsDistance(double dInput)
        {
            return AsDistancePRC(gblUnitSystem, dInput);
        }

        public static double AsMoisture(double dInput)
        {
            return AsMoisturePRC(gblUnitSystem, dInput);
        }

        public static double AsScoreGap(double dInput, Precision Fraction)
        {
            return AsScoreGapPRC(gblUnitSystem, dInput, Fraction);
        }

        public static double AsScoreGap(double dInput)
        {
            return AsScoreGapPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_GAP, gblUnitSystem));
        }

        public static double AsScoreOffset(double dInput, Precision Fraction)
        {
            return AsScoreOffsetPRC(gblUnitSystem, dInput, Fraction);
        }

        public static double AsScoreOffset(double dInput)
        {
            return AsScoreOffsetPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_OFFSET, gblUnitSystem));
        }

        public static double AsWeightLarge(double dInput)
        {
            return AsWeightLargePRC(gblUnitSystem, dInput);
        }

        public static double AsWeightSmall(double dInput)
        {
            return AsWeightSmallPRC(gblUnitSystem, dInput);
        }

        public static double AsLinealSpeed(double dInput)
        {
            return AsLinealSpeedPRC(gblUnitSystem, dInput);
        }

        public static double AsWeightOfRoll(double dInput)
        {
            return AsWeightOfRollPRC(gblUnitSystem, dInput);
        }

        public static double AsWeightPerWidth(double dInput)
        {
            return AsWeightPerWidthPRC(gblUnitSystem, dInput);
        }

        public static double AsWidthOfRoll(double dInput)
        {
            return AsWidthOfRollPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.WIDTH_OF_ROLL, gblUnitSystem));
        }

        public static double AsVolume(double dInput)
        {
            return AsVolumePRC(gblUnitSystem, dInput);
        }

        public static string DisplayAsAreaLarge(double dInput, bool bDisplayOnly)
        {
            return DisplayAsAreaLargePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsAreaSmall(double dInput, bool bDisplayOnly)
        {
            return DisplayAsAreaSmallPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsBasisWeight(double dInput, bool bDisplayOnly)
        {
            return DisplayAsBasisWeightPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsBoardDimension(double dInput, Precision Fraction, bool bDisplayOnly)
        {
            return DisplayAsBoardDimensionPRC(gblUnitSystem, dInput, Fraction, bDisplayOnly);
        }

        public static string DisplayAsBoardDimension(double dInput, bool bDisplayOnly)
        {
            return DisplayAsBoardDimensionPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.BOARD_DIMENSION, gblUnitSystem), bDisplayOnly);
        }

        public static string DisplayAsCaliper(double dInput, bool bDisplayOnly)
        {
            return DisplayAsCaliperPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerLineal(double dInput, bool bDisplayOnly)
        {
            return DisplayAsCostPerLinealPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerAreaLarge(double dInput, bool bDisplayOnly)
        {
            return DisplayAsCostPerAreaLargePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerAreaRoll(double dInput, bool bDisplayOnly)
        {
            return DisplayAsCostPerAreaRollPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerAreaRollPrecise(double dInput, bool bDisplayOnly)
        {
            return DisplayAsCostPerAreaRollPrecisePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerWeightLarge(double dInput, bool bDisplayOnly)
        {
            return DisplayAsCostPerWeightLargePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerAreaSmall(double dInput, bool bDisplayOnly)
        {
            return DisplayAsCostPerAreaSmallPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsLineal(double dInput, bool bDisplayOnly)
        {
            return DisplayAsLinealPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsLinealLarge(double dInput, bool bDisplayOnly)
        {
            return DisplayAsLinealLargePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsGlueLineLarge(double dInput, bool bDisplayOnly)
        {
            return DisplayAsGlueLineLargePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsDistance(double dInput, bool bDisplayOnly)
        {
            return DisplayAsDistancePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsMoisture(double dInput, bool bDisplayOnly)
        {
            return DisplayAsMoisturePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsScoreGap(double dInput, Precision Fraction, bool bDisplayOnly)
        {
            return DisplayAsScoreGapPRC(gblUnitSystem, dInput, Fraction, bDisplayOnly);
        }

        public static string DisplayAsScoreGap(double dInput, bool bDisplayOnly)
        {
            return DisplayAsScoreGapPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_GAP, gblUnitSystem), bDisplayOnly);
        }

        public static string DisplayAsScoreOffset(double dInput, Precision Fraction, bool bDisplayOnly)
        {
            return DisplayAsScoreOffsetPRC(gblUnitSystem, dInput, Fraction, bDisplayOnly);
        }

        public static string DisplayAsScoreOffset(double dInput, bool bDisplayOnly)
        {
            return DisplayAsScoreOffsetPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_OFFSET, gblUnitSystem), bDisplayOnly);
        }

        public static string DisplayAsWeightLarge(double dInput, bool bDisplayOnly)
        {
            return DisplayAsWeightLargePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsWeightSmall(double dInput, bool bDisplayOnly)
        {
            return DisplayAsWeightSmallPRC(gblUnitSystem, dInput, bDisplayOnly);
        }


        public static string DisplayAsLinealSpeed(double dInput, bool bDisplayOnly)
        {
            return DisplayAsLinealSpeedPRC(gblUnitSystem, dInput, bDisplayOnly);

        }

        public static string DisplayAsWeightOfRoll(double dInput, bool bDisplayOnly)
        {
            return DisplayAsWeightOfRollPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsWeightPerWidth(double dInput, bool bDisplayOnly)
        {
            return DisplayAsWeightPerWidthPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.WEIGHT_PER_WIDTH, gblUnitSystem), bDisplayOnly);
        }

        public static string DisplayAsWidthOfRoll(double dInput, bool bDisplayOnly)
        {
            return DisplayAsWidthOfRollPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.WIDTH_OF_ROLL, gblUnitSystem), bDisplayOnly);
        }

        public static string DisplayAsVolume(double dInput, bool bDisplayOnly)
        {
            return DisplayAsVolumePRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsInteger(double dInput, bool bDisplayOnly)
        {
            return DisplayAsIntegerPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static string DisplayAsFloat(double dInput, bool bDisplayOnly)
        {
            return DisplayAsFloatPRC(gblUnitSystem, dInput, bDisplayOnly);
        }

        public static double SaveAsAreaLarge(double dInput)
        {
            return SaveAsAreaLargePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsAreaSmall(double dInput)
        {
            return SaveAsAreaSmallPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsBasisWeight(double dInput)
        {
            return SaveAsBasisWeightPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsBoardDimension(double dInput, Precision Fraction)
        {
            return SaveAsBoardDimensionPRC(gblUnitSystem, dInput, Fraction);
        }

        public static double SaveAsBoardDimensionInt(int iInput, Precision Fraction)
        {
            return SaveAsBoardDimensionIntPRC(gblUnitSystem, iInput, Fraction);
        }

        public static double SaveAsBoardDimension(double dInput)
        {
            return SaveAsBoardDimensionPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.BOARD_DIMENSION, gblUnitSystem));
        }

        public static double SaveAsCaliper(double dInput)
        {
            return SaveAsCaliperPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsCostPerLineal(double dInput)
        {
            return SaveAsCostPerLinealPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsCostPerAreaLarge(double dInput)
        {
            return SaveAsCostPerAreaLargePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsCostPerAreaRoll(double dInput)
        {
            return SaveAsCostPerAreaRollPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsCostPerAreaRollPrecise(double dInput)
        {
            return SaveAsCostPerAreaRollPrecisePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsCostPerWeightLarge(double dInput)
        {
            return SaveAsCostPerWeightLargePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsCostPerAreaSmall(double dInput)
        {
            return SaveAsCostPerAreaSmallPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsLineal(double dInput)
        {
            return SaveAsLinealPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsLinealLarge(double dInput)
        {
            return SaveAsLinealLargePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsGlueLineLarge(double dInput)
        {
            return SaveAsGlueLineLargePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsDistance(double dInput)
        {
            return SaveAsDistancePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsMoisture(double dInput)
        {
            return SaveAsMoisturePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsScoreGap(double dInput, Precision Fraction)
        {
            return SaveAsScoreGapPRC(gblUnitSystem, dInput, Fraction);
        }

        public static double SaveAsScoreGap(double dInput)
        {
            return SaveAsScoreGapPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_GAP, gblUnitSystem));
        }

        public static double SaveAsScoreOffset(double dInput, Precision Fraction)
        {
            return SaveAsScoreOffsetPRC(gblUnitSystem, dInput, Fraction);
        }

        public static double SaveAsScoreOffset(double dInput)
        {
            return SaveAsScoreOffsetPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_OFFSET, gblUnitSystem));
        }

        public static double SaveAsWeightLarge(double dInput)
        {
            return SaveAsWeightLargePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsWeightSmall(double dInput)
        {
            return SaveAsWeightSmallPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsLinealSpeed(double dInput)
        {
            return SaveAsLinealSpeedPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsWeightOfRoll(double dInput)
        {
            return SaveAsWeightOfRollPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsWeightPerWidth(double dInput)
        {
            return SaveAsWeightPerWidthPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsWidthOfRoll(double dInput)
        {
            return SaveAsWidthOfRollPRC(gblUnitSystem, dInput, UnitPrecisionPRC(UnitDataTypes.WIDTH_OF_ROLL, gblUnitSystem));
        }

        public static double SaveAsVolume(double dInput)
        {
            return SaveAsVolumePRC(gblUnitSystem, dInput);
        }

        public static double SaveAsInteger(double dInput)
        {
            return SaveAsIntegerPRC(gblUnitSystem, dInput);
        }

        public static double SaveAsFloat(double dInput)
        {
            return SaveAsFloatPRC(gblUnitSystem, dInput);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsAreaLarge(bool bLongDescription)
        {
            return UnitsAsAreaLargePRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsAreaSmall(bool bLongDescription)
        {
            return UnitsAsAreaSmallPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsBasisWeight(bool bLongDescription)
        {
            return UnitsAsBasisWeightPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsBoardDimension(bool bLongDescription)
        {
            return UnitsAsBoardDimensionPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsCaliper(bool bLongDescription)
        {
            return UnitsAsCaliperPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsCostPerLineal(bool bLongDescription)
        {
            return UnitsAsCostPerLinealPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsCostPerAreaLarge(bool bLongDescription)
        {
            return UnitsAsCostPerAreaLargePRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsCostPerAreaRoll(bool bLongDescription)
        {
            return UnitsAsCostPerAreaRollPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsCostPerWeightLarge(bool bLongDescription)
        {
            return UnitsAsCostPerWeightLargePRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsCostPerAreaSmall(bool bLongDescription)
        {
            return UnitsAsCostPerAreaSmallPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsLineal(bool bLongDescription)
        {
            return UnitsAsLinealPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsLinealLarge(bool bLongDescription)
        {
            return UnitsAsLinealLargePRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsMoisture(bool bLongDescription)
        {
            return UnitsAsMoisturePRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsScoreGap(bool bLongDescription)
        {
            return UnitsAsScoreGapPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsScoreOffset(bool bLongDescription)
        {
            return UnitsAsScoreOffsetPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsWeightLarge(bool bLongDescription)
        {
            return UnitsAsWeightLargePRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsWeightSmall(bool bLongDescription)
        {
            return UnitsAsWeightSmallPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsLinealSpeed(bool bLongDescription)
        {
            return UnitsAsLinealSpeedPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsWeightOfRoll(bool bLongDescription)
        {
            return UnitsAsWeightOfRollPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsWeightPerWidth(bool bLongDescription)
        {
            return UnitsAsWeightPerWidthPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsWidthOfRoll(bool bLongDescription)
        {
            return UnitsAsWidthOfRollPRC(gblUnitSystem, bLongDescription);
        }

        [Obsolete("Please use UnitName(...)")]
        public static string UnitsAsVolumne(bool bLongDescription)
        {
            return UnitsAsVolumePRC(gblUnitSystem, bLongDescription);
        }

        /*--------------------------------------------------------------
							Validation Functions
		--------------------------------------------------------------*/

        public static bool ValidateAsAreaLarge(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsAreaLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsAreaLarge(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsAreaLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsAreaSmall(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsAreaSmallPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsAreaSmall(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsAreaSmallPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsBasisWeight(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsBasisWeightPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsBasisWeight(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsBasisWeightPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsBoardDimension(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsBoardDimensionPRC(gblUnitSystem, asInput, UnitPrecisionPRC(UnitDataTypes.BOARD_DIMENSION, gblUnitSystem), out ProperFormatMessage, out d);
        }

        public static bool ValidateAsBoardDimension(string asInput, Precision Fraction, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsBoardDimensionPRC(gblUnitSystem, asInput, Fraction, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsBoardDimension(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsBoardDimensionPRC(gblUnitSystem, asInput, UnitPrecisionPRC(UnitDataTypes.BOARD_DIMENSION, gblUnitSystem), out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsBoardDimension(string asInput, Precision Fraction, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsBoardDimensionPRC(gblUnitSystem, asInput, Fraction, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsCaliper(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsCaliperPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsCaliper(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsCaliperPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsCostPerAreaLarge(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsCostPerAreaLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsCostPerAreaRoll(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsCostPerAreaRollPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsCostPerAreaRollPrecise(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsCostPerAreaRollPrecisePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsCostPerAreaLarge(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsCostPerAreaLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsCostPerAreaRoll(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsCostPerAreaRollPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsCostPerAreaSmall(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsCostPerAreaSmallPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsCostPerAreaSmall(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsCostPerAreaSmallPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsCostPerWeightLarge(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsCostPerWeightLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsCostPerWeightLarge(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsCostPerWeightLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsCostPerLineal(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsCostPerLinealPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsCostPerLineal(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsCostPerLinealPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsLineal(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsLinealPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsLineal(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsLinealPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsLinealLarge(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsLinealLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsLinealLarge(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsLinealLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsGlueLineLarge(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsGlueLineLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsGlueLineLarge(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsGlueLineLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsDistance(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsDistancePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsDistance(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsDistancePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsMoisture(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsMoisturePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsMoisture(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsMoisturePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsScoreGap(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsScoreGapPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsScoreGap(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsScoreGapPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsScoreOffset(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsScoreOffsetPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsScoreOffset(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsScoreOffsetPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsWeightLarge(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsWeightLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsWeightLarge(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsWeightLargePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsWeightSmall(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsWeightSmallPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsWeightSmall(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsWeightSmallPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsLinealSpeed(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsLinealSpeedPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsLinealSpeed(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsLinealSpeedPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsWeightOfRoll(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsWeightOfRollPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsWeightPerWidth(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsWeightPerWidthPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsWeightOfRoll(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsWeightOfRollPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsWeightPerWidth(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsWeightPerWidthPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsWidthOfRoll(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsWidthOfRollPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsWidthOfRoll(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsWidthOfRollPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }


        public static bool ValidateAsVolume(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsVolumePRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsVolume(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsVolumePRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static bool ValidateAsInteger(string asInput, out string ProperFormatMessage)
        {
            int validInt;
            return ValidateAsIntegerPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validInt);
        }

        public static bool ValidateAsInteger(string asInput, out string ProperFormatMessage, out int validInt)
        {
            return ValidateAsIntegerPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validInt);
        }

        public static bool ValidateAsFloat(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsFloatPRC(gblUnitSystem, asInput, out ProperFormatMessage, out d);
        }

        public static bool ValidateAsFloat(string asInput, out string ProperFormatMessage, out double validDouble)
        {
            return ValidateAsFloatPRC(gblUnitSystem, asInput, out ProperFormatMessage, out validDouble);
        }

        public static string DisplayAsAreaLarge(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsAreaLargePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsAreaSmall(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsAreaSmallPRC(Units, dInput, bDisplayOnly);

        }

        public static string DisplayAsBasisWeight(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsBasisWeightPRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsBoardDimension(double dInput, UnitSystems Units, Precision Fraction, bool bDisplayOnly)
        {
            return DisplayAsBoardDimensionPRC(Units, dInput, Fraction, bDisplayOnly);
        }

        public static string DisplayAsBoardDimension(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsBoardDimensionPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.BOARD_DIMENSION, Units), bDisplayOnly);
        }

        public static string DisplayAsCaliper(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsCaliperPRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerLineal(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsCostPerLinealPRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerAreaLarge(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsCostPerAreaLargePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerAreaRoll(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsCostPerAreaRollPRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerAreaSmall(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsCostPerAreaSmallPRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsCostPerWeightLarge(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsCostPerWeightLargePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsLineal(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsLinealPRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsLinealLarge(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsLinealLargePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsGlueLineLarge(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsGlueLineLargePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsDistance(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsDistancePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsMoisture(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsMoisturePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsScoreGap(double dInput, UnitSystems Units, Precision Fraction, bool bDisplayOnly)
        {
            return DisplayAsScoreGapPRC(Units, dInput, Fraction, bDisplayOnly);
        }

        public static string DisplayAsScoreGap(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsScoreGapPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_GAP, Units), bDisplayOnly);
        }

        public static string DisplayAsScoreOffset(double dInput, UnitSystems Units, Precision Fraction, bool bDisplayOnly)
        {
            return DisplayAsScoreOffsetPRC(Units, dInput, Fraction, bDisplayOnly);
        }

        public static string DisplayAsScoreOffset(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsScoreOffsetPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_OFFSET, Units), bDisplayOnly);
        }

        public static string DisplayAsWeightLarge(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsWeightLargePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsWeightSmall(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsWeightSmallPRC(Units, dInput, bDisplayOnly);
        }


        public static string DisplayAsLinealSpeed(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsLinealSpeedPRC(Units, dInput, bDisplayOnly);

        }

        public static string DisplayAsWeightOfRoll(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsWeightOfRollPRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsWeightPerWidth(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsWeightPerWidthPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.WEIGHT_PER_WIDTH, Units), bDisplayOnly);
        }

        public static string DisplayAsWeightPerWidth(double dInput, UnitSystems Units, Precision fraction, bool bDisplayOnly)
        {
            return DisplayAsWeightPerWidthPRC(Units, dInput, fraction, bDisplayOnly);
        }


        public static string DisplayAsWidthOfRoll(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsWidthOfRollPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.WIDTH_OF_ROLL, Units), bDisplayOnly);
        }

        public static string DisplayAsWidthOfRoll(double dInput, UnitSystems Units, Precision fraction, bool bDisplayOnly)
        {
            return DisplayAsWidthOfRollPRC(Units, dInput, fraction, bDisplayOnly);
        }


        public static string DisplayAsVolume(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsVolumePRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsInteger(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsIntegerPRC(Units, dInput, bDisplayOnly);
        }

        public static string DisplayAsFloat(double dInput, UnitSystems Units, bool bDisplayOnly)
        {
            return DisplayAsFloatPRC(Units, dInput, bDisplayOnly);
        }

        public static double SaveAsAreaLarge(double dInput, UnitSystems Units)
        {
            return SaveAsAreaLargePRC(Units, dInput);
        }

        public static double SaveAsAreaSmall(double dInput, UnitSystems Units)
        {
            return SaveAsAreaSmallPRC(Units, dInput);
        }

        public static double SaveAsBasisWeight(double dInput, UnitSystems Units)
        {
            return SaveAsBasisWeightPRC(Units, dInput);
        }

        public static double SaveAsBoardDimension(double dInput, UnitSystems Units, Precision Fraction)
        {
            return SaveAsBoardDimensionPRC(Units, dInput, Fraction);
        }

        public static double SaveAsBoardDimension(double dInput, UnitSystems Units)
        {
            return SaveAsBoardDimensionPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.BOARD_DIMENSION, Units));
        }

        public static double SaveAsCaliper(double dInput, UnitSystems Units)
        {
            return SaveAsCaliperPRC(Units, dInput);
        }

        public static double SaveAsCostPerLineal(double dInput, UnitSystems Units)
        {
            return SaveAsCostPerLinealPRC(Units, dInput);
        }

        public static double SaveAsCostPerAreaLarge(double dInput, UnitSystems Units)
        {
            return SaveAsCostPerAreaLargePRC(Units, dInput);
        }

        public static double SaveAsCostPerAreaRoll(double dInput, UnitSystems Units)
        {
            return SaveAsCostPerAreaRollPRC(Units, dInput);
        }

        public static double SaveAsCostPerAreaSmall(double dInput, UnitSystems Units)
        {
            return SaveAsCostPerAreaSmallPRC(Units, dInput);
        }

        public static double SaveAsCostPerWeightLarge(double dInput, UnitSystems Units)
        {
            return SaveAsCostPerWeightLargePRC(Units, dInput);
        }

        public static double SaveAsLineal(double dInput, UnitSystems Units)
        {
            return SaveAsLinealPRC(Units, dInput);
        }

        public static double SaveAsLinealLarge(double dInput, UnitSystems Units)
        {
            return SaveAsLinealLargePRC(Units, dInput);
        }

        public static double SaveAsGlueLineLarge(double dInput, UnitSystems Units)
        {
            return SaveAsGlueLineLargePRC(Units, dInput);
        }

        public static double SaveAsDistance(double dInput, UnitSystems Units)
        {
            return SaveAsDistancePRC(Units, dInput);
        }

        public static double SaveAsMoisture(double dInput, UnitSystems Units)
        {
            return SaveAsMoisturePRC(Units, dInput);
        }

        public static double SaveAsScoreGap(double dInput, UnitSystems Units, Precision Fraction)
        {
            return SaveAsScoreGapPRC(Units, dInput, Fraction);
        }

        public static double SaveAsScoreGap(double dInput, UnitSystems Units)
        {
            return SaveAsScoreGapPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_GAP, Units));
        }

        public static double SaveAsScoreOffset(double dInput, UnitSystems Units, Precision Fraction)
        {
            return SaveAsScoreOffsetPRC(Units, dInput, Fraction);
        }

        public static double SaveAsScoreOffset(double dInput, UnitSystems Units)
        {
            return SaveAsScoreOffsetPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.SCORE_OFFSET, Units));
        }

        public static double SaveAsWeightLarge(double dInput, UnitSystems Units)
        {
            return SaveAsWeightLargePRC(Units, dInput);
        }

        public static double SaveAsVolume(double dInput, UnitSystems Units)
        {
            return SaveAsVolumePRC(Units, dInput);
        }

        public static double SaveAsWeightSmall(double dInput, UnitSystems Units)
        {
            return SaveAsWeightSmallPRC(Units, dInput);
        }

        public static double SaveAsLinealSpeed(double dInput, UnitSystems Units)
        {
            return SaveAsLinealSpeedPRC(Units, dInput);
        }

        public static double SaveAsWeightOfRoll(double dInput, UnitSystems Units)
        {
            return SaveAsWeightOfRollPRC(Units, dInput);
        }

        public static double SaveAsWeightPerWidth(double dInput, UnitSystems Units)
        {
            return SaveAsWeightPerWidthPRC(Units, dInput);
        }

        public static double SaveAsWidthOfRoll(double dInput, UnitSystems Units)
        {
            return SaveAsWidthOfRollPRC(Units, dInput, UnitPrecisionPRC(UnitDataTypes.WIDTH_OF_ROLL, Units));
        }

        public static double SaveAsWidthOfRoll(double dInput, UnitSystems Units, Precision Fraction)
        {
            return SaveAsWidthOfRollPRC(Units, dInput, Fraction);
        }

        public static double SaveAsInteger(double dInput, UnitSystems Units)
        {
            return SaveAsIntegerPRC(Units, dInput);
        }

        public static double SaveAsFloat(double dInput, UnitSystems Units)
        {
            return SaveAsFloatPRC(Units, dInput);
        }

        // Special set of functions for board dimensions with extra precisions
        public static string DisplayAsPreciseBoardDimension(double dInput, bool bDisplayOnly)
        {
            return DisplayAsBoardDimension(dInput, UnitPrecisionPRC(UnitDataTypes.PRECISE_BOARD_DIMENSION, gblUnitSystem), bDisplayOnly);
        }

        public static double SaveAsPreciseBoardDimension(double dInput)
        {
            return SaveAsBoardDimension(dInput, UnitPrecisionPRC(UnitDataTypes.PRECISE_BOARD_DIMENSION, gblUnitSystem));
        }

        public static bool ValidateAsPreciseBoardDimension(string asInput, out string ProperFormatMessage)
        {
            double d;
            return ValidateAsBoardDimension(asInput, Units.Precision.AS_10ths, out ProperFormatMessage, out d);
        }

        public delegate string DisplayFunction(double dValue, bool bLong);
        public delegate double SaveAsFunction(double dValue);
        public delegate bool ValidateFunction(string sValue, out string ErrorMessage);

        static public void SetFunctions(Units.UnitDataTypes dataType,
            out DisplayFunction displayFunction,
            out SaveAsFunction saveAsFunction,
            out ValidateFunction validateFunction)
        {
            displayFunction = null;
            saveAsFunction = null;
            validateFunction = null;
            switch (dataType)
            {
                case Units.UnitDataTypes.AREA_LARGE:
                    displayFunction = new DisplayFunction(DisplayAsAreaLarge);
                    saveAsFunction = new SaveAsFunction(SaveAsAreaLarge);
                    validateFunction = new ValidateFunction(ValidateAsAreaLarge);
                    break;
                case Units.UnitDataTypes.AREA_SMALL:
                    displayFunction = new DisplayFunction(DisplayAsAreaSmall);
                    saveAsFunction = new SaveAsFunction(SaveAsAreaSmall);
                    validateFunction = new ValidateFunction(ValidateAsAreaSmall);
                    break;
                case Units.UnitDataTypes.BASIS_WEIGHT:
                    displayFunction = new DisplayFunction(DisplayAsBasisWeight);
                    saveAsFunction = new SaveAsFunction(SaveAsBasisWeight);
                    validateFunction = new ValidateFunction(ValidateAsBasisWeight);
                    break;
                case Units.UnitDataTypes.BOARD_DIMENSION:
                    displayFunction = new DisplayFunction(DisplayAsBoardDimension);
                    saveAsFunction = new SaveAsFunction(SaveAsBoardDimension);
                    validateFunction = new ValidateFunction(ValidateAsBoardDimension);
                    break;
                case Units.UnitDataTypes.PRECISE_BOARD_DIMENSION:
                    displayFunction = new DisplayFunction(DisplayAsPreciseBoardDimension);
                    saveAsFunction = new SaveAsFunction(SaveAsPreciseBoardDimension);
                    validateFunction = new ValidateFunction(ValidateAsPreciseBoardDimension);
                    break;
                case Units.UnitDataTypes.CALIPER:
                    displayFunction = new DisplayFunction(DisplayAsCaliper);
                    saveAsFunction = new SaveAsFunction(SaveAsCaliper);
                    validateFunction = new ValidateFunction(ValidateAsCaliper);
                    break;
                case Units.UnitDataTypes.COST_PER_LINEAL:
                    displayFunction = new DisplayFunction(DisplayAsCostPerLineal);
                    saveAsFunction = new SaveAsFunction(SaveAsCostPerLineal);
                    validateFunction = new ValidateFunction(ValidateAsCostPerLineal);
                    break;
                case Units.UnitDataTypes.COST_PER_AREA_LARGE:
                    displayFunction = new DisplayFunction(DisplayAsCostPerAreaLarge);
                    saveAsFunction = new SaveAsFunction(SaveAsCostPerAreaLarge);
                    validateFunction = new ValidateFunction(ValidateAsCostPerAreaLarge);
                    break;
                case Units.UnitDataTypes.COST_PER_AREA_SMALL:
                    displayFunction = new DisplayFunction(DisplayAsCostPerAreaSmall);
                    saveAsFunction = new SaveAsFunction(SaveAsCostPerAreaSmall);
                    validateFunction = new ValidateFunction(ValidateAsCostPerAreaSmall);
                    break;
                case Units.UnitDataTypes.COST_PER_AREA_ROLL:
                    displayFunction = new DisplayFunction(DisplayAsCostPerAreaRoll);
                    saveAsFunction = new SaveAsFunction(SaveAsCostPerAreaRoll);
                    validateFunction = new ValidateFunction(ValidateAsCostPerAreaRoll);
                    break;
                case Units.UnitDataTypes.COST_PER_AREA_ROLL_PRECISE:
                    displayFunction = new DisplayFunction(DisplayAsCostPerAreaRollPrecise);
                    saveAsFunction = new SaveAsFunction(SaveAsCostPerAreaRollPrecise);
                    validateFunction = new ValidateFunction(ValidateAsCostPerAreaRollPrecise);
                    break;
                case Units.UnitDataTypes.COST_PER_WEIGHT_LARGE:
                    displayFunction = new DisplayFunction(DisplayAsCostPerWeightLarge);
                    saveAsFunction = new SaveAsFunction(SaveAsCostPerWeightLarge);
                    validateFunction = new ValidateFunction(ValidateAsCostPerWeightLarge);
                    break;
                case Units.UnitDataTypes.LINEAL:
                    displayFunction = new DisplayFunction(DisplayAsLineal);
                    saveAsFunction = new SaveAsFunction(SaveAsLineal);
                    validateFunction = new ValidateFunction(ValidateAsLineal);
                    break;
                case Units.UnitDataTypes.LINEAL_LARGE:
                    displayFunction = new DisplayFunction(DisplayAsLinealLarge);
                    saveAsFunction = new SaveAsFunction(SaveAsLinealLarge);
                    validateFunction = new ValidateFunction(ValidateAsLinealLarge);
                    break;
                case Units.UnitDataTypes.MOISTURE:
                    displayFunction = new DisplayFunction(DisplayAsMoisture);
                    saveAsFunction = new SaveAsFunction(SaveAsMoisture);
                    validateFunction = new ValidateFunction(ValidateAsMoisture);
                    break;
                case Units.UnitDataTypes.SCORE_GAP:
                    displayFunction = new DisplayFunction(DisplayAsScoreGap);
                    saveAsFunction = new SaveAsFunction(SaveAsScoreGap);
                    validateFunction = new ValidateFunction(ValidateAsScoreGap);
                    break;
                case Units.UnitDataTypes.SCORE_OFFSET:
                    displayFunction = new DisplayFunction(DisplayAsScoreOffset);
                    saveAsFunction = new SaveAsFunction(SaveAsScoreOffset);
                    validateFunction = new ValidateFunction(ValidateAsScoreOffset);
                    break;
                case Units.UnitDataTypes.WEIGHT_LARGE:
                    displayFunction = new DisplayFunction(DisplayAsWeightLarge);
                    saveAsFunction = new SaveAsFunction(SaveAsWeightLarge);
                    validateFunction = new ValidateFunction(ValidateAsWeightLarge);
                    break;
                case Units.UnitDataTypes.WEIGHT_SMALL:
                    displayFunction = new DisplayFunction(DisplayAsWeightSmall);
                    saveAsFunction = new SaveAsFunction(SaveAsWeightSmall);
                    validateFunction = new ValidateFunction(ValidateAsWeightSmall);
                    break;
                case Units.UnitDataTypes.LINEAL_SPEED:
                    displayFunction = new DisplayFunction(DisplayAsLinealSpeed);
                    saveAsFunction = new SaveAsFunction(SaveAsLinealSpeed);
                    validateFunction = new ValidateFunction(ValidateAsLinealSpeed);
                    break;
                case Units.UnitDataTypes.WEIGHT_OF_ROLL:
                    displayFunction = new DisplayFunction(DisplayAsWeightOfRoll);
                    saveAsFunction = new SaveAsFunction(SaveAsWeightOfRoll);
                    validateFunction = new ValidateFunction(ValidateAsWeightOfRoll);
                    break;
                case Units.UnitDataTypes.WEIGHT_PER_WIDTH:
                    displayFunction = new DisplayFunction(DisplayAsWeightPerWidth);
                    saveAsFunction = new SaveAsFunction(SaveAsWeightPerWidth);
                    validateFunction = new ValidateFunction(ValidateAsWeightPerWidth);
                    break;
                case Units.UnitDataTypes.WIDTH_OF_ROLL:
                    displayFunction = new DisplayFunction(DisplayAsWidthOfRoll);
                    saveAsFunction = new SaveAsFunction(SaveAsWidthOfRoll);
                    validateFunction = new ValidateFunction(ValidateAsWidthOfRoll);
                    break;
                case Units.UnitDataTypes.INTEGER:
                case Units.UnitDataTypes.PER_UNIT:
                    displayFunction = new DisplayFunction(DisplayAsInteger);
                    saveAsFunction = new SaveAsFunction(SaveAsInteger);
                    validateFunction = new ValidateFunction(ValidateAsInteger);
                    break;
                case Units.UnitDataTypes.FLOAT:
                    displayFunction = new DisplayFunction(DisplayAsFloat);
                    saveAsFunction = new SaveAsFunction(SaveAsFloat);
                    validateFunction = new ValidateFunction(ValidateAsFloat);
                    break;
                case Units.UnitDataTypes.FIXED_COST:
                    displayFunction = new DisplayFunction(DisplayAsFloat);
                    saveAsFunction = new SaveAsFunction(SaveAsFloat);
                    validateFunction = new ValidateFunction(ValidateAsFloat);
                    break;
                case Units.UnitDataTypes.VOLUME:
                    displayFunction = new DisplayFunction(DisplayAsVolume);
                    saveAsFunction = new SaveAsFunction(SaveAsVolume);
                    validateFunction = new ValidateFunction(ValidateAsVolume);
                    break;
                case Units.UnitDataTypes.GLUE_LINE_LARGE:
                    displayFunction = new DisplayFunction(DisplayAsGlueLineLarge);
                    saveAsFunction = new SaveAsFunction(SaveAsGlueLineLarge);
                    validateFunction = new ValidateFunction(ValidateAsGlueLineLarge);
                    break;
                case Units.UnitDataTypes.DISTANCE:
                    displayFunction = new DisplayFunction(DisplayAsDistance);
                    saveAsFunction = new SaveAsFunction(SaveAsDistance);
                    validateFunction = new ValidateFunction(ValidateAsDistance);
                    break;
            }
        }

        public static string DisplayAsUnit(Units.UnitDataTypes dataType, object val, bool bDisplayOnly = false)
        {
            DisplayFunction displayFunction;
            SaveAsFunction saveAsFunction;
            ValidateFunction validateFunction;
            SetFunctions(dataType, out displayFunction, out saveAsFunction, out validateFunction);

            string result = null;

            if (displayFunction != null)
            {
                result = displayFunction(Convert.ToDouble(val), bDisplayOnly);
            }
            return result;
        }

        public static object SaveAsUnit(Units.UnitDataTypes dataType, string val)
        {
            DisplayFunction displayFunction;
            SaveAsFunction saveAsFunction;
            ValidateFunction validateFunction;
            SetFunctions(dataType, out displayFunction, out saveAsFunction, out validateFunction);

            if (saveAsFunction != null)
            {
                return saveAsFunction(Math.ConvertToDouble(val));
            }

            return null;
        }

    }

    public static class ExtensionsUnitParsing
    {
        public static double UnitParse(this string x, Units.UnitDataTypes unitDataType)
        {
            return UnitParse(x, unitDataType, 0.0);
        }
        public static double UnitParse(this string x, Units.UnitDataTypes unitDataType, double defaultValue)
        {
            Units.DisplayFunction displayFunction;
            Units.SaveAsFunction saveAsFunction;
            Units.ValidateFunction validateFunction;
            Units.SetFunctions(unitDataType, out displayFunction, out saveAsFunction, out validateFunction);

            var returnValue = defaultValue;
            
            try
            {
                double xDouble;
                if (Math.GoodDouble(x, out xDouble))
                    returnValue = saveAsFunction(xDouble);
            }
            catch (Exception /*exception*/)
            {
            }

            return returnValue;
        }
    }

    public static class ExtensionsUnitFormatting
    {
        public static string UnitFormat(this double x, Units.UnitDataTypes unitDataType)
        {
            Units.DisplayFunction displayFunction;
            Units.SaveAsFunction saveAsFunction;
            Units.ValidateFunction validateFunction;
            Units.SetFunctions(unitDataType, out displayFunction, out saveAsFunction, out validateFunction);

            return displayFunction(x, false);
        }
        public static string UnitFormatReadOnly(this double x, Units.UnitDataTypes unitDataType)
        {
            Units.DisplayFunction displayFunction;
            Units.SaveAsFunction saveAsFunction;
            Units.ValidateFunction validateFunction;
            Units.SetFunctions(unitDataType, out displayFunction, out saveAsFunction, out validateFunction);

            return displayFunction(x, true);
        }

    }
    
    /// <summary>
	/// This class converts values to defaults if they are NULLs
	/// </summary>
	public class DatabaseNullValueHandling
	{
        static public int? ToInt(object val)
        {
            if (val == DBNull.Value || val == null)
                return null;
            return Convert.ToInt32(val);
        }
        static public double? ToDouble(object val)
        {
            if (val == DBNull.Value || val == null)
                return null;
            return Convert.ToDouble(val);
        }

		static public int GetValueWithDefault(object val, int def)
		{
            if (val == DBNull.Value || val == null)
				return def;
			return Convert.ToInt32(val);
		}
		static public double GetValueWithDefault(object val, double def)
		{
			if (val == DBNull.Value || val == null)
				return def;
			return Convert.ToDouble(val);
		}
		static public string GetValueWithDefault(object val, string def)
		{
            if (val == DBNull.Value || val == null)
				return def;
			return Convert.ToString(val);
		}
		static public bool GetValueWithDefault(object val, bool def)
		{
            if (val == DBNull.Value || val == null)
				return def;
			return Convert.ToBoolean(val);
		}
		static public DateTime GetValueWithDefault(object val, DateTime def)
		{
            if (val == DBNull.Value || val == null)
				return def;
			return Convert.ToDateTime(val);
		}

		static public object GetColumnValueWithDefault(DataColumn col, DataRow row, object def)
		{
			object val = row[col];
			if (val == DBNull.Value)
				return def;
			return val;
		}
		static public int GetColumnValueWithDefault(DataColumn col, DataRow row, int def)
		{
			int val = GetValueWithDefault(row[col], def);
			return val;
		}
		static public double GetColumnValueWithDefault(DataColumn col, DataRow row, double def)
		{
			double val = GetValueWithDefault(row[col], def);
			return val;
		}
		static public string GetColumnValueWithDefault(DataColumn col, DataRow row, string def)
		{
			string val = GetValueWithDefault(row[col], def);
			return val;
		}
		static public bool GetColumnValueWithDefault(DataColumn col, DataRow row, bool def)
		{
			bool val = GetValueWithDefault(row[col], def);
			return val;
		}
		static public DateTime GetColumnValueWithDefault(DataColumn col, DataRow row, DateTime def)
		{
			DateTime val = GetValueWithDefault(row[col], def);
			return val;
		}
	}


}
