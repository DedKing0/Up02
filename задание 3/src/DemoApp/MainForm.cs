using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MyComponents.Controls;
using MyComponents.Formatting;
using MyComponents.Logging;

namespace DemoApp
{
    /// <summary>Демонстрационное приложение-«полигон»: использует каждый компонент библиотеки MyComponents.</summary>
    public class MainForm : Form
    {
        private readonly LabeledTextBox _txtName;
        private readonly LabeledTextBox _txtCount;
        private readonly SimpleBarChart _chart;
        private readonly ListBox _lstLog;
        private readonly Action<string> _logHandler;

        /// <summary>Инициализирует демонстрационное окно компонентов.</summary>
        public MainForm()
        {
            Version ver = typeof(SimpleBarChart).Assembly.GetName().Version;
            Text = "Демонстрация библиотеки MyComponents v" + ver;
            Size = new Size(760, 560);
            StartPosition = FormStartPosition.CenterScreen;

            _txtName = new LabeledTextBox { Caption = "Название товара:", Left = 20, Top = 20, Width = 420 };
            _txtName.ValidationRule = LabeledTextBox.RequiredRule();

            _txtCount = new LabeledTextBox { Caption = "Количество (1-1000):", Left = 20, Top = 56, Width = 420 };
            _txtCount.ValidationRule = LabeledTextBox.IntRule(1, 1000);

            Label lblVer = new Label
            {
                Text = "Сборка MyComponents: v" + ver,
                Left = 470,
                Top = 26,
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            Button btnAdd = new Button { Text = "Добавить на диаграмму", Left = 20, Top = 100, Width = 200, Height = 28 };
            btnAdd.Click += (s, e) => AddToChart();

            Button btnConfirm = new Button { Text = "Очистить (ConfirmHelper)", Left = 235, Top = 100, Width = 205, Height = 28 };
            btnConfirm.Click += (s, e) =>
            {
                bool ok = ConfirmHelper.Ask("Очистить диаграмму?");
                Logger.Info("Диалог подтверждения: ответ " + (ok ? "Да" : "Нет"));
                if (ok) _chart.SetData(new KeyValuePair<string, double>[0]);
            };

            Button btnMoney = new Button { Text = "Тест Formatter", Left = 455, Top = 100, Width = 160, Height = 28 };
            btnMoney.Click += (s, e) =>
            {
                MessageBox.Show("Деньги: " + Formatter.Money(1234.5m) + Environment.NewLine +
                                "Проценты: " + Formatter.Percent(0.25) + Environment.NewLine +
                                "Дата: " + Formatter.Date(DateTime.Today), "Formatter");
                Logger.Info("Демонстрация Formatter выполнена");
            };

            _chart = new SimpleBarChart { Left = 20, Top = 142, Width = 700, Height = 235 };
            _lstLog = new ListBox { Left = 20, Top = 390, Width = 700, Height = 115, Font = new Font("Consolas", 9) };

            Controls.AddRange(new Control[] { _txtName, _txtCount, lblVer, btnAdd, btnConfirm, btnMoney, _chart, _lstLog });

            _logHandler = line =>
            {
                if (!IsDisposed)
                    _lstLog.Items.Add(line);
            };
            Logger.LogWritten += _logHandler;
            FormClosed += (s, e) =>
            {
                Logger.Info("Приложение закрыто");
                Logger.LogWritten -= _logHandler;
            };

            Logger.Info("Приложение запущено (MyComponents v" + ver + ")");
            LoadDemoData();
        }

        /// <summary>Заполняет демонстрационные данные на форме для начального просмотра.</summary>
        public void LoadDemoData()
        {
            _chart.SetData(new[]
            {
                new KeyValuePair<string, double>("Мониторы", 12),
                new KeyValuePair<string, double>("Клавиатуры", 28),
                new KeyValuePair<string, double>("Мыши", 45),
                new KeyValuePair<string, double>("Ноутбуки", 8)
            });
            _txtName.Text = "Принтеры";
            _txtCount.Text = "15";
            _txtName.ValidateInput();
            _txtCount.ValidateInput();
            Logger.Info("Загружены стартовые данные диаграммы");
        }

        private void AddToChart()
        {
            bool ok1 = _txtName.ValidateInput();
            bool ok2 = _txtCount.ValidateInput();
            if (!ok1 || !ok2)
            {
                Logger.Warn("Ввод не прошёл валидацию");
                return;
            }
            List<KeyValuePair<string, double>> data = new List<KeyValuePair<string, double>>(_chart.Items);
            data.Add(new KeyValuePair<string, double>(
                Formatter.Truncate(_txtName.Text.Trim(), 12), int.Parse(_txtCount.Text.Trim())));
            _chart.SetData(data);
            Logger.Info("Добавлена запись: " + _txtName.Text + " = " + _txtCount.Text);
        }
    }
}
