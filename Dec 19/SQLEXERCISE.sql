CREATE TABLE Customers (
     CustomerId INT PRIMARY KEY,
     CustomerName VARCHAR (50),
     City VARCHAR (50)
);

CREATE TABLE Orders (
        OrderId INT PRIMARY KEY,
        OrderAmount DECIMAL (10,2),
        CustomerId INT NULL
);


INSERT INTO Customers VALUES
(1, 'Amit', 'Hyderabad'),
(2, 'Neha', 'Bangalore'),
(3, 'Rahul', 'Delhi'),
(4, 'Priya', 'Mumbai') ;


INSERT INTO Orders VALUES
(1001, 5000, 1),
(1002, 12000, 1),
(1003, 700, 2),
(1004, 9000, NULL),
(1005, 15000, 99);


SELECT * FROM Customers;


INSERT INTO Customers VALUES 
(5, 'Suresh', 'Chennai');

UPDATE Customers
SET City = 'Pune'
WHERE CustomerName = 'Priya';

DELETE FROM Customers
WHERE CustomerName = 'Rahul';

SELECT * FROM Customers
WHERE City = 'Banglore';


SELECT C.CustomerName, O.OrderAmount
FROM Customers C
INNER JOIN Orders O
ON C.CustomerId = O.CustomerId;

SELECT C.CustomerName, O.OrderAmount
FROM Customers C
LEFT JOIN Orders O
ON C.CustomerId = O.OrderId;

SELECT C.CustomerName, O.OrderAmount
FROM Customers C
RIGHT JOIN Orders O
ON C.CustomerId = O.OrderId;


SELECT C.CustomerName, O.OrderAmount
FROM Customers C
LEFT JOIN Orders O
ON C.CustomerId = O.OrderId
WHERE O.CustomerId IS NULL;

