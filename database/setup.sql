IF DB_ID('StudentDB') IS NULL CREATE DATABASE StudentDB;
GO
USE StudentDB;
GO
IF OBJECT_ID('dbo.Students','U') IS NULL
CREATE TABLE dbo.Students (
    Id    INT IDENTITY(1,1) PRIMARY KEY,
    Name  NVARCHAR(100) NOT NULL,
    Grade INT NOT NULL CHECK (Grade BETWEEN 0 AND 100)
);
GO
INSERT INTO dbo.Students (Name, Grade) VALUES ('Ana Cruz', 90), ('Ben Reyes', 85);