using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LearnTestApp.Storage;

namespace LearnTestApp.Forms
{
    /// <summary>Главный экран: выбор темы для обучения, запуск теста, статистика.</summary>
    public class MainForm : Form
    {
        private readonly ContentStorage _storage;
        private readonly string _login;
        private readonly string _fullName;
        private readonly ListBox _lstTopics = new ListBox { Left = 20, Top = 40, Width = 340, Height = 260, Font = new System.Drawing.Font("Segoe UI", 11) };

        /// <summary>Инициализирует главное окно со стандартным хранилищем.</summary>
        public MainForm(string login, string fullName) : this(login, fullName, new ContentStorage()) { }

        /// <summary>Инициализирует главное окно с указанным хранилищем.</summary>
        public MainForm(string login, string fullName, ContentStorage storage)
        {
            _login = login;
            _fullName = fullName;
            _storage = storage;

            Text = "Обучающее приложение — " + fullName;
            Size = new System.Drawing.Size(740, 380);
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Темы курса:", Left = 20, Top = 14, AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold) });
            Controls.Add(_lstTopics);

            Button btnLearn = new Button { Text = "Изучить тему", Left = 400, Top = 45, Width = 290, Height = 42 };
            btnLearn.Click += (s, e) =>
            {
                if (_lstTopics.SelectedIndex < 0) { MessageBox.Show("Выберите тему."); return; }
                new LearnForm(_storage, _storage.LoadTopics()[_lstTopics.SelectedIndex]).ShowDialog();
            };

            Button btnTest = new Button { Text = "Пройти тест по теме", Left = 400, Top = 100, Width = 290, Height = 42 };
            btnTest.Click += (s, e) =>
            {
                if (_lstTopics.SelectedIndex < 0) { MessageBox.Show("Выберите тему."); return; }
                string topicTitle = _storage.LoadTopics()[_lstTopics.SelectedIndex].Title;
                List<Question> questions = _storage.GetQuestionsForTopic(topicTitle);
                if (questions.Count == 0)
                {
                    MessageBox.Show("Банк вопросов пуст. Тестирование невозможно.", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                new TestForm(_storage, _login, topicTitle, questions).ShowDialog();
            };

            Button btnStat = new Button { Text = "Моя статистика", Left = 400, Top = 155, Width = 290, Height = 42 };
            btnStat.Click += (s, e) => MessageBox.Show(_storage.Statistics(_login), "Статистика");

            Button btnAll = new Button { Text = "Все результаты", Left = 400, Top = 210, Width = 290, Height = 42 };
            btnAll.Click += (s, e) =>
            {
                List<string> rows = _storage.LoadResults()
                    .OrderByDescending(r => r.FinishedAt).Take(20)
                    .Select(r => string.Format("{0:dd.MM HH:mm} | {1} | {2} | {3}/{4} | {5} c",
                        r.FinishedAt, r.Login, r.Topic, r.CorrectCount, r.Total, r.SecondsSpent))
                    .ToList();
                MessageBox.Show(rows.Count == 0 ? "Пока нет результатов" : string.Join("\n", rows), "Последние результаты");
            };

            Controls.AddRange(new Control[] { btnLearn, btnTest, btnStat, btnAll });
            LoadTopicsToList();
        }

        /// <summary>Загружает список тем в ListBox и выделяет первую.</summary>
        public void LoadTopicsToList()
        {
            _lstTopics.Items.Clear();
            List<Topic> topics = _storage.LoadTopics();
            foreach (Topic t in topics) _lstTopics.Items.Add(t.Title);
            if (_lstTopics.Items.Count > 0) _lstTopics.SelectedIndex = 0;
        }
    }
}
