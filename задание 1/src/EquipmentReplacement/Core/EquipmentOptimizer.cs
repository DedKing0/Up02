using System;

namespace EquipmentReplacement.Core
{
    /// <summary>Результат оптимизации: минимальные затраты, план замен и затраты по годам.</summary>
    public class OptimizationResult
    {
        /// <summary>Минимальные суммарные затраты за весь горизонт планирования.</summary>
        public double TotalCost { get; set; }

        /// <summary>План по годам: true — оборудование сохраняется, false — заменяется.</summary>
        public bool[] Keep { get; set; }

        /// <summary>Возраст оборудования на начало каждого года.</summary>
        public int[] StartAges { get; set; }

        /// <summary>Затраты (эксплуатация + возможная замена) в каждом году.</summary>
        public double[] YearCosts { get; set; }

        /// <summary>Таблица Беллмана F(t, s): минимальные затраты с года t до конца при возрасте s.</summary>
        public double[,] CostTable { get; set; }
    }

    /// <summary>Расчётный модуль: динамическое программирование задачи о замене оборудования.</summary>
    public static class EquipmentOptimizer
    {
        /// <summary>
        /// Находит оптимальный план замены оборудования методом динамического программирования.
        /// Обратным ходом заполняется таблица F(t, s), прямым проходом восстанавливается план.
        /// </summary>
        /// <param name="n">Срок планирования (лет, от 1 до 50).</param>
        /// <param name="replaceCost">Стоимость приобретения нового оборудования (неотрицательная).</param>
        /// <param name="runningCosts">Затраты на эксплуатацию по возрастам; для возрастов больше длины таблицы берётся последний элемент.</param>
        /// <param name="initialAge">Начальный возраст оборудования в начале первого года.</param>
        /// <returns>Объект <see cref="OptimizationResult"/> с итоговой суммой и планом по годам.</returns>
        public static OptimizationResult Solve(int n, double replaceCost, double[] runningCosts, int initialAge)
        {
            if (n < 1 || n > 50)
                throw new ArgumentException("Срок планирования должен быть от 1 до 50 лет.");
            if (runningCosts == null || runningCosts.Length == 0)
                throw new ArgumentException("Таблица затрат на эксплуатацию пуста.");
            if (replaceCost < 0)
                throw new ArgumentException("Стоимость замены не может быть отрицательной.");
            if (initialAge < 0)
                throw new ArgumentException("Начальный возраст не может быть отрицательным.");
            for (int i = 0; i < runningCosts.Length; i++)
            {
                if (runningCosts[i] < 0)
                    throw new ArgumentException("Затраты на эксплуатацию не могут быть отрицательными.");
            }

            int maxAge = runningCosts.Length - 1;
            double[,] f = new double[n, maxAge + 1];

            // База: последний год (t = n - 1)
            for (int s = 0; s <= maxAge; s++)
            {
                double keepLast = runningCosts[s];
                double replaceLast = replaceCost + runningCosts[0];
                f[n - 1, s] = Math.Min(keepLast, replaceLast);
            }

            // Обратный ход: от t = n - 2 к 0
            for (int t = n - 2; t >= 0; t--)
            {
                for (int s = 0; s <= maxAge; s++)
                {
                    int nextKeepAge = Math.Min(s + 1, maxAge);
                    int nextReplaceAge = Math.Min(1, maxAge);
                    double keep = runningCosts[s] + f[t + 1, nextKeepAge];
                    double replace = replaceCost + runningCosts[0] + f[t + 1, nextReplaceAge];
                    f[t, s] = Math.Min(keep, replace);
                }
            }

            // Восстановление оптимального плана прямым проходом
            bool[] keepPlan = new bool[n];
            int[] startAges = new int[n];
            double[] yearCosts = new double[n];
            int age = Math.Min(initialAge, maxAge);

            for (int t = 0; t < n; t++)
            {
                startAges[t] = (t == 0) ? initialAge : age;
                int ageKey = Math.Min(age, maxAge);
                int nextKeepAge = Math.Min(ageKey + 1, maxAge);
                int nextReplaceAge = Math.Min(1, maxAge);

                double keep = runningCosts[ageKey] + (t < n - 1 ? f[t + 1, nextKeepAge] : 0);
                double replace = replaceCost + runningCosts[0] + (t < n - 1 ? f[t + 1, nextReplaceAge] : 0);

                if (keep <= replace)
                {
                    keepPlan[t] = true;
                    yearCosts[t] = runningCosts[ageKey];
                    age = Math.Min(ageKey + 1, maxAge);
                }
                else
                {
                    keepPlan[t] = false;
                    yearCosts[t] = replaceCost + runningCosts[0];
                    age = Math.Min(1, maxAge);
                }
            }

            return new OptimizationResult
            {
                TotalCost = f[0, Math.Min(initialAge, maxAge)],
                Keep = keepPlan,
                StartAges = startAges,
                YearCosts = yearCosts,
                CostTable = f
            };
        }
    }
}
