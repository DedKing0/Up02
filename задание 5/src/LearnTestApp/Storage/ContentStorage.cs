using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace LearnTestApp.Storage
{
    /// <summary>Учебная тема: название, теория и пример кода.</summary>
    public class Topic
    {
        public string Title { get; set; }
        public string Theory { get; set; }
        public string Example { get; set; }
    }

    /// <summary>Тестовый вопрос из банка вопросов.</summary>
    public class Question
    {
        public string Topic { get; set; }
        public string Text { get; set; }
        public List<string> Options { get; set; }
        /// <summary>Индексы правильных вариантов (для множественного выбора — несколько).</summary>
        public List<int> Correct { get; set; }
        public bool Multiple { get; set; }
    }

    /// <summary>Профиль пользователя системы.</summary>
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
    }

    /// <summary>Результат прохождения теста.</summary>
    public class TestResult
    {
        public string Login { get; set; }
        public string Topic { get; set; }
        public int Total { get; set; }
        public int CorrectCount { get; set; }
        public int SecondsSpent { get; set; }
        public DateTime FinishedAt { get; set; }
    }

    /// <summary>Модуль подсчёта баллов тестирования.</summary>
    public static class TestScorer
    {
        /// <summary>Подсчитывает количество полностью правильных ответов.</summary>
        public static int CountCorrect(IList<Question> questions, IList<HashSet<int>> answers)
        {
            if (questions == null || answers == null) return 0;
            int correct = 0;
            int count = Math.Min(questions.Count, answers.Count);
            for (int i = 0; i < count; i++)
            {
                HashSet<int> expected = new HashSet<int>(questions[i].Correct ?? new List<int>());
                if (answers[i] != null && answers[i].SetEquals(expected))
                    correct++;
            }
            return correct;
        }
    }

    /// <summary>Модуль хранения контента: профили пользователей, темы, банк вопросов, результаты (JSON-файлы).</summary>
    public class ContentStorage
    {
        private readonly string _dir;

        /// <summary>Создаёт хранилище в каталоге %APPDATA%\LearnTestApp.</summary>
        public ContentStorage()
            : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LearnTestApp"))
        {
        }

        /// <summary>Создаёт хранилище в указанном каталоге (удобно для тестирования).</summary>
        public ContentStorage(string directory)
        {
            _dir = directory;
        }

        private string PathOf(string file) { return Path.Combine(_dir, file); }

        private T Load<T>(string file) where T : new()
        {
            string path = PathOf(file);
            if (!File.Exists(path)) return new T();
            JavaScriptSerializer ser = new JavaScriptSerializer();
            T res = ser.Deserialize<T>(File.ReadAllText(path, Encoding.UTF8));
            return res == null ? new T() : res;
        }

        private void Save<T>(string file, T obj)
        {
            Directory.CreateDirectory(_dir);
            JavaScriptSerializer ser = new JavaScriptSerializer();
            File.WriteAllText(PathOf(file), ser.Serialize(obj), Encoding.UTF8);
        }

        public List<User> LoadUsers() { return Load<List<User>>("users.json"); }
        public void SaveUsers(List<User> users) { Save("users.json", users); }

        /// <summary>Регистрирует нового пользователя. Возвращает false, если логин уже занят.</summary>
        public bool RegisterUser(string login, string password, string fullName, out string error)
        {
            string cleanLogin = (login ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(cleanLogin) || string.IsNullOrWhiteSpace(password))
            {
                error = "Заполните логин и пароль.";
                return false;
            }
            List<User> users = LoadUsers();
            if (users.Any(u => u.Login == cleanLogin))
            {
                error = "Такой логин уже существует.";
                return false;
            }
            users.Add(new User
            {
                Login = cleanLogin,
                Password = password,
                FullName = string.IsNullOrWhiteSpace(fullName) ? cleanLogin : fullName.Trim()
            });
            SaveUsers(users);
            error = null;
            return true;
        }

        /// <summary>Проверяет логин и пароль пользователя.</summary>
        public User Authenticate(string login, string password)
        {
            string cleanLogin = (login ?? string.Empty).Trim();
            return LoadUsers().FirstOrDefault(u => u.Login == cleanLogin && u.Password == password);
        }

        public List<Topic> LoadTopics()
        {
            List<Topic> topics = Load<List<Topic>>("topics.json");
            if (topics.Count == 0 && !File.Exists(PathOf("topics.json")))
            {
                topics = DefaultTopics();
                Save("topics.json", topics);
            }
            return topics;
        }

        public List<Question> LoadQuestions()
        {
            List<Question> q = Load<List<Question>>("questions.json");
            if (q.Count == 0 && !File.Exists(PathOf("questions.json")))
            {
                q = DefaultQuestions();
                Save("questions.json", q);
            }
            return q;
        }

        public void SaveQuestions(List<Question> questions)
        {
            Save("questions.json", questions);
        }

        /// <summary>Возвращает вопросы по теме, а при их отсутствии — вопросы общего банка (Topic == null).</summary>
        public List<Question> GetQuestionsForTopic(string topic)
        {
            List<Question> all = LoadQuestions();
            List<Question> byTopic = all.FindAll(q => q.Topic == topic);
            if (byTopic.Count > 0) return byTopic;
            return all.FindAll(q => string.IsNullOrEmpty(q.Topic));
        }

        public List<TestResult> LoadResults() { return Load<List<TestResult>>("results.json"); }

        public void AddResult(TestResult r)
        {
            List<TestResult> all = LoadResults();
            all.Add(r);
            Save("results.json", all);
        }

        /// <summary>Статистика: число попыток, средний балл в процентах, лучший результат.</summary>
        public string Statistics(string login)
        {
            List<TestResult> mine = LoadResults().FindAll(r => r.Login == login);
            if (mine.Count == 0) return "Попыток тестирования пока не было.";
            double avg = 0;
            int best = 0;
            foreach (TestResult r in mine)
            {
                avg += 100.0 * r.CorrectCount / Math.Max(1, r.Total);
                best = Math.Max(best, r.CorrectCount);
            }
            return string.Format("Попыток: {0}\nСредний результат: {1:0.0}%\nЛучший результат: {2} правильных ответов",
                mine.Count, avg / mine.Count, best);
        }

        private static List<Topic> DefaultTopics()
        {
            return new List<Topic>
            {
                new Topic
                {
                    Title = "Основы C#",
                    Theory =
                        "C# — объектно-ориентированный язык программирования для платформы .NET.\r\n" +
                        "Основные значимые типы: int, double, bool, char, decimal.\r\n" +
                        "Ссылочные типы: string, object, классы и массивы.\r\n" +
                        "Циклы: for, while, do-while (проверяет условие после выполнения тела), foreach.",
                    Example =
                        "int sum = 0;\r\n" +
                        "for (int i = 1; i <= 10; i++)\r\n" +
                        "    sum += i;\r\n" +
                        "// sum = 55"
                },
                new Topic
                {
                    Title = "Массивы и коллекции",
                    Theory =
                        "Массив — набор элементов одного типа фиксированной длины: int[] a = new int[10];.\r\n" +
                        "List<T> — динамический список с методами Add, Remove, Contains и свойством Count.\r\n" +
                        "Dictionary<TKey, TValue> хранит пары ключ–значение с быстрым поиском по ключу.",
                    Example =
                        "var list = new List<string>();\r\n" +
                        "list.Add(\"Иванов\");\r\n" +
                        "list.Add(\"Смирнова\");\r\n" +
                        "list.Sort();"
                },
                new Topic
                {
                    Title = "Базы данных",
                    Theory =
                        "Реляционная БД хранит данные в таблицах со строками и столбцами.\r\n" +
                        "Первичный ключ (PRIMARY KEY) гарантирует уникальность каждой записи.\r\n" +
                        "Внешний ключ (FOREIGN KEY) задаёт ссылочную целостность между таблицами.\r\n" +
                        "Основные команды SQL: SELECT, INSERT, UPDATE, DELETE.",
                    Example =
                        "SELECT s.LastName, g.GradeValue\r\n" +
                        "FROM Students s\r\n" +
                        "JOIN Grades g ON s.Id = g.StudentId\r\n" +
                        "WHERE g.GradeValue >= 4;"
                }
            };
        }

        private static List<Question> DefaultQuestions()
        {
            return new List<Question>
            {
                new Question
                {
                    Topic = "Основы C#",
                    Text = "Какой цикл проверяет условие ПОСЛЕ выполнения тела?",
                    Options = new List<string> { "for", "while", "do-while", "foreach" },
                    Correct = new List<int> { 2 },
                    Multiple = false
                },
                new Question
                {
                    Topic = "Основы C#",
                    Text = "Какие типы являются значимыми в C#?",
                    Options = new List<string> { "int", "string", "bool", "object" },
                    Correct = new List<int> { 0, 2 },
                    Multiple = true
                },
                new Question
                {
                    Topic = "Массивы и коллекции",
                    Text = "Что вернёт list.Count у пустого списка?",
                    Options = new List<string> { "0", "1", "-1", "Исключение" },
                    Correct = new List<int> { 0 },
                    Multiple = false
                },
                new Question
                {
                    Topic = "Массивы и коллекции",
                    Text = "Какой метод добавляет элемент в конец List<T>?",
                    Options = new List<string> { "Insert", "Add", "Append", "Push" },
                    Correct = new List<int> { 1 },
                    Multiple = false
                },
                new Question
                {
                    Topic = "Базы данных",
                    Text = "Какая команда SQL выбирает данные?",
                    Options = new List<string> { "SELECT", "UPDATE", "DROP", "GRANT" },
                    Correct = new List<int> { 0 },
                    Multiple = false
                },
                new Question
                {
                    Topic = "Базы данных",
                    Text = "Что гарантирует первичный ключ?",
                    Options = new List<string> { "Сортировку строк", "Уникальность записи", "Шифрование", "Индекс только для чтения" },
                    Correct = new List<int> { 1 },
                    Multiple = false
                }
            };
        }
    }
}
