using System;
using System.Collections.Generic;
using System.IO;
using MyComponents.Controls;
using MyComponents.Formatting;
using MyComponents.Logging;
using MyComponents.Validation;

namespace MyComponents.Tests
{
    static class Program
    {
        private static int _passed;
        private static int _failed;

        [STAThread]
        static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Тестирование: Тема 3 (Библиотека MyComponents) ===");

            Run("T3.1 Validator.IsNonEmpty (обычная строка, пробелы, пустая)", () =>
            {
                AssertTrue(Validator.IsNonEmpty("Товар"), "непустая");
                AssertFalse(Validator.IsNonEmpty("   "), "пробелы");
                AssertFalse(Validator.IsNonEmpty(""), "пустая");
                AssertFalse(Validator.IsNonEmpty(null), "null");
            });

            Run("T3.2 Validator.IsIntInRange (границы 1..1000 и вне диапазона)", () =>
            {
                AssertTrue(Validator.IsIntInRange("1", 1, 1000), "нижняя граница");
                AssertTrue(Validator.IsIntInRange("1000", 1, 1000), "верхняя граница");
                AssertFalse(Validator.IsIntInRange("0", 1, 1000), "ниже минимума");
                AssertFalse(Validator.IsIntInRange("1001", 1, 1000), "выше максимума");
                AssertFalse(Validator.IsIntInRange("abc", 1, 1000), "не число");
            });

            Run("T3.3 Validator.IsDouble, IsPositiveDouble и MatchesPattern", () =>
            {
                AssertTrue(Validator.IsDouble("12.5"), "double точка");
                AssertTrue(Validator.IsDouble("12,5"), "double запятая");
                AssertFalse(Validator.IsDouble("x"), "не число");
                AssertTrue(Validator.IsPositiveDouble("0.5"), "положительное double");
                AssertFalse(Validator.IsPositiveDouble("0"), "ноль не > 0");
                AssertFalse(Validator.IsPositiveDouble("-3.2"), "отрицательное");
                AssertTrue(Validator.MatchesPattern("test@mail.ru", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"), "email");
                AssertFalse(Validator.MatchesPattern("bad", @"^\d+$"), "pattern fail");
            });

            Run("T3.4 Formatter (Money, Date, Percent, Truncate)", () =>
            {
                AssertEqual("01.12.2026", Formatter.Date(new DateTime(2026, 12, 1)), "Date");
                AssertEqual("25,0%", Formatter.Percent(0.25), "Percent");
                AssertEqual("1\u00A0234,50 руб.", Formatter.Money(1234.5m), "Money");
                AssertEqual("Программир…", Formatter.Truncate("Программирование", 11), "Truncate");
                AssertEqual("Кратко", Formatter.Truncate("Кратко", 10), "NoTruncate");
            });

            Run("T3.5 LabeledTextBox (интеграция с Validator и событие ValidationChanged)", () =>
            {
                using (LabeledTextBox box = new LabeledTextBox())
                {
                    int events = 0;
                    box.ValidationChanged += (s, e) => events++;
                    box.ValidationRule = LabeledTextBox.IntRule(1, 10);
                    box.Text = "5";
                    AssertTrue(box.IsValid, "5 допустимо");
                    box.Text = "99";
                    AssertFalse(box.IsValid, "99 недопустимо");
                    AssertTrue(events >= 2, "события ValidationChanged вызваны");
                }
            });

            Run("T3.6 SimpleBarChart.SetData обновляет Items", () =>
            {
                using (SimpleBarChart chart = new SimpleBarChart())
                {
                    chart.SetData(new[]
                    {
                        new KeyValuePair<string, double>("A", 10),
                        new KeyValuePair<string, double>("B", 20)
                    });
                    AssertEqual(2, chart.Items.Count, "Items.Count");
                }
            });

            Run("T3.7 Logger записывает сообщение в файл и вызывает LogWritten", () =>
            {
                string tmp = Path.Combine(Path.GetTempPath(), "mycomponents_test_" + Guid.NewGuid().ToString("N") + ".log");
                string old = Logger.LogFilePath;
                string captured = null;
                Action<string> handler = line => captured = line;
                try
                {
                    Logger.LogFilePath = tmp;
                    Logger.LogWritten += handler;
                    Logger.Info("Тест записи");
                    AssertTrue(File.Exists(tmp), "файл лога создан");
                    string text = File.ReadAllText(tmp);
                    AssertTrue(text.Contains("[INFO] Тест записи"), "содержимое лога");
                    AssertTrue(captured != null && captured.Contains("Тест записи"), "событие LogWritten");
                }
                finally
                {
                    Logger.LogWritten -= handler;
                    Logger.LogFilePath = old;
                    if (File.Exists(tmp)) File.Delete(tmp);
                }
            });

            Run("T3.8 Версия сборки MyComponents обновлена до 1.1.0.0", () =>
            {
                Version v = typeof(Validator).Assembly.GetName().Version;
                AssertEqual("1.1.0.0", v.ToString(), "AssemblyVersion");
            });

            Console.WriteLine("Итого: пройдено {0}, провалено {1}", _passed, _failed);
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try { test(); _passed++; Console.WriteLine("[PASS] " + name); }
            catch (Exception ex) { _failed++; Console.WriteLine("[FAIL] " + name + " -> " + ex.Message); }
        }

        private static void AssertTrue(bool cond, string msg) { if (!cond) throw new Exception("Ожидалось true: " + msg); }
        private static void AssertFalse(bool cond, string msg) { if (cond) throw new Exception("Ожидалось false: " + msg); }
        private static void AssertEqual<T>(T expected, T actual, string label)
        {
            if (!Equals(expected, actual))
                throw new Exception(string.Format("{0}: ожидалось '{1}', получено '{2}'", label, expected, actual));
        }
    }
}
