using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MyComponents.Controls
{
    /// <summary>Элемент управления: столбчатая диаграмма с подписями категорий и значениями.</summary>
    public class SimpleBarChart : Control
    {
        private readonly List<KeyValuePair<string, double>> _items = new List<KeyValuePair<string, double>>();
        private Color _barColor = Color.SteelBlue;

        /// <summary>Пары "подпись — значение".</summary>
        public List<KeyValuePair<string, double>> Items
        {
            get { return _items; }
        }

        /// <summary>Цвет столбцов.</summary>
        public Color BarColor
        {
            get { return _barColor; }
            set { _barColor = value; Invalidate(); }
        }

        /// <summary>Инициализирует элемент управления SimpleBarChart.</summary>
        public SimpleBarChart()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        /// <summary>Задаёт данные диаграммы и перерисовывает элемент.</summary>
        public void SetData(IEnumerable<KeyValuePair<string, double>> items)
        {
            _items.Clear();
            if (items != null)
            {
                List<KeyValuePair<string, double>> copy = new List<KeyValuePair<string, double>>(items);
                _items.AddRange(copy);
            }
            Invalidate();
        }

        /// <summary>Отрисовывает оси и столбцы диаграммы.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            g.DrawRectangle(Pens.Silver, 0, 0, Width - 1, Height - 1);
            if (_items.Count == 0)
            {
                g.DrawString("Нет данных", Font, Brushes.Gray, 10, 10);
                return;
            }

            int n = _items.Count;
            int left = 42;
            int bottom = Height - 26;
            int usableHeight = Math.Max(20, bottom - 22);
            int w = Math.Max(20, (Width - left - 12) / n);
            double max = 0;
            foreach (KeyValuePair<string, double> it in _items)
                max = Math.Max(max, it.Value);
            if (max <= 0) max = 1;

            using (Pen axisPen = new Pen(Color.Gray))
            using (SolidBrush barBrush = new SolidBrush(_barColor))
            {
                g.DrawLine(axisPen, left, 10, left, bottom);
                g.DrawLine(axisPen, left, bottom, Width - 8, bottom);
                int i = 0;
                foreach (KeyValuePair<string, double> it in _items)
                {
                    int h = (int)(usableHeight * Math.Max(0, it.Value) / max);
                    int x = left + i * w + 6;
                    int barW = Math.Max(10, w - 12);
                    g.FillRectangle(barBrush, x, bottom - h, barW, h);
                    g.DrawRectangle(Pens.Black, x, bottom - h, barW, h);
                    g.DrawString(it.Key, Font, Brushes.Black, x, bottom + 3);
                    g.DrawString(it.Value.ToString("0.##"), Font, Brushes.Black, x, bottom - h - 16);
                    i++;
                }
            }
        }
    }
}
