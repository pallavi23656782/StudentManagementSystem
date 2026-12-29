# Student Management System

A Windows Forms desktop CRUD application built with C#, ADO.NET, and MySQL.

## Requirements

- Windows 10/11
- .NET 8 SDK
- MySQL Server 8.x
- MySQL Workbench to initialize the database

## Setup

1. Run `database.sql` in MySQL Workbench. It creates the `StudentManagement` database, relational tables, sample departments, and stored procedures.
2. Set the connection string environment variable `STUDENT_DB_CONNECTION`. Example for a local MySQL server:

   ```powershell
   $env:STUDENT_DB_CONNECTION = "Server=localhost;Port=3306;Database=StudentManagement;User ID=root;Password=YOUR_MYSQL_PASSWORD;"
   ```

   Replace `YOUR_MYSQL_PASSWORD` with the root password you set during MySQL setup. Keep the application and database connection string private.
3. Open `StudentManagementSystem.csproj` in Visual Studio 2022 and run, or from PowerShell in this folder:

   ```powershell
   dotnet restore
   dotnet run
   ```

## Features

- Add, update, search, and delete students
- Search by first name, last name, email, or department
- Email and required-field validation
- MySQL primary keys, foreign key, and unique email constraint
- Stored procedures with typed ADO.NET parameters

## Test cases

| Case | Action | Expected result |
|---|---|---|
| Add valid student | Enter required fields and select a department, then save | New student appears in the list |
| Missing name | Leave first or last name blank and save | Validation message; no database write |
| Invalid email | Enter malformed email and save | Validation message; no database write |
| Duplicate email | Save a second student with an existing email | SQL unique constraint rejects the duplicate |
| Search | Search a name, email, or department fragment | Matching rows are displayed |
| Update | Select a row, change a field, and save | Selected student record is updated |
| Delete | Select a row, choose Delete, and confirm | Record is removed from the list |
| Empty search | Clear search | All student records are displayed |
