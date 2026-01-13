CREATE  DATABASE StudentDB;
USE StudentDB;

CREATE TABLE Students(
StudentID INT PRIMARY KEY IDENTITY(1,1),
StudentName VARCHAR(50),
Age INT,
Course VARCHAR(50)
);

INSERT INTO Students (StudentName,Age,Course)
VALUES ('Rahul', 20, 'CSE'),
        ('Anita', 21,'ECE'),
        ('Suman', 22, 'IT');