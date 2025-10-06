namespace domain.DomainObjects.IntgEntity
{
    public class ValidationEntity
    {
        public string ErrorMessages = string.Empty;
        public bool Success { get; set; } = true;

        public static void ValidateIsEqual(object object1, object object2, string message)
        {
            if (object1.Equals(object2))
            {
                throw new Exception(message);
            }
        }

        public static void ValidateIsNotEqual(object object1, object object2, string message)
        {
            if (!object1.Equals(object2))
            {
                throw new Exception(message);
            }
        }

        public static void ValidateIsEmpty(string value, string message)
        {
            if (value == null || value.Trim().Length == 0)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateIsNull(object? object1, string message)
        {
            if (object1 == null)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateIsNullOrZero(int? value, string message)
        {
            if (value == null || value == 0)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateIsFalse(bool boolvalue, string message)
        {
            if (!boolvalue)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateIsTrue(bool boolvalue, string message)
        {
            if (boolvalue)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateMinMax(int value, double min, double max, string message)
        {
            if (value < min || value > max)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateMinMax(double value, double min, double max, string message)
        {
            if (value < min || value > max)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateMinMax(float value, float min, float max, string message)
        {
            if (value < min || value > max)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateMinMax(int value, int min, int max, string message)
        {
            if (value < min || value > max)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateMinMax(int? value, int min, int max, string message)
        {
            if (value == null) return;
            if (value < min || value > max)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateMinMax(long value, long min, long max, string message)
        {
            if (value < min || value > max)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateMinMax(decimal value, decimal min, decimal max, string message)
        {
            if (value < min || value > max)
            {
                throw new Exception(message);
            }
        }

        public static void ValidateFieldLength(string? value, int length, string message)
        {
            if (value != null && value.Length > length)
            {
                throw new Exception(message);
            }
        }
    }
}