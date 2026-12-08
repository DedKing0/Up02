using System;
using System.Collections.Generic;
using System.Data;
using GradeApp.DAL;

namespace GradeApp.Tests
{
    /// <summary>Учебный in-memory репозиторий для автономного тестирования бизнес-логики и сценариев.</summary>
    public class InMemoryRepository : IGradeRepository
    {
        private class StudentRow
        {
            public int Id;
            public int GroupId;
            public string LastName;
            public string FirstName;
            public DateTime BirthDate;
        }

        private class GradeRow
        {
            public int Id;
            public int StudentId;
            public int SubjectId;
            public int GradeValue;
            public DateTime GradeDate;
        }

        private readonly Dictionary<int, string> _groups = new Dictionary<int, string> { { 1, "ИС-41" }, { 2, "ИС-42" } };
        private readonly Dictionary<int, string> _subjects = new Dictionary<int, string> { { 1, "Программирование" }, { 2, "Базы данных" }, { 3, "Архитектура ЭВМ" } };
        private readonly List<StudentRow> _students = new List<StudentRow>();
        private readonly List<GradeRow> _grades = new List<GradeRow>();
        private int _nextStudentId = 1;
        private int _nextGradeId = 1;

        public InMemoryRepository()
        {
            AddStudent(1, "Иванов", "Пётр", new DateTime(2005, 3, 12));
            AddStudent(1, "Смирнова", "Анна", new DateTime(2005, 7, 1));
            AddStudent(2, "Кузнецов", "Илья", new DateTime(2004, 11, 23));
            AddStudent(2, "Орлова", "Мария", new DateTime(2005, 1, 15));
            SetGrade(1, 1, 5);
            SetGrade(1, 2, 4);
            SetGrade(2, 1, 4);
            SetGrade(3, 2, 3);
            SetGrade(4, 3, 5);
        }

        public Tuple<string, string> Authenticate(string login, string password)
        {
            if (login == "admin" && password == "admin123") return Tuple.Create("Администратор системы", "Администратор");
            if (login == "teacher" && password == "teach123") return Tuple.Create("Гоголев В. Э.", "Преподаватель");
            return null;
        }

        public DataTable GetGroups()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            foreach (KeyValuePair<int, string> g in _groups) dt.Rows.Add(g.Key, g.Value);
            return dt;
        }

        public DataTable GetStudents(int? groupId = null)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("LastName", typeof(string));
            dt.Columns.Add("FirstName", typeof(string));
            dt.Columns.Add("BirthDate", typeof(DateTime));
            dt.Columns.Add("GroupId", typeof(int));
            dt.Columns.Add("GroupName", typeof(string));
            foreach (StudentRow s in _students)
            {
                if (groupId.HasValue && s.GroupId != groupId.Value) continue;
                dt.Rows.Add(s.Id, s.LastName, s.FirstName, s.BirthDate, s.GroupId, _groups[s.GroupId]);
            }
            return dt;
        }

        public int AddStudent(int groupId, string lastName, string firstName, DateTime birthDate)
        {
            int id = _nextStudentId++;
            _students.Add(new StudentRow { Id = id, GroupId = groupId, LastName = lastName, FirstName = firstName, BirthDate = birthDate });
            return id;
        }

        public void UpdateStudent(int id, int groupId, string lastName, string firstName, DateTime birthDate)
        {
            foreach (StudentRow s in _students)
            {
                if (s.Id == id)
                {
                    s.GroupId = groupId;
                    s.LastName = lastName;
                    s.FirstName = firstName;
                    s.BirthDate = birthDate;
                }
            }
        }

        public void DeleteStudent(int id)
        {
            _students.RemoveAll(s => s.Id == id);
            _grades.RemoveAll(g => g.StudentId == id);
        }

        public DataTable GetGradesFull()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Student", typeof(string));
            dt.Columns.Add("GroupName", typeof(string));
            dt.Columns.Add("Subject", typeof(string));
            dt.Columns.Add("GradeValue", typeof(int));
            dt.Columns.Add("GradeDate", typeof(DateTime));
            foreach (GradeRow g in _grades)
            {
                StudentRow s = _students.Find(st => st.Id == g.StudentId);
                if (s == null) continue;
                dt.Rows.Add(g.Id, s.LastName + " " + s.FirstName, _groups[s.GroupId], _subjects[g.SubjectId], g.GradeValue, g.GradeDate);
            }
            return dt;
        }

        public void SetGrade(int studentId, int subjectId, int grade)
        {
            if (grade < 2 || grade > 5) throw new ArgumentOutOfRangeException("grade");
            GradeRow existing = _grades.Find(g => g.StudentId == studentId && g.SubjectId == subjectId);
            if (existing != null)
            {
                existing.GradeValue = grade;
                existing.GradeDate = DateTime.Today;
            }
            else
            {
                _grades.Add(new GradeRow { Id = _nextGradeId++, StudentId = studentId, SubjectId = subjectId, GradeValue = grade, GradeDate = DateTime.Today });
            }
        }

        public DataTable GetSubjects()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            foreach (KeyValuePair<int, string> s in _subjects) dt.Rows.Add(s.Key, s.Value);
            return dt;
        }

        public DataTable GetAverageGrades()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Student", typeof(string));
            dt.Columns.Add("AverageGrade", typeof(double));
            foreach (StudentRow s in _students)
            {
                List<GradeRow> mine = _grades.FindAll(g => g.StudentId == s.Id);
                if (mine.Count == 0) continue;
                double sum = 0;
                foreach (GradeRow g in mine) sum += g.GradeValue;
                dt.Rows.Add(s.LastName + " " + s.FirstName, sum / mine.Count);
            }
            return dt;
        }
    }
}
