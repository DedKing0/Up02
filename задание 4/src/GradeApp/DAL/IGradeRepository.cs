using System;
using System.Data;

namespace GradeApp.DAL
{
    /// <summary>Контракт слоя доступа к данным учёта успеваемости.</summary>
    public interface IGradeRepository
    {
        Tuple<string, string> Authenticate(string login, string password);
        DataTable GetGroups();
        DataTable GetStudents(int? groupId = null);
        int AddStudent(int groupId, string lastName, string firstName, DateTime birthDate);
        void UpdateStudent(int id, int groupId, string lastName, string firstName, DateTime birthDate);
        void DeleteStudent(int id);
        DataTable GetGradesFull();
        void SetGrade(int studentId, int subjectId, int grade);
        DataTable GetSubjects();
        DataTable GetAverageGrades();
    }
}
