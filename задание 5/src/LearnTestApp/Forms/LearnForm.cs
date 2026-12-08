using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LearnTestApp.Storage;

namespace LearnTestApp.Forms
{
    /// <summary>Экран обучения: теория и пример по выбранной теме, навигация по темам.</summary>
    public class LearnForm : Form
    {
        private readonly ContentStorage _storage;
        private Topic _current;

        /// <summary>Инициализирует экран изучения выбранной темы.</summary>
        public LearnForm(ContentStorage storage, Topic topic)
        {
            _storage = storage;
            _current = topic;
            Text = "Обучение — " + topic.Title;
            Size = new System.Drawing.Size(650, 470);
            StartPosition = FormStartPosition.CenterParent;

            Label lblTitle = new Label { Text = topic.Title, Left = 20, Top = 14, AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold) };
            TextBox txtTheory = new TextBox { Left = 20, Top = 50, Width = 590, Height = 175, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new System.Drawing.Font("Segoe UI", 10), BackColor = System.Drawing.Color.White };
            Label lblEx = new Label { Text = "Пример кода:", Left = 20, Top = 235, AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold) };
            TextBox txtExample = new TextBox { Left = 20, Top = 258, Width = 590, Height = 115, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, Font = new System.Drawing.Font("Consolas", 10), BackColor = System.Drawing.Color.AliceBlue };

            Button btnPrev = new Button { Text = "< Предыдущая", Left = 20, Top = 385, Width = 140, Height = 30 };
            Button btnNext = new Button { Text = "Следующая >", Left = 470, Top = 385, Width = 140, Height = 30 };
            btnPrev.Click += (s, e) => MoveTopic(-1, lblTitle, txtTheory, txtExample);
            btnNext.Click += (s, e) => MoveTopic(1, lblTitle, txtTheory, txtExample);

            lblTitle.Text = _current.Title;
            txtTheory.Text = _current.Theory;
            txtExample.Text = _current.Example;

            Controls.AddRange(new Control[] { lblTitle, txtTheory, lblEx, txtExample, btnPrev, btnNext });
        }

        private void MoveTopic(int delta, Label lblTitle, TextBox txtTheory, TextBox txtExample)
        {
            List<Topic> topics = _storage.LoadTopics();
            if (topics.Count == 0) return;
            int idx = topics.FindIndex(t => t.Title == _current.Title);
            if (idx < 0) idx = 0;
            idx = (idx + delta + topics.Count) % topics.Count;
            _current = topics[idx];
            Text = "Обучение — " + _current.Title;
            lblTitle.Text = _current.Title;
            txtTheory.Text = _current.Theory;
            txtExample.Text = _current.Example;
        }
    }
}
