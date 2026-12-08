using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using EquipmentReplacement.Core;

namespace EquipmentReplacement
{
    /// <summary>Главное окно: ввод исходных данных и вывод оптимального плана замен.</summary>
    public class MainForm : Form
    {
        private readonly TextBox _txtN = new TextBox { Left = 240, Top = 18, Width = 80, Text = "4" };
        private readonly TextBox _txtReplace = new TextBox { Left = 240, Top = 48, Width = 100, Text = "3500" };
        private readonly TextBox _txtInitial = new TextBox { Left = 240, Top = 78, Width = 80, Text = "0" };
        private readonly TextBox _txtRunning = new TextBox { Left = 240, Top = 108, Width = 320, Text = "1000;1500;2500;4000" };
        private readonly DataGridView _grid = new DataGridView
        {
            Left = 20,
            Top = 185,
            Width = 540,
            Height = 250,
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        private readonly Label _lblTotal = new Label
        {
            Left = 20,
            Top = 448,
            AutoSize = true,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.DarkBlue
        };

        /// <summary>Инициализирует форму ввода данных и таблицу результатов.</summary>
        public MainForm()
        {
            Text = "Задача о замене оборудования (ДП)";
            Size = new Size(595, 525);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Controls.Add(new Label { Text = "Срок планирования N (лет):", Left = 20, Top = 21, AutoSize = true });
            Controls.Add(new Label { Text = "Стоимость нового оборудования:", Left = 20, Top = 51, AutoSize = true });
            Controls.Add(new Label { Text = "Начальный возраст (лет):", Left = 20, Top = 81, AutoSize = true });
            Controls.Add(new Label { Text = "Затраты по возрастам (через ;):", Left = 20, Top = 111, AutoSize = true });
            Controls.AddRange(new Control[] { _txtN, _txtReplace, _txtInitial, _txtRunning });

            var btn = new Button { Text = "Рассчитать оптимальный план", Left = 20, Top = 145, Width = 260, Height = 30 };
            btn.Click += (s, e) => Calculate();

            var btnExample = new Button { Text = "Контрольный пример", Left = 295, Top = 145, Width = 160, Height = 30 };
            btnExample.Click += (s, e) =>
            {
                _txtN.Text = "4";
                _txtReplace.Text = "3500";
                _txtInitial.Text = "0";
                _txtRunning.Text = "1000;1500;2500;4000";
                Calculate();
            };

            Controls.Add(btn);
            Controls.Add(btnExample);
            Controls.Add(_grid);
            Controls.Add(_lblTotal);

            Calculate();
        }

        /// <summary>Выполняет валидацию ввода и отображает оптимальный план замен.</summary>
        public void Calculate()
        {
            try
            {
                int n = ParseInt(_txtN.Text, 1, 50);
                double replace = ParseDouble(_txtReplace.Text);
                int initial = ParseInt(_txtInitial.Text, 0, 100);
                string[] parts = _txtRunning.Text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0)
                    throw new FormatException("Таблица затрат на эксплуатацию не может быть пустой.");

                double[] running = parts
                    .Select(x => ParseDouble(x.Trim().Replace(',', '.')))
                    .ToArray();

                OptimizationResult result = EquipmentOptimizer.Solve(n, replace, running, initial);

                _grid.Columns.Clear();
                _grid.Rows.Clear();
                _grid.Columns.Add("c0", "Год");
                _grid.Columns.Add("c1", "Возраст");
                _grid.Columns.Add("c2", "Решение");
                _grid.Columns.Add("c3", "Затраты за год");
                _grid.Columns.Add("c4", "Накопл. итог");

                double cumulative = 0;
                for (int t = 0; t < n; t++)
                {
                    cumulative += result.YearCosts[t];
                    _grid.Rows.Add(
                        t + 1,
                        result.StartAges[t],
                        result.Keep[t] ? "Сохранить" : "Заменить",
                        result.YearCosts[t].ToString("N2"),
                        cumulative.ToString("N2"));
                }
                _lblTotal.Text = "Минимальные суммарные затраты: " + result.TotalCost.ToString("N2") + " руб.";
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int ParseInt(string s, int min, int max)
        {
            int v;
            if (!int.TryParse(s.Trim(), out v) || v < min || v > max)
                throw new FormatException(string.Format("Введите целое число от {0} до {1}.", min, max));
            return v;
        }

        private static double ParseDouble(string s)
        {
            double v;
            if (!double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v) || v < 0)
                throw new FormatException("Введите неотрицательное число.");
            return v;
        }
    }
}
