using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using GraphPathFinder.Core;

namespace GraphPathFinder
{
    /// <summary>Главное окно: ввод графа, расчёт кратчайших путей, визуализация.</summary>
    public class MainForm : Form
    {
        private GraphModel _graph;
        private readonly DataGridView _grid;
        private readonly NumericUpDown _numN;
        private readonly ComboBox _cbFrom;
        private readonly ComboBox _cbTo;
        private readonly ListBox _lstResult;
        private readonly Panel _panel;
        private List<int> _highlightPath;
        private int _hlFrom = -1;
        private int _hlTo = -1;

        /// <summary>Инициализирует главное окно поиска кратчайших путей.</summary>
        public MainForm()
        {
            Text = "Кратчайшие пути в графе (Дейкстра, Флойд–Уоршелл)";
            Size = new Size(1160, 720);
            StartPosition = FormStartPosition.CenterScreen;

            FlowLayoutPanel top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 8, 8, 0) };
            top.Controls.Add(new Label { Text = "Вершин:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            _numN = new NumericUpDown { Minimum = 1, Maximum = 12, Value = 4, Width = 50 };
            Button btnBuild = new Button { Text = "Построить", Width = 95 };
            btnBuild.Click += (s, e) => BuildGrid((int)_numN.Value);
            top.Controls.Add(_numN);
            top.Controls.Add(btnBuild);

            top.Controls.Add(new Label { Text = "Из:", AutoSize = true, Padding = new Padding(8, 8, 0, 0) });
            _cbFrom = new ComboBox { Width = 60, DropDownStyle = ComboBoxStyle.DropDownList };
            top.Controls.Add(_cbFrom);
            top.Controls.Add(new Label { Text = "В:", AutoSize = true, Padding = new Padding(6, 8, 0, 0) });
            _cbTo = new ComboBox { Width = 60, DropDownStyle = ComboBoxStyle.DropDownList };
            top.Controls.Add(_cbTo);

            Button btnDijkstra = new Button { Text = "Дейкстра (путь)", Width = 140 };
            btnDijkstra.Click += (s, e) => RunDijkstra();
            Button btnFloyd = new Button { Text = "Флойд (все пары)", Width = 140 };
            btnFloyd.Click += (s, e) => RunFloyd();
            Button btnSample = new Button { Text = "Пример", Width = 90 };
            btnSample.Click += (s, e) => LoadSampleGraph();
            Button btnLoad = new Button { Text = "Из файла...", Width = 110 };
            btnLoad.Click += (s, e) => LoadFromFile();

            top.Controls.Add(btnDijkstra);
            top.Controls.Add(btnFloyd);
            top.Controls.Add(btnSample);
            top.Controls.Add(btnLoad);

            Panel left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                RowHeadersWidth = 55,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            left.Controls.Add(_grid);

            Panel right = new Panel { Dock = DockStyle.Right, Width = 490, Padding = new Padding(8) };
            _lstResult = new ListBox { Dock = DockStyle.Top, Height = 230, Font = new Font("Consolas", 9.5f) };
            _panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            _panel.Paint += Panel_Paint;
            right.Controls.Add(_panel);
            right.Controls.Add(_lstResult);

            Controls.Add(left);
            Controls.Add(right);
            Controls.Add(top);

            LoadSampleGraph();
        }

        /// <summary>Загружает контрольный пример графа из ТЗ (A-B=4, A-C=1, C-B=2, B-D=5, C-D=8) и выполняет расчёт.</summary>
        public void LoadSampleGraph()
        {
            _numN.Value = 4;
            BuildGrid(4);
            SetGridEdge(0, 1, 4);
            SetGridEdge(0, 2, 1);
            SetGridEdge(2, 1, 2);
            SetGridEdge(1, 3, 5);
            SetGridEdge(2, 3, 8);
            _cbFrom.SelectedIndex = 0; // A
            _cbTo.SelectedIndex = 3;   // D
            RunDijkstra();
        }

        private void SetGridEdge(int i, int j, double w)
        {
            string val = w.ToString(CultureInfo.InvariantCulture);
            _grid.Rows[i].Cells[j].Value = val;
            _grid.Rows[j].Cells[i].Value = val;
        }

        private void BuildGrid(int n)
        {
            try { _graph = new GraphModel(n); }
            catch (Exception ex) { MessageBox.Show(ex.Message); return; }

            _cbFrom.Items.Clear();
            _cbTo.Items.Clear();
            foreach (string name in _graph.Names)
            {
                _cbFrom.Items.Add(name);
                _cbTo.Items.Add(name);
            }
            if (n > 0)
            {
                _cbFrom.SelectedIndex = 0;
                _cbTo.SelectedIndex = n > 1 ? 1 : 0;
            }

            _grid.Columns.Clear();
            _grid.Rows.Clear();
            for (int j = 0; j < n; j++)
                _grid.Columns.Add("c" + j, _graph.Names[j]);

            for (int i = 0; i < n; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.HeaderCell.Value = _graph.Names[i];
                for (int j = 0; j < n; j++)
                {
                    DataGridViewTextBoxCell cell = new DataGridViewTextBoxCell();
                    if (i == j)
                    {
                        cell.Value = "0";
                        cell.Style.BackColor = Color.WhiteSmoke;
                    }
                    row.Cells.Add(cell);
                }
                int rowIndex = _grid.Rows.Add(row);
                _grid.Rows[rowIndex].Cells[i].ReadOnly = true;
            }
            _lstResult.Items.Clear();
            _highlightPath = null;
            _hlFrom = -1;
            _hlTo = -1;
            _panel.Invalidate();
        }

        /// <summary>Считывает матрицу из таблицы. Бросает FormatException при некорректных данных.</summary>
        private GraphModel ReadGrid()
        {
            int n = (int)_numN.Value;
            GraphModel g = new GraphModel(n);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j) continue;
                    object cell = _grid.Rows[i].Cells[j].Value;
                    if (cell == null) continue;
                    string text = cell.ToString().Trim();
                    if (text.Length == 0) continue;

                    double w;
                    if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out w))
                        throw new FormatException(string.Format("Вес ребра {0}-{1} не является числом.", g.Names[i], g.Names[j]));
                    if (w < 0)
                        throw new FormatException("Отрицательные веса не допускаются (алгоритмы Дейкстры и Флойда не применимы).");
                    g.SetEdge(i, j, w, true);
                }
            }

            // Симметризуем, если заполнена только одна половина матрицы
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (g.HasEdge(i, j) && !g.HasEdge(j, i))
                        g.SetEdge(j, i, g.Matrix[i, j].Value, true);
                    else if (!g.HasEdge(i, j) && g.HasEdge(j, i))
                        g.SetEdge(i, j, g.Matrix[j, i].Value, true);
                }
            }
            return g;
        }

        /// <summary>Выполняет алгоритм Дейкстры для выбранных вершин.</summary>
        public void RunDijkstra()
        {
            try
            {
                _graph = ReadGrid();
                int from = _cbFrom.SelectedIndex;
                int to = _cbTo.SelectedIndex;
                int[] prev;
                double[] dist = PathFinder.Dijkstra(_graph, from, out prev);
                List<int> path = PathFinder.RestorePath(from, to, prev);

                _lstResult.Items.Clear();
                _lstResult.Items.Add("Кратчайшие расстояния от " + _graph.Names[from] + " (Дейкстра):");
                for (int i = 0; i < _graph.VertexCount; i++)
                {
                    _lstResult.Items.Add(string.Format("  {0} : {1}",
                        _graph.Names[i],
                        double.IsPositiveInfinity(dist[i]) ? "недостижима" : dist[i].ToString("0.##")));
                }

                if (path == null)
                {
                    _lstResult.Items.Add("Путь " + _graph.Names[from] + " -> " + _graph.Names[to] + " не существует.");
                    _highlightPath = null;
                    _hlFrom = from;
                    _hlTo = to;
                }
                else
                {
                    _lstResult.Items.Add("Маршрут " + _graph.Names[from] + " -> " + _graph.Names[to] + ": " +
                        string.Join(" -> ", ConvertAll(path, i => _graph.Names[i])) +
                        " (длина " + dist[to].ToString("0.##") + ")");
                    _highlightPath = path;
                    _hlFrom = from;
                    _hlTo = to;
                }
                _panel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string[] ConvertAll(List<int> list, Func<int, string> f)
        {
            string[] r = new string[list.Count];
            for (int i = 0; i < list.Count; i++) r[i] = f(list[i]);
            return r;
        }

        /// <summary>Выполняет алгоритм Флойда–Уоршелла для всех пар вершин.</summary>
        public void RunFloyd()
        {
            try
            {
                _graph = ReadGrid();
                int?[,] next;
                double[,] d = PathFinder.Floyd(_graph, out next);

                _lstResult.Items.Clear();
                _lstResult.Items.Add("Таблица кратчайших расстояний (Флойд–Уоршелл):");
                string header = "      " + string.Join(" ", PadNames());
                _lstResult.Items.Add(header);
                for (int i = 0; i < _graph.VertexCount; i++)
                {
                    List<string> cells = new List<string>();
                    for (int j = 0; j < _graph.VertexCount; j++)
                    {
                        cells.Add(double.IsPositiveInfinity(d[i, j])
                            ? "    -"
                            : d[i, j].ToString("0.##", CultureInfo.InvariantCulture).PadLeft(5));
                    }
                    _lstResult.Items.Add("  " + _graph.Names[i].PadLeft(3) + "  " + string.Join(" ", cells));
                }
                _highlightPath = null;
                _hlFrom = -1;
                _hlTo = -1;
                _panel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string[] PadNames()
        {
            string[] r = new string[_graph.VertexCount];
            for (int i = 0; i < r.Length; i++) r[i] = _graph.Names[i].PadLeft(5);
            return r;
        }

        private void LoadFromFile()
        {
            using (OpenFileDialog dlg = new OpenFileDialog { Filter = "Текстовые файлы|*.txt|Все файлы|*.*" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    string[] lines = File.ReadAllLines(dlg.FileName);
                    if (lines.Length == 0) throw new FormatException("Файл пуст.");
                    int n = int.Parse(lines[0].Trim());
                    if (n < 1 || n > 12) throw new FormatException("Число вершин в файле должно быть от 1 до 12.");
                    _numN.Value = n;
                    BuildGrid(n);
                    for (int k = 1; k < lines.Length; k++)
                    {
                        string trimmed = lines[k].Trim();
                        if (trimmed.Length == 0) continue;
                        string[] parts = trimmed.Split(new[] { ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length < 3) throw new FormatException("Некорректная строка №" + (k + 1));
                        int i = Array.IndexOf(_graph.Names, parts[0].ToUpper());
                        int j = Array.IndexOf(_graph.Names, parts[1].ToUpper());
                        double w = double.Parse(parts[2].Replace(',', '.'), CultureInfo.InvariantCulture);
                        if (w < 0) throw new FormatException("Отрицательный вес в файле.");
                        if (i >= 0 && j >= 0) SetGridEdge(i, j, w);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private bool IsHighlightedEdge(int u, int v)
        {
            if (_highlightPath == null || _highlightPath.Count < 2) return false;
            for (int k = 0; k < _highlightPath.Count - 1; k++)
            {
                int a = _highlightPath[k];
                int b = _highlightPath[k + 1];
                if ((a == u && b == v) || (a == v && b == u)) return true;
            }
            return false;
        }

        /// <summary>Визуализация: вершины по окружности, рёбра — линии, кратчайший путь — красным.</summary>
        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            if (_graph == null) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int n = _graph.VertexCount;
            PointF center = new PointF(_panel.Width / 2f, _panel.Height / 2f);
            float radius = Math.Min(_panel.Width, _panel.Height) / 2f - 42;
            if (radius < 45) radius = 45;
            PointF[] pos = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                double ang = -Math.PI / 2 + 2 * Math.PI * i / n;
                pos[i] = new PointF(
                    center.X + (float)(radius * Math.Cos(ang)),
                    center.Y + (float)(radius * Math.Sin(ang)));
            }

            using (Pen edgePen = new Pen(Color.Gray, 1.5f))
            using (Pen hlPen = new Pen(Color.Red, 3.5f))
            using (Font font = new Font("Segoe UI", 9, FontStyle.Bold))
            using (Font weightFont = new Font("Segoe UI", 9))
            using (SolidBrush nodeBrush = new SolidBrush(Color.RoyalBlue))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = i + 1; j < n; j++)
                    {
                        if (!_graph.HasEdge(i, j)) continue;
                        bool hl = IsHighlightedEdge(i, j);
                        g.DrawLine(hl ? hlPen : edgePen, pos[i], pos[j]);
                        PointF mid = new PointF(
                            pos[i].X * 0.62f + pos[j].X * 0.38f,
                            pos[i].Y * 0.62f + pos[j].Y * 0.38f);
                        string w = _graph.Matrix[i, j].Value.ToString("0.##");
                        SizeF wsz = g.MeasureString(w, weightFont);
                        g.FillRectangle(Brushes.White, mid.X - wsz.Width / 2f - 2, mid.Y - wsz.Height / 2f, wsz.Width + 4, wsz.Height);
                        g.DrawString(w, weightFont, hl ? Brushes.Red : Brushes.Black, mid.X - wsz.Width / 2f, mid.Y - wsz.Height / 2f);
                    }
                }
                for (int i = 0; i < n; i++)
                {
                    RectangleF r = new RectangleF(pos[i].X - 16, pos[i].Y - 16, 32, 32);
                    Brush b = i == _hlFrom ? Brushes.SeaGreen : (i == _hlTo ? Brushes.DarkOrange : nodeBrush);
                    g.FillEllipse(b, r);
                    g.DrawEllipse(Pens.Black, r);
                    SizeF sz = g.MeasureString(_graph.Names[i], font);
                    g.DrawString(_graph.Names[i], font, textBrush, pos[i].X - sz.Width / 2f, pos[i].Y - sz.Height / 2f);
                }
            }
        }
    }
}
