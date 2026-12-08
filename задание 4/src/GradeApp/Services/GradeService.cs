using System;
using System.Data;
using GradeApp.DAL;

namespace GradeApp.Services
{
    /// <summary>Модуль бизнес-логики: валидация операций над студентами и оценками.</summary>
    public class GradeService
    {
        private readonly IGradeRepository _repo;

        /// <summary>Создаёт сервис с указанным репозиторием данных.</summary>
        public GradeService(IGradeRepository repo)
        {
            if (repo == null) throw new ArgumentNullException("repo");
            _repo = repo;
        }

        /// <summary>Выполняет проверку входных данных и добавляет студента.</summary>
        public int CreateStudent(int groupId, string lastName, string firstName, DateTime birthDate)
        {
            ValidateStudent(lastName, firstName, birthDate);
            return _repo.AddStudent(groupId, lastName.Trim(), firstName.Trim(), birthDate.Date);
        }

        /// <summary>Выполняет проверку входных данных и обновляет карточку студента.</summary>
        public void EditStudent(int id, int groupId, string lastName, string firstName, DateTime birthDate)
        {
            ValidateStudent(lastName, firstName, birthDate);
            _repo.UpdateStudent(id, groupId, lastName.Trim(), firstName.Trim(), birthDate.Date);
        }

        /// <summary>Проверяет диапазон оценки (2..5) и выставляет её студенту.</summary>
        public void AssignGrade(int studentId, int subjectId, int grade)
        {
            if (grade < 2 || grade > 5)
                throw new ArgumentOutOfRangeException("grade", "Оценка должна быть в диапазоне от 2 до 5.");
            _repo.SetGrade(studentId, subjectId, grade);
        }

        /// <summary>Формирует текстовый отчёт по среднему баллу студентов.</summary>
        public string BuildAverageReport()
        {
            DataTable dt = _repo.GetAverageGrades();
            if (dt.Rows.Count == 0) return "Оценок пока нет.";
            System.Text.StringBuilder sb = new System.Text.StringBuilder("Средний балл студентов:\n\n");
            foreach (DataRow r in dt.Rows)
                sb.AppendLine(r["Student"] + ": " + Convert.ToDouble(r["AverageGrade"]).ToString("0.00"));
            return sb.ToString();
        }

        private static void ValidateStudent(string lastName, string firstName, DateTime birthDate)
        {
            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Фамилия и имя студента обязательны для заполнения.");
            if (birthDate <= new DateTime(1990, 1, 1))
                throw new ArgumentException("Дата рождения должна быть позже 01.01.1990.");
        }
    }
}
