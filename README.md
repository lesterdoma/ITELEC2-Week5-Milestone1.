# Student Records System

Desktop app (C# WinForms) for managing student grades. Supports adding, viewing, updating and deleting student records, with input validation. Uses fictional sample data only.

## Prerequisites
- Windows with Visual Studio (WinForms workload)
- .NET 10 SDK
- SQL Server LocalDB (installed with Visual Studio under "Data storage and processing")

## Database setup
1. Open Visual Studio, then **View > SQL Server Object Explorer**.
2. Right-click `(localdb)\MSSQLLocalDB` and choose **New Query**.
3. Open `database/setup.sql`, copy its contents into the query window, and click **Execute**.
4. This creates the `StudentDB` database, the `Students` table, and two sample rows.

No password is needed. The connection uses Windows authentication, so no secrets are stored in this repository.

## Run the app
1. Open `StudentRecords.sln` in Visual Studio.
2. Press **F5**.
3. If you use a different server, edit the connection string in `App.config`.

## Features
- Add, view, update and delete students
- Validation: name cannot be blank, grade must be a whole number from 0 to 100
- Parameterized SQL (safe with apostrophes such as O'Brien)
- Friendly message when the database is unavailable

## Project structure
- `Student.cs` : the data class and validation rules
- `StudentRepository.cs` : all database access (SQL)
- `MainForm.cs` : the GUI
- `database/setup.sql` : database creation script

## Team
- John Lester Doma: GUI, database, testing