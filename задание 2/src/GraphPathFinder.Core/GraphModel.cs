using System;

namespace GraphPathFinder.Core
{
    /// <summary>Модель взвешенного графа на основе матрицы смежности.</summary>
    public class GraphModel
    {
        /// <summary>Число вершин графа.</summary>
        public int VertexCount { get; private set; }

        /// <summary>Имена вершин (по умолчанию A, B, C, ...).</summary>
        public string[] Names { get; set; }

        /// <summary>Матрица смежности: null означает отсутствие ребра.</summary>
        public double?[,] Matrix { get; private set; }

        /// <summary>Создаёт пустой граф с заданным числом вершин.</summary>
        public GraphModel(int vertexCount)
        {
            if (vertexCount < 1)
                throw new ArgumentException("Число вершин должно быть не меньше 1.");
            VertexCount = vertexCount;
            Matrix = new double?[vertexCount, vertexCount];
            Names = new string[vertexCount];
            for (int i = 0; i < vertexCount; i++)
                Names[i] = ((char)('A' + i)).ToString();
        }

        /// <summary>Задаёт ребро (i, j) весом w. При directed = false ребро добавляется в обе стороны.</summary>
        public void SetEdge(int i, int j, double w, bool directed = false)
        {
            if (i < 0 || i >= VertexCount || j < 0 || j >= VertexCount)
                throw new ArgumentOutOfRangeException("Индекс вершины вне диапазона.");
            if (w < 0)
                throw new ArgumentException("Вес ребра не может быть отрицательным.");

            Matrix[i, j] = w;
            if (!directed)
                Matrix[j, i] = w;
        }

        /// <summary>Возвращает true, если ребро (i, j) существует.</summary>
        public bool HasEdge(int i, int j)
        {
            return Matrix[i, j].HasValue;
        }
    }
}
