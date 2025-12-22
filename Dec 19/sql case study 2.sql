CREATE DATABASE OrderDB;
GO
USE OrderDB;
GO

CREATE TABLE Customers (
  CustomerID INT PRIMARY KEY,
  CustomerName VARCHAR (50),
  City VARCHAR (50)
);


CREATE TABLE Orders (
OrderId INT PRIMARY KEY,
OrderAmount DECIMAL(10,2),
CustomerId INT NULL
);


ALTER TABLE Orders
ADD OrderStatus VARCHAR(20);


DROP TABLE Orders;

CREATE TABLE Orders (
OrderId INT IDENTITY (1000,1) PRIMARY KEY,
OrderAmount DECIMAL (12,2) NOT NULL,
Orderdate DATETIME DEFAULT GETDATE(),
OrderStatus VARCHAR (20),
CustomerId INT NULL
);


CREATE INDEX idx_customerid
ON Orders (CustomerId);

CREATE INDEX idx_orderamount
ON Orders(OrderAmount);


