using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace GradeApp.DAL
{
    /// <summary>Модуль доступа к данным (DAL): подключение к БД SQL Server и параметризованные запросы CRUD.</summary>
    public class Database : IGradeRepository
    {
        private readonly string _connectionString;

        /// <summary>Инициализирует DAL со строкой подключения из App.config.</summary>
        public Database()
        {
            ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["StudentsDb"];
            _connectionString = cs != null
                ? cs.ConnectionString
                : @"Data Source=.\SQLEXPRESS;Initial Catalog=StudentsDb;Integrated Security=True;";
        }

        /// <summary>Инициализирует DAL с явно заданной строкой подключения.</summary>
        public Database(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Строка подключения не может быть пустой.");
            _connectionString = connectionString;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>Аутентификация пользователя по логину и паролю.</summary>
        public Tuple<string, string> Authenticate(string login, string password)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT FullName, Role FROM dbo.Users WHERE Login = @login AND Password = @pass", conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", password);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            return Tuple.Create(r.GetString(0), r.GetString(1));
                    }
                }
            }
            return null;
        }

        /// <summary>Возвращает список учебных групп.</summary>
        public DataTable GetGroups()
        {
            return ExecuteTable("SELECT Id, Name FROM dbo.Groups ORDER BY Name");
        }

        /// <summary>Возвращает список студентов (опционально с фильтром по группе).</summary>
        public DataTable GetStudents(int? groupId = null)
        {
            string sql = @"SELECT s.Id, s.LastName, s.FirstName, s.BirthDate,
                                  s.GroupId, gr.Name AS GroupName
                           FROM dbo.Students s JOIN dbo.Groups gr ON gr.Id = s.GroupId";
            if (groupId.HasValue) sql += " WHERE s.GroupId = @gid";
            sql += " ORDER BY s.LastName";
            if (groupId.HasValue)
                return ExecuteTable(sql, c => c.Parameters.AddWithValue("@gid", groupId.Value));
            return ExecuteTable(sql);
        }

        /// <summary>Добавляет студента и возвращает его идентификатор (INSERT).</summary>
        public int AddStudent(int groupId, string lastName, string firstName, DateTime birthDate)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO dbo.Students (GroupId, LastName, FirstName, BirthDate)
                      VALUES (@g, @ln, @fn, @bd); SELECT SCOPE_IDENTITY();", conn))
                {
                    cmd.Parameters.AddWithValue("@g", groupId);
                    cmd.Parameters.AddWithValue("@ln", lastName);
                    cmd.Parameters.AddWithValue("@fn", firstName);
                    cmd.Parameters.AddWithValue("@bd", birthDate);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>Обновляет данные студента (UPDATE).</summary>
        public void UpdateStudent(int id, int groupId, string lastName, string firstName, DateTime birthDate)
        {
            ExecuteNonQuery(@"UPDATE dbo.Students
                              SET GroupId = @g, LastName = @ln, FirstName = @fn, BirthDate = @bd
                              WHERE Id = @id",
                c =>
                {
                    c.Parameters.AddWithValue("@g", groupId);
                    c.Parameters.AddWithValue("@ln", lastName);
                    c.Parameters.AddWithValue("@fn", firstName);
                    c.Parameters.AddWithValue("@bd", birthDate);
                    c.Parameters.AddWithValue("@id", id);
                });
        }

        /// <summary>Удаляет студента (DELETE); оценки удаляются каскадно.</summary>
        public void DeleteStudent(int id)
        {
            ExecuteNonQuery("DELETE FROM dbo.Students WHERE Id = @id",
                c => c.Parameters.AddWithValue("@id", id));
        }

        /// <summary>Возвращает журнал оценок из представления vwGradesFull.</summary>
        public DataTable GetGradesFull()
        {
            return ExecuteTable("SELECT Id, Student, GroupName, Subject, GradeValue, GradeDate FROM dbo.vwGradesFull ORDER BY Student");
        }

        /// <summary>Ставит оценку (вставка или замена существующей по паре студент-предмет).</summary>
        public void SetGrade(int studentId, int subjectId, int grade)
        {
            ExecuteNonQuery(@"IF EXISTS (SELECT 1 FROM dbo.Grades WHERE StudentId = @s AND SubjectId = @sub)
                                 UPDATE dbo.Grades SET GradeValue = @v, GradeDate = GETDATE()
                                 WHERE StudentId = @s AND SubjectId = @sub
                             ELSE
                                 INSERT INTO dbo.Grades (StudentId, SubjectId, GradeValue) VALUES (@s, @sub, @v)",
                c =>
                {
                    c.Parameters.AddWithValue("@s", studentId);
                    c.Parameters.AddWithValue("@sub", subjectId);
                    c.Parameters.AddWithValue("@v", grade);
                });
        }

        /// <summary>Возвращает справочник предметов.</summary>
        public DataTable GetSubjects()
        {
            return ExecuteTable("SELECT Id, Name FROM dbo.Subjects ORDER BY Name");
        }

        /// <summary>Рассчитывает средний балл каждого студента.</summary>
        public DataTable GetAverageGrades()
        {
            return ExecuteTable(@"SELECT s.LastName + ' ' + s.FirstName AS Student,
                                         AVG(CAST(g.GradeValue AS FLOAT)) AS AverageGrade
                                  FROM dbo.Students s JOIN dbo.Grades g ON g.StudentId = s.Id
                                  GROUP BY s.LastName, s.FirstName ORDER BY 1");
        }

        private DataTable ExecuteTable(string sql, Action<SqlCommand> setup = null)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (setup != null) setup(cmd);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        private void ExecuteNonQuery(string sql, Action<SqlCommand> setup = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (setup != null) setup(cmd);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
