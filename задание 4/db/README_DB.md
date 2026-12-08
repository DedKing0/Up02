# Инструкция по развёртыванию БД и запуску приложения «Учёт успеваемости» (Тема 4)

## 1. Развёртывание базы данных в Microsoft SQL Server
1. Откройте **SQL Server Management Studio (SSMS)** и подключитесь к локальному серверу (например, `.\SQLEXPRESS` или `(localdb)\MSSQLLocalDB`).
2. Откройте скрипт [`01_create_database.sql`](./01_create_database.sql).
3. Выполните скрипт (`F5`). Будут созданы база данных `StudentsDb`, таблицы `Users`, `Groups`, `Students`, `Subjects`, `Grades`, представление `vwGradesFull` и стартовые тестовые данные.

## 2. Настройка строки подключения
В файле [`../src/GradeApp/App.config`](../src/GradeApp/App.config) при необходимости замените `Data Source=.\SQLEXPRESS` на имя вашего экземпляра SQL Server.

## 3. Сборка и запуск приложения
1. Откройте решение [`../src/GradeApp.sln`](../src/GradeApp.sln) в Visual Studio 2019+ (или соберите через `MSBuild`).
2. Запустите проект `GradeApp`.
3. Тестовые учётные записи:
   - Администратор (полный CRUD по студентам и оценкам): `admin` / `admin123`
   - Преподаватель (просмотр списка студентов и работа с оценками): `teacher` / `teach123`
