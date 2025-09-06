-- Switch to your database
USE EmployeeComparisonDb;
GO

-- Drop if already exists (clean slate)
IF OBJECT_ID('EmployeesA', 'U') IS NOT NULL DROP TABLE EmployeesA;
IF OBJECT_ID('EmployeesB', 'U') IS NOT NULL DROP TABLE EmployeesB;
IF OBJECT_ID('EmployeeDifferences', 'U') IS NOT NULL DROP TABLE EmployeeDifferences;
GO

-- Table A
CREATE TABLE EmployeesA (
    EmployeeID INT PRIMARY KEY,
    Name NVARCHAR(100),
    Department NVARCHAR(50),
    Email NVARCHAR(100)
);

-- Table B
CREATE TABLE EmployeesB (
    EmployeeID INT PRIMARY KEY,
    Name NVARCHAR(100),
    Department NVARCHAR(50),
    Email NVARCHAR(100)
);

-- Table to store differences
CREATE TABLE EmployeeDifferences (
    EmployeeID INT,
    NameA NVARCHAR(100),
    NameB NVARCHAR(100),
    DeptA NVARCHAR(50),
    DeptB NVARCHAR(50),
    EmailA NVARCHAR(100),
    EmailB NVARCHAR(100),
    Status NVARCHAR(50)
);
GO

-- Insert sample data into EmployeesA
INSERT INTO EmployeesA (EmployeeID, Name, Department, Email) VALUES
(1, 'Alice', 'HR', 'alice@companya.com'),
(2, 'Bob', 'IT', 'bob@companya.com'),
(3, 'Charlie', 'Finance', 'charlie@companya.com'),
(4, 'David', 'IT', 'david@companya.com'),
(5, 'Eva', 'HR', 'eva@companya.com');

-- Insert sample data into EmployeesB
INSERT INTO EmployeesB (EmployeeID, Name, Department, Email) VALUES
(1, 'Alice', 'HR', 'alice@companyb.com'),     -- Email difference
(2, 'Bob', 'IT', 'bob@companya.com'),         -- Same
(3, 'Charlie', 'Finance', 'charlie@companyb.com'), -- Email difference
(4, 'Daniel', 'IT', 'daniel@companyb.com'),   -- Name + Email difference
(6, 'Frank', 'HR', 'frank@companyb.com');     -- Extra row
GO

-- Populate EmployeeDifferences
INSERT INTO EmployeeDifferences (EmployeeID, NameA, NameB, DeptA, DeptB, EmailA, EmailB, Status)
SELECT 
    ISNULL(A.EmployeeID, B.EmployeeID) AS EmployeeID,
    A.Name AS NameA,
    B.Name AS NameB,
    A.Department AS DeptA,
    B.Department AS DeptB,
    A.Email AS EmailA,
    B.Email AS EmailB,
    CASE
        WHEN A.EmployeeID IS NULL THEN 'Only in B'
        WHEN B.EmployeeID IS NULL THEN 'Only in A'
        WHEN (A.Name <> B.Name OR A.Department <> B.Department OR A.Email <> B.Email) THEN 'Mismatch'
        ELSE 'Match'
    END AS Status
FROM EmployeesA A
FULL OUTER JOIN EmployeesB B
    ON A.EmployeeID = B.EmployeeID
WHERE 
    A.EmployeeID IS NULL
    OR B.EmployeeID IS NULL
    OR A.Name <> B.Name
    OR A.Department <> B.Department
    OR A.Email <> B.Email;
GO
