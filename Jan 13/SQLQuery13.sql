CREATE TABLE Employees(
 EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
 Name NVARCHAR(100),
 Email NVARCHAR(100),
 Phone NVARCHAR(15),
 Department NVARCHAR(20),
 Salary DECIMAL(10,2),
 JoiningDate DATE,
 IsActive BIT
 );

 CREATE TABLE Orders (
 OrderId INT IDENTITY(1,1) PRIMARY KEY,
 CustomerName NVARCHAR(100),
 ProductName NVARCHAR(100),
 Quantity INT,
 TotalAmount DECIMAL (10,2),
 OrderDate DATETIME);