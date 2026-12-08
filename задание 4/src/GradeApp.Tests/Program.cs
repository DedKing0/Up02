using System;
using System.Data;
using System.Data.SqlClient;
using GradeApp.DAL;
using GradeApp.Services;

namespace GradeApp.Tests
{
    static class Program
    {
        private static int _passed;
        private static int _failed;

        static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Тестирование: Тема 4 (Приложение «Учёт успеваемости») ===");

            Run("T4.1 Сквозной сценарий: вход -> добавление студента -> оценка -> замена -> средний балл", () =>
            {
                InMemoryRepository repo = new InMemoryRepository();
                GradeService service = new GradeService(repo);

                Tuple<string, string> auth = repo.Authenticate("admin", "admin123");
                AssertTrue(auth != null && auth.Item2 == "Администратор", "вход admin");

                int newId = service.CreateStudent(2, "Сидоров", "Дмитрий", new DateTime(2005, 5, 10));
                AssertTrue(newId > 0, "Id нового студента");

                service.AssignGrade(newId, 2, 4);
                service.AssignGrade(newId, 2, 5); // замена оценки, без дубликата

                DataTable grades = repo.GetGradesFull();
                int countForStudent = 0;
                int lastGrade = 0;
                foreach (DataRow r in grades.Rows)
                {
                    if (r["Student"].ToString() == "Сидоров Дмитрий")
                    {
                        countForStudent++;
                        lastGrade = Convert.ToInt32(r["GradeValue"]);
                    }
                }
                AssertEqual(1, countForStudent, "уникальность пары студент-предмет");
                AssertEqual(5, lastGrade, "обновлённая оценка");

                string report = service.BuildAverageReport();
                AssertTrue(report.Contains("Сидоров Дмитрий: 5"), "средний балл пересчитан");
            });

            Run("T4.2 Неверный пароль отклоняется", () =>
            {
                InMemoryRepository repo = new InMemoryRepository();
                if (repo.Authenticate("admin", "wrong") != null)
                    throw new Exception("Ожидался null");
            });

            Run("T4.3 Каскадное удаление студента удаляет его оценки", () =>
            {
                InMemoryRepository repo = new InMemoryRepository();
                int countBefore = repo.GetGradesFull().Rows.Count;
                repo.DeleteStudent(1); // у студента Id=1 было 2 оценки
                int countAfter = repo.GetGradesFull().Rows.Count;
                AssertEqual(countBefore - 2, countAfter, "оценки удалены каскадно");
            });

            Run("T4.4 Валидация оценки вне диапазона 2..5 отклоняется", () =>
            {
                GradeService service = new GradeService(new InMemoryRepository());
                AssertThrows<ArgumentOutOfRangeException>(() => service.AssignGrade(1, 1, 6));
                AssertThrows<ArgumentOutOfRangeException>(() => service.AssignGrade(1, 1, 1));
            });

            Run("T4.5 Пустые ФИО не проходят валидацию", () =>
            {
                GradeService service = new GradeService(new InMemoryRepository());
                AssertThrows<ArgumentException>(() => service.CreateStudent(1, "  ", "Иван", new DateTime(2005, 1, 1)));
            });

            Run("T4.6 Удаление несуществующего Id не вызывает исключение", () =>
            {
                InMemoryRepository repo = new InMemoryRepository();
                repo.DeleteStudent(99999);
            });

            Run("T4.7 Недоступный SQL Server корректно генерирует SqlException", () =>
            {
                Database db = new Database("Data Source=127.0.0.1,59999;Initial Catalog=StudentsDb;Integrated Security=True;Connect Timeout=1;");
                AssertThrows<SqlException>(() => db.Authenticate("admin", "admin123"));
            });

            Console.WriteLine("Итого: пройдено {0}, провалено {1}", _passed, _failed);
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try { test(); _passed++; Console.WriteLine("[PASS] " + name); }
            catch (Exception ex) { _failed++; Console.WriteLine("[FAIL] " + name + " -> " + ex.Message); }
        }

        private static void AssertTrue(bool cond, string msg) { if (!cond) throw new Exception("Ожидалось true: " + msg); }
        private static void AssertEqual<T>(T expected, T actual, string label)
        {
            if (!Equals(expected, actual))
                throw new Exception(string.Format("{0}: ожидалось '{1}', получено '{2}'", label, expected, actual));
        }

        private static void AssertThrows<TEx>(Action action) where TEx : Exception
        {
            try { action(); }
            catch (TEx) { return; }
            throw new Exception("Ожидалось исключение " + typeof(TEx).Name);
        }
    }
}
