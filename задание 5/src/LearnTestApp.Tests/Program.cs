using System;
using System.Collections.Generic;
using System.IO;
using LearnTestApp.Storage;

namespace LearnTestApp.Tests
{
    static class Program
    {
        private static int _passed;
        private static int _failed;

        static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Тестирование: Тема 5 (Обучающее и контролирующее приложение) ===");

            string tempDir = Path.Combine(Path.GetTempPath(), "LearnTestApp_Tests_" + Guid.NewGuid().ToString("N"));
            try
            {
                ContentStorage storage = new ContentStorage(tempDir);

                Run("T5.1 Стартовые темы (3) и вопросы (6) загружаются корректно", () =>
                {
                    AssertEqual(3, storage.LoadTopics().Count, "Topics.Count");
                    AssertEqual(6, storage.LoadQuestions().Count, "Questions.Count");
                });

                Run("T5.2 Контрольный пример 1 («Основы C#»): 2 из 2 = 100%", () =>
                {
                    List<Question> qs = storage.GetQuestionsForTopic("Основы C#");
                    List<HashSet<int>> ans = new List<HashSet<int>>
                    {
                        new HashSet<int> { 2 },
                        new HashSet<int> { 0, 2 }
                    };
                    AssertEqual(2, TestScorer.CountCorrect(qs, ans), "CorrectCount");
                });

                Run("T5.3 Контрольный пример 2 («Базы данных»): 1 из 2 = 50%", () =>
                {
                    List<Question> qs = storage.GetQuestionsForTopic("Базы данных");
                    List<HashSet<int>> ans = new List<HashSet<int>>
                    {
                        new HashSet<int> { 0 },
                        new HashSet<int> { 0 }
                    };
                    AssertEqual(1, TestScorer.CountCorrect(qs, ans), "CorrectCount");
                });

                Run("T5.4 Частичный множественный выбор не засчитывается", () =>
                {
                    List<Question> qs = storage.GetQuestionsForTopic("Основы C#");
                    List<HashSet<int>> ans = new List<HashSet<int>>
                    {
                        new HashSet<int> { 0 },
                        new HashSet<int> { 0 } // выбран только 1 из 2 верных вариантов
                    };
                    AssertEqual(0, TestScorer.CountCorrect(qs, ans), "CorrectCount");
                });

                Run("T5.5 Профили: регистрация, дубликат, неверный пароль, статистика", () =>
                {
                    string err;
                    AssertTrue(storage.RegisterUser("laptev", "1234", "Лаптев И. Д.", out err), "первая регистрация");
                    AssertFalse(storage.RegisterUser("laptev", "1234", "Другой", out err), "дубликат отклонён");
                    AssertTrue(storage.Authenticate("laptev", "1234") != null, "успешный вход");
                    AssertTrue(storage.Authenticate("laptev", "wrong") == null, "неверный пароль отклонён");
                    AssertEqual("Попыток тестирования пока не было.", storage.Statistics("laptev"), "статистика без попыток");

                    storage.AddResult(new TestResult { Login = "laptev", Topic = "Основы C#", Total = 2, CorrectCount = 2, SecondsSpent = 12, FinishedAt = DateTime.Now });
                    string stat = storage.Statistics("laptev");
                    AssertTrue(stat.Contains("Попыток: 1") && stat.Contains("100,0%"), "обновлённая статистика");
                });

                Run("T5.6 Граничный случай: пустой банк вопросов обрабатывается без падения", () =>
                {
                    string emptyDir = Path.Combine(tempDir, "empty");
                    ContentStorage emptyStorage = new ContentStorage(emptyDir);
                    emptyStorage.SaveQuestions(new List<Question>());
                    List<Question> qs = emptyStorage.GetQuestionsForTopic("Основы C#");
                    AssertEqual(0, qs.Count, "EmptyQuestions");
                });
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }

            Console.WriteLine("Итого: пройдено {0}, провалено {1}", _passed, _failed);
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try { test(); _passed++; Console.WriteLine("[PASS] " + name); }
            catch (Exception ex) { _failed++; Console.WriteLine("[FAIL] " + name + " -> " + ex.Message); }
        }

        private static void AssertTrue(bool cond, string msg) { if (!cond) throw new Exception("Ожидалось true: " + msg); }
        private static void AssertFalse(bool cond, string msg) { if (cond) throw new Exception("Ожидалось false: " + msg); }
        private static void AssertEqual<T>(T expected, T actual, string label)
        {
            if (!Equals(expected, actual))
                throw new Exception(string.Format("{0}: ожидалось '{1}', получено '{2}'", label, expected, actual));
        }
    }
}
