-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ExcelUploadDB')
BEGIN
    CREATE DATABASE ExcelUploadDB;
END
GO

-- Use the database
USE ExcelUploadDB;
GO

-- Create Employees Table
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Employees')
BEGIN
    CREATE TABLE Employees (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        Salary DECIMAL(18, 2) NOT NULL
    );
    
    PRINT 'Employees table created successfully';
END
ELSE
BEGIN
    PRINT 'Employees table already exists';
END
GO

-- Insert Test Data (Optional)
INSERT INTO Employees (Name, Email, Salary) VALUES 
('John Doe', 'john@example.com', 50000),
('Jane Smith', 'jane@example.com', 60000),
('Bob Johnson', 'bob@example.com', 55000);

PRINT 'Test data inserted successfully';
GO

-- Verify the data
SELECT * FROM Employees;
GO
