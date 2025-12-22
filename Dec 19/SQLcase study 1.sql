CREATE DATABASE EmpMgmtDB
GO
USE EmpMgmtDB;
GO


CREATE TABLE Departments (
DeptId INT PRIMARY KEY,
DeptName VARCHAR (50) NOT NULL
);

CREATE TABLE Employees (
EmpId INT IDENTITY (1,1) PRIMARY KEY,
Ename VARCHAR (50)   NOT NULL,
Email VARCHAR (100) ,
Salary DECIMAL (10,2)  NOT NULL,
JoinDate DATE,
DeptId INT,
);

ALTER TABLE Employees
ADD Status VARCHAR (20);

ALTER TABLE Employees
ALTER COLUMN Ename VARCHAR (100);

ALTER TABLE Employees
DROP COLUMN Email;

DROP TABLE Departments


CREATE INDEX idx_ename
ON Employees (Ename);

CREATE INDEX idx_deptid
ON Employees(DeptId);

SELECT Ename, Salary
FROM Employees
WHERE DeptId = 2;
