using System;
using System.Collections.Generic;

namespace GraphPathFinder.Core
{
    /// <summary>Двоичная мин-куча (приоритетная очередь) для алгоритма Дейкстры.</summary>
    internal sealed class MinHeap
    {
        private struct Entry
        {
            public int Vertex;
            public double Dist;
        }

        private readonly List<Entry> _items = new List<Entry>();

        public int Count
        {
            get { return _items.Count; }
        }

        public void Push(int vertex, double dist)
        {
            _items.Add(new Entry { Vertex = vertex, Dist = dist });
            SiftUp(_items.Count - 1);
        }

        public int PopMin(out double dist)
        {
            Entry top = _items[0];
            int last = _items.Count - 1;
            _items[0] = _items[last];
            _items.RemoveAt(last);
            if (_items.Count > 0) SiftDown(0);
            dist = top.Dist;
            return top.Vertex;
        }

        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (_items[parent].Dist <= _items[i].Dist) break;
                Entry tmp = _items[parent];
                _items[parent] = _items[i];
                _items[i] = tmp;
                i = parent;
            }
        }

        private void SiftDown(int i)
        {
            int n = _items.Count;
            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int smallest = i;
                if (left < n && _items[left].Dist < _items[smallest].Dist) smallest = left;
                if (right < n && _items[right].Dist < _items[smallest].Dist) smallest = right;
                if (smallest == i) break;
                Entry tmp = _items[smallest];
                _items[smallest] = _items[i];
                _items[i] = tmp;
                i = smallest;
            }
        }
    }

    /// <summary>Алгоритмы поиска кратчайших путей: Дейкстра (с приоритетной очередью) и Флойд–Уоршелл.</summary>
    public static class PathFinder
    {
        /// <summary>
        /// Алгоритм Дейкстры от одного источника с использованием двоичной мин-кучи (O((V+E) log V)).
        /// prev[i] — вершина, из которой пришли в i на кратчайшем пути.
        /// </summary>
        public static double[] Dijkstra(GraphModel g, int source, out int[] prev)
        {
            if (g == null) throw new ArgumentNullException("g");
            int n = g.VertexCount;
            if (source < 0 || source >= n) throw new ArgumentOutOfRangeException("source");
            ValidateNonNegativeWeights(g);

            double[] dist = new double[n];
            bool[] done = new bool[n];
            prev = new int[n];
            for (int i = 0; i < n; i++)
            {
                dist[i] = double.PositiveInfinity;
                prev[i] = -1;
            }
            dist[source] = 0;

            MinHeap pq = new MinHeap();
            pq.Push(source, 0);

            while (pq.Count > 0)
            {
                double d;
                int u = pq.PopMin(out d);
                if (done[u]) continue;
                done[u] = true;

                for (int v = 0; v < n; v++)
                {
                    if (u == v || !g.HasEdge(u, v)) continue;
                    double nd = dist[u] + g.Matrix[u, v].Value;
                    if (nd < dist[v])
                    {
                        dist[v] = nd;
                        prev[v] = u;
                        pq.Push(v, nd);
                    }
                }
            }
            return dist;
        }

        /// <summary>Восстановление маршрута по массиву предшественников. null — путь не существует.</summary>
        public static List<int> RestorePath(int source, int target, int[] prev)
        {
            List<int> path = new List<int>();
            int v = target;
            while (v != -1)
            {
                path.Add(v);
                if (v == source)
                {
                    path.Reverse();
                    return path;
                }
                v = prev[v];
            }
            return null;
        }

        /// <summary>
        /// Алгоритм Флойда–Уоршелла: кратчайшие пути между всеми парами вершин.
        /// next[i, j] — следующая вершина на кратчайшем пути из i в j.
        /// </summary>
        public static double[,] Floyd(GraphModel g, out int?[,] next)
        {
            if (g == null) throw new ArgumentNullException("g");
            ValidateNonNegativeWeights(g);

            int n = g.VertexCount;
            double[,] d = new double[n, n];
            next = new int?[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        d[i, j] = 0;
                        continue;
                    }
                    if (g.HasEdge(i, j))
                    {
                        d[i, j] = g.Matrix[i, j].Value;
                        next[i, j] = j;
                    }
                    else
                    {
                        d[i, j] = double.PositiveInfinity;
                    }
                }
            }

            for (int k = 0; k < n; k++)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (d[i, k] + d[k, j] < d[i, j])
                        {
                            d[i, j] = d[i, k] + d[k, j];
                            next[i, j] = next[i, k];
                        }
                    }
                }
            }
            return d;
        }

        /// <summary>Восстановление пути по матрице next из алгоритма Флойда.</summary>
        public static List<int> RestoreFloydPath(int i, int j, int?[,] next)
        {
            if (i == j) return new List<int> { i };
            if (!next[i, j].HasValue) return null;
            List<int> path = new List<int> { i };
            while (i != j)
            {
                i = next[i, j].Value;
                path.Add(i);
            }
            return path;
        }

        private static void ValidateNonNegativeWeights(GraphModel g)
        {
            int n = g.VertexCount;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (g.Matrix[i, j].HasValue && g.Matrix[i, j].Value < 0)
                        throw new ArgumentException("Отрицательные веса рёбер не допускаются.");
                }
            }
        }
    }
}
