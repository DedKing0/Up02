using System;
using EquipmentReplacement.Core;

namespace EquipmentReplacement.Tests
{
    static class Program
    {
        private static int _passed;
        private static int _failed;

        static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Тестирование: Тема 1 (Задача о замене оборудования) ===");

            Run("T1.1 Контрольный пример (замена выгодна: N=4, replace=3500)", () =>
            {
                var r = EquipmentOptimizer.Solve(4, 3500, new double[] { 1000, 1500, 2500, 4000 }, 0);
                AssertEqual(8500.0, r.TotalCost, "TotalCost");
                AssertBoolArray(new[] { true, true, false, true }, r.Keep, "KeepPlan");
            });

            Run("T1.2 Контрольный пример (сохранение выгоднее: N=4, replace=5000)", () =>
            {
                var r = EquipmentOptimizer.Solve(4, 5000, new double[] { 1000, 1500, 2500, 4000 }, 0);
                AssertEqual(9000.0, r.TotalCost, "TotalCost");
                AssertBoolArray(new[] { true, true, true, true }, r.Keep, "KeepPlan");
            });

            Run("T1.3 Граничный случай N=1 (сохранить дешевле)", () =>
            {
                var r = EquipmentOptimizer.Solve(1, 5000, new double[] { 1000, 2000 }, 1);
                AssertEqual(2000.0, r.TotalCost, "TotalCost");
                AssertBoolArray(new[] { true }, r.Keep, "KeepPlan");
            });

            Run("T1.4 Граничный случай N=1 (заменить дешевле)", () =>
            {
                var r = EquipmentOptimizer.Solve(1, 500, new double[] { 1000, 3000 }, 1);
                AssertEqual(1500.0, r.TotalCost, "TotalCost");
                AssertBoolArray(new[] { false }, r.Keep, "KeepPlan");
            });

            Run("T1.5 Равные затраты по всем возрастам", () =>
            {
                var r = EquipmentOptimizer.Solve(5, 2000, new double[] { 1200, 1200, 1200 }, 0);
                AssertEqual(6000.0, r.TotalCost, "TotalCost");
                AssertBoolArray(new[] { true, true, true, true, true }, r.Keep, "KeepPlan");
            });

            Run("T1.6 Нулевые затраты на эксплуатацию", () =>
            {
                var r = EquipmentOptimizer.Solve(4, 3000, new double[] { 0, 0, 0 }, 0);
                AssertEqual(0.0, r.TotalCost, "TotalCost");
                AssertBoolArray(new[] { true, true, true, true }, r.Keep, "KeepPlan");
            });

            Run("T1.7 Начальный возраст больше длины таблицы", () =>
            {
                var r = EquipmentOptimizer.Solve(2, 10000, new double[] { 500, 900, 1500 }, 10);
                AssertEqual(3000.0, r.TotalCost, "TotalCost");
                AssertBoolArray(new[] { true, true }, r.Keep, "KeepPlan");
            });

            Run("T1.8 Некорректное N=0 вызывает ArgumentException", () =>
            {
                AssertThrows<ArgumentException>(() => EquipmentOptimizer.Solve(0, 1000, new double[] { 100 }, 0));
            });

            Run("T1.9 Отрицательная стоимость замены вызывает ArgumentException", () =>
            {
                AssertThrows<ArgumentException>(() => EquipmentOptimizer.Solve(3, -100, new double[] { 100 }, 0));
            });

            Run("T1.10 Пустая таблица затрат вызывает ArgumentException", () =>
            {
                AssertThrows<ArgumentException>(() => EquipmentOptimizer.Solve(3, 1000, new double[0], 0));
            });

            Console.WriteLine("Итого: пройдено {0}, провалено {1}", _passed, _failed);
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("[PASS] " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("[FAIL] " + name + " -> " + ex.Message);
            }
        }

        private static void AssertEqual(double expected, double actual, string label)
        {
            if (Math.Abs(expected - actual) > 1e-6)
                throw new Exception(string.Format("{0}: ожидалось {1}, получено {2}", label, expected, actual));
        }

        private static void AssertBoolArray(bool[] expected, bool[] actual, string label)
        {
            if (expected.Length != actual.Length)
                throw new Exception(label + ": несовпадение длины массива");
            for (int i = 0; i < expected.Length; i++)
                if (expected[i] != actual[i])
                    throw new Exception(string.Format("{0}[{1}]: ожидалось {2}, получено {3}", label, i, expected[i], actual[i]));
        }

        private static void AssertThrows<TEx>(Action action) where TEx : Exception
        {
            try { action(); }
            catch (TEx) { return; }
            throw new Exception("Ожидалось исключение " + typeof(TEx).Name);
        }
    }
}
