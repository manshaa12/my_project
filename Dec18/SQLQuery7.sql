CREATE TABLE Product (
    ProdId INT IDENTITY (1,1) PRIMARY KEY,
    Name VARCHAR (50),
    Brand VARCHAR (50),
    ManuDate DATE,
    ExpDate DATE,
    Price DECIMAL (10,2)
);

INSERT INTO Product (Name, Brand, ManuDate,ExpDate, Price)
VALUES
('Laptop', 'Dell', '2023-01-10', '2028-01-10', 65000),
('Mobile', 'Samsung','2023-03-05', '2027-03-15',30000),
('Headphones', 'Sony', '2022-11-05', '2026-11-05',45000),
('Smart Watch', 'Apple', '2023-11-09', '2027-06-16',32000),
('Tablet', 'Lenovo', '2025-09-11', '2028-07-05', 25000),
('Camera', 'Canon', '2021-12-01', '2028-02-14', 55000),
('Keyboard', 'Logitech', '2023-02-14', '2028-02-01',2500),
('Mouse', 'HP', '2023-04-18', '2028-04-18', 1500),
('Monitor', 'LG', '2022-08-20', '2027-08-25', 18000),
('Speaker', 'JBL', '2023-05-30', '2027-05-30', 8000);

select * from product;

select * from product
where price > 2000;

UPDATE Product 
SET Price = 50000
WHERE ProdId = 2;


DELETE FROM Product
WHERE ProdId = 10;
