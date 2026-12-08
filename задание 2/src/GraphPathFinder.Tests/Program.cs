using System;
using System.Collections.Generic;
using GraphPathFinder.Core;

namespace GraphPathFinder.Tests
{
    static class Program
    {
        private static int _passed;
        private static int _failed;

        static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Тестирование: Тема 2 (Кратчайшие пути в графе) ===");

            Run("T2.1 Дейкстра на контрольном графе A->D = 8 (A->C->B->D)", () =>
            {
                GraphModel g = BuildSample();
                int[] prev;
                double[] dist = PathFinder.Dijkstra(g, 0, out prev);
                List<int> path = PathFinder.RestorePath(0, 3, prev);
                AssertEqual(8.0, dist[3], "dist[D]");
                AssertSeq(new[] { 0, 2, 1, 3 }, path);
            });

            Run("T2.2 Флойд-Уоршелл на контрольном графе (все пары)", () =>
            {
                GraphModel g = BuildSample();
                int?[,] next;
                double[,] d = PathFinder.Floyd(g, out next);
                AssertEqual(3.0, d[0, 1], "A-B");
                AssertEqual(1.0, d[0, 2], "A-C");
                AssertEqual(8.0, d[0, 3], "A-D");
                AssertEqual(2.0, d[1, 2], "B-C");
                AssertEqual(5.0, d[1, 3], "B-D");
                AssertEqual(7.0, d[2, 3], "C-D");
                List<int> cToD = PathFinder.RestoreFloydPath(2, 3, next);
                AssertSeq(new[] { 2, 1, 3 }, cToD);
            });

            Run("T2.3 Одиночная вершина N=1", () =>
            {
                GraphModel g = new GraphModel(1);
                int[] prev;
                double[] dist = PathFinder.Dijkstra(g, 0, out prev);
                AssertEqual(0.0, dist[0], "dist[0]");
                int?[,] next;
                double[,] d = PathFinder.Floyd(g, out next);
                AssertEqual(0.0, d[0, 0], "d[0,0]");
            });

            Run("T2.4 Граф без рёбер (недостижимость)", () =>
            {
                GraphModel g = new GraphModel(3);
                int[] prev;
                double[] dist = PathFinder.Dijkstra(g, 0, out prev);
                if (!double.IsPositiveInfinity(dist[1]) || !double.IsPositiveInfinity(dist[2]))
                    throw new Exception("Ожидалась бесконечность");
                if (PathFinder.RestorePath(0, 2, prev) != null)
                    throw new Exception("Путь должен быть null");
            });

            Run("T2.5 Полный граф K4", () =>
            {
                GraphModel g = new GraphModel(4);
                for (int i = 0; i < 4; i++)
                    for (int j = i + 1; j < 4; j++)
                        g.SetEdge(i, j, 2.0);
                int[] prev;
                double[] dist = PathFinder.Dijkstra(g, 0, out prev);
                AssertEqual(2.0, dist[3], "dist[3]");
            });

            Run("T2.6 Отрицательный вес вызывает ArgumentException", () =>
            {
                GraphModel g = new GraphModel(2);
                AssertThrows<ArgumentException>(() => g.SetEdge(0, 1, -5.0));
            });

            Run("T2.7 Пустой граф N=0 вызывает ArgumentException", () =>
            {
                AssertThrows<ArgumentException>(() => new GraphModel(0));
            });

            Console.WriteLine("Итого: пройдено {0}, провалено {1}", _passed, _failed);
            return _failed == 0 ? 0 : 1;
        }

        private static GraphModel BuildSample()
        {
            GraphModel g = new GraphModel(4);
            g.SetEdge(0, 1, 4);
            g.SetEdge(0, 2, 1);
            g.SetEdge(2, 1, 2);
            g.SetEdge(1, 3, 5);
            g.SetEdge(2, 3, 8);
            return g;
        }

        private static void Run(string name, Action test)
        {
            try { test(); _passed++; Console.WriteLine("[PASS] " + name); }
            catch (Exception ex) { _failed++; Console.WriteLine("[FAIL] " + name + " -> " + ex.Message); }
        }

        private static void AssertEqual(double expected, double actual, string label)
        {
            if (Math.Abs(expected - actual) > 1e-6)
                throw new Exception(string.Format("{0}: ожидалось {1}, получено {2}", label, expected, actual));
        }

        private static void AssertSeq(int[] expected, List<int> actual)
        {
            if (actual == null || actual.Count != expected.Length)
                throw new Exception("Длина маршрута не совпадает");
            for (int i = 0; i < expected.Length; i++)
                if (actual[i] != expected[i])
                    throw new Exception(string.Format("Шаг {0}: ожидалось {1}, получено {2}", i, expected[i], actual[i]));
        }

        private static void AssertThrows<TEx>(Action action) where TEx : Exception
        {
            try { action(); }
            catch (TEx) { return; }
            throw new Exception("Ожидалось исключение " + typeof(TEx).Name);
        }
    }
}
