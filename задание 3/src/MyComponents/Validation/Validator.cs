using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MyComponents.Validation
{
    /// <summary>Служебный класс проверки данных ввода.</summary>
    public static class Validator
    {
        /// <summary>Проверяет, что строка не пустая и не состоит из пробелов.</summary>
        public static bool IsNonEmpty(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        /// <summary>Проверяет, что строка является целым числом в диапазоне [min, max].</summary>
        public static bool IsIntInRange(string value, int min, int max)
        {
            int n;
            if (!int.TryParse(value, out n)) return false;
            return n >= min && n <= max;
        }

        /// <summary>Проверяет, что строка является вещественным числом.</summary>
        public static bool IsDouble(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            double d;
            return double.TryParse(value.Trim().Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out d);
        }

        /// <summary>Проверяет, что строка является положительным вещественным числом (&gt; 0).</summary>
        public static bool IsPositiveDouble(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            double d;
            return double.TryParse(value.Trim().Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out d) && d > 0;
        }

        /// <summary>Проверяет строку по регулярному выражению (например, телефон, e-mail).</summary>
        public static bool MatchesPattern(string value, string pattern)
        {
            if (value == null || pattern == null) return false;
            return Regex.IsMatch(value, pattern);
        }
    }
}
