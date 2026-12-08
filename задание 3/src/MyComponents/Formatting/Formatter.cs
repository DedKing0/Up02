using System;
using System.Globalization;

namespace MyComponents.Formatting
{
    /// <summary>Служебный класс форматирования значений для отображения.</summary>
    public static class Formatter
    {
        /// <summary>Форматирует сумму в денежный вид: 1234.5 -> "1 234,50 руб."</summary>
        public static string Money(decimal value)
        {
            return value.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")) + " руб.";
        }

        /// <summary>Форматирует дату в виде "дд.мм.гггг".</summary>
        public static string Date(DateTime value)
        {
            return value.ToString("dd.MM.yyyy");
        }

        /// <summary>Форматирует долю как проценты: 0.25 -> "25,0%".</summary>
        public static string Percent(double fraction)
        {
            return (fraction * 100).ToString("0.0", CultureInfo.GetCultureInfo("ru-RU")) + "%";
        }

        /// <summary>Обрезает строку до заданной длины, добавляя многоточие.</summary>
        public static string Truncate(string value, int maxLength)
        {
            if (maxLength <= 0) return string.Empty;
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength) return value;
            if (maxLength == 1) return "…";
            return value.Substring(0, maxLength - 1) + "…";
        }
    }
}
