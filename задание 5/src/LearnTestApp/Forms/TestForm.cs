using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using LearnTestApp.Storage;

namespace LearnTestApp.Forms
{
    /// <summary>Экран тестирования: вопросы из банка, таймер, одиночный и множественный выбор, подведение итога.</summary>
    public class TestForm : Form
    {
        private readonly ContentStorage _storage;
        private readonly string _login;
        private readonly string _topic;
        private readonly List<Question> _questions;
        private readonly List<HashSet<int>> _answers = new List<HashSet<int>>();
        private int _index = -1;
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
        private readonly Timer _timer = new Timer();
        private readonly Label _lblQ;
        private readonly Label _lblTimer;
        private readonly FlowLayoutPanel _optionsPanel;
        private readonly Button _btnNext;

        /// <summary>Инициализирует окно тестирования по выбранной теме.</summary>
        public TestForm(ContentStorage storage, string login, string topic, List<Question> questions)
        {
            if (questions == null || questions.Count == 0)
                throw new ArgumentException("Список вопросов не может быть пустым.", "questions");

            _storage = storage;
            _login = login;
            _topic = topic;
            _questions = questions;

            Text = "Тестирование: " + topic;
            Size = new Size(640, 440);
            StartPosition = FormStartPosition.CenterParent;

            _lblTimer = new Label { Left = 20, Top = 14, AutoSize = true, Font = new Font("Consolas", 11, FontStyle.Bold), ForeColor = Color.DarkBlue };
            _lblQ = new Label { Left = 20, Top = 48, Width = 580, Height = 58, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            _optionsPanel = new FlowLayoutPanel { Left = 20, Top = 112, Width = 580, Height = 215, FlowDirection = FlowDirection.TopDown, AutoScroll = true };
            _btnNext = new Button { Text = "Далее", Left = 20, Top = 345, Width = 580, Height = 38 };
            _btnNext.Click += (s, e) => NextQuestion();

            Controls.AddRange(new Control[] { _lblTimer, _lblQ, _optionsPanel, _btnNext });

            _timer.Interval = 1000;
            _timer.Tick += (s, e) => UpdateTimerLabel();
            _timer.Start();
            FormClosed += (s, e) => { _timer.Stop(); _stopwatch.Stop(); };

            NextQuestion();
            UpdateTimerLabel();
        }

        private void UpdateTimerLabel()
        {
            _lblTimer.Text = string.Format("Время: {0:mm\\:ss}   Вопрос {1} из {2}",
                _stopwatch.Elapsed, Math.Min(_index + 1, _questions.Count), _questions.Count);
        }

        private void NextQuestion()
        {
            if (_index >= 0 && !CollectAnswer()) return;

            _index++;
            if (_index >= _questions.Count) { Finish(); return; }

            Question q = _questions[_index];
            _lblQ.Text = (q.Multiple ? "[несколько ответов] " : "") + q.Text;
            _optionsPanel.Controls.Clear();
            for (int i = 0; i < q.Options.Count; i++)
            {
                Control box = q.Multiple
                    ? (Control)new CheckBox { Text = q.Options[i], AutoSize = true, Font = new Font("Segoe UI", 10), Margin = new Padding(4) }
                    : new RadioButton { Text = q.Options[i], AutoSize = true, Font = new Font("Segoe UI", 10), Margin = new Padding(4) };
                box.Tag = i;
                _optionsPanel.Controls.Add(box);
            }
            _btnNext.Text = _index == _questions.Count - 1 ? "Завершить тест" : "Далее";
            UpdateTimerLabel();
        }

        private bool CollectAnswer()
        {
            HashSet<int> selected = new HashSet<int>();
            foreach (Control c in _optionsPanel.Controls)
            {
                bool on = c is CheckBox ? ((CheckBox)c).Checked : ((RadioButton)c).Checked;
                if (on) selected.Add((int)c.Tag);
            }
            if (selected.Count == 0)
            {
                if (MessageBox.Show("Не выбран ни один вариант. Ответить пустым?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return false;
            }
            _answers.Add(selected);
            return true;
        }

        private void Finish()
        {
            _timer.Stop();
            _stopwatch.Stop();
            int correct = TestScorer.CountCorrect(_questions, _answers);

            _storage.AddResult(new TestResult
            {
                Login = _login,
                Topic = _topic,
                Total = _questions.Count,
                CorrectCount = correct,
                SecondsSpent = (int)_stopwatch.Elapsed.TotalSeconds,
                FinishedAt = DateTime.Now
            });

            double pct = 100.0 * correct / Math.Max(1, _questions.Count);
            MessageBox.Show(string.Format("Тест завершён!\nПравильных ответов: {0} из {1}\nРезультат: {2:0.0}%\nВремя: {3:mm\\:ss}",
                correct, _questions.Count, pct, _stopwatch.Elapsed),
                "Итог", MessageBoxButtons.OK, pct >= 60 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            Close();
        }
    }
}
