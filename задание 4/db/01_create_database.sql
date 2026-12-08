-- =============================================================
-- Тема 4. База данных "Учёт успеваемости" (Microsoft SQL Server)
-- Запускать в SQL Server Management Studio последовательно.
-- =============================================================
IF DB_ID('StudentsDb') IS NULL
    CREATE DATABASE StudentsDb;
GO
USE StudentsDb;
GO

IF OBJECT_ID('dbo.vwGradesFull', 'V') IS NOT NULL DROP VIEW dbo.vwGradesFull;
IF OBJECT_ID('dbo.Grades', 'U') IS NOT NULL DROP TABLE dbo.Grades;
IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL DROP TABLE dbo.Students;
IF OBJECT_ID('dbo.Subjects', 'U') IS NOT NULL DROP TABLE dbo.Subjects;
IF OBJECT_ID('dbo.Groups', 'U') IS NOT NULL DROP TABLE dbo.Groups;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Login       NVARCHAR(50) NOT NULL UNIQUE,
    Password    NVARCHAR(100) NOT NULL,
    FullName    NVARCHAR(100) NOT NULL,
    Role        NVARCHAR(20) NOT NULL CHECK (Role IN (N'Администратор', N'Преподаватель'))
);
GO

CREATE TABLE dbo.Groups (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(20) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Students (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    GroupId     INT NOT NULL FOREIGN KEY REFERENCES dbo.Groups(Id),
    LastName    NVARCHAR(50) NOT NULL,
    FirstName   NVARCHAR(50) NOT NULL,
    BirthDate   DATE NOT NULL CHECK (BirthDate > '1990-01-01')
);
GO

CREATE TABLE dbo.Subjects (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Grades (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    StudentId   INT NOT NULL FOREIGN KEY REFERENCES dbo.Students(Id) ON DELETE CASCADE,
    SubjectId   INT NOT NULL FOREIGN KEY REFERENCES dbo.Subjects(Id),
    GradeValue  INT NOT NULL CHECK (GradeValue BETWEEN 2 AND 5),
    GradeDate   DATE NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT UQ_Student_Subject UNIQUE (StudentId, SubjectId)
);
GO

-- Тестовые данные
INSERT INTO dbo.Users (Login, Password, FullName, Role) VALUES
    (N'admin',   N'admin123', N'Администратор системы', N'Администратор'),
    (N'teacher', N'teach123', N'Гоголев В. Э.',         N'Преподаватель');

INSERT INTO dbo.Groups (Name) VALUES (N'ИС-41'), (N'ИС-42');

INSERT INTO dbo.Students (GroupId, LastName, FirstName, BirthDate) VALUES
    (1, N'Иванов',   N'Пётр',  '2005-03-12'),
    (1, N'Смирнова', N'Анна',  '2005-07-01'),
    (2, N'Кузнецов', N'Илья',  '2004-11-23'),
    (2, N'Орлова',   N'Мария', '2005-01-15');

INSERT INTO dbo.Subjects (Name) VALUES
    (N'Программирование'), (N'Базы данных'), (N'Архитектура ЭВМ');

INSERT INTO dbo.Grades (StudentId, SubjectId, GradeValue, GradeDate) VALUES
    (1, 1, 5, '2026-10-10'), (1, 2, 4, '2026-10-12'), (2, 1, 4, '2026-10-10'),
    (3, 2, 3, '2026-10-11'), (4, 3, 5, '2026-10-13');
GO

CREATE VIEW dbo.vwGradesFull AS
SELECT g.Id,
       s.LastName + N' ' + s.FirstName AS Student,
       gr.Name AS GroupName,
       sub.Name AS Subject,
       g.GradeValue,
       g.GradeDate
FROM dbo.Grades g
JOIN dbo.Students s ON s.Id = g.StudentId
JOIN dbo.Groups gr  ON gr.Id = s.GroupId
JOIN dbo.Subjects sub ON sub.Id = g.SubjectId;
GO
PRINT N'База данных StudentsDb создана и заполнена.';
