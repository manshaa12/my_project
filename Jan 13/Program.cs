// See https://aka.ms/new-console-template for more information
using System;
using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString = "Server=localhost;Database=SHopDB;Trusted_Connection=True;TrustServerCertificate=True;";
    static void Main()
    {
        InsertEmployee();
        GetAllEmployees();
        GetEmployeeById(1);
        UpdateEmployee(1);
        DeleteEmployee(1);
        GetEmployeeCount();

        Console.ReadLine();
    }
    //INSERT
    static void InsertEmployee()
    {
        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = @"INSERT INTO dbo.Employees
                        (Name, Email, Phone, Department, Salary, JoiningDate, IsActive)
                        VALUES
                        ('Amit', 'amit@gmail.com', '9876543210', 'IT', 50000, '2024-01-10', 1)";

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.ExecuteNonQuery();

       

    }

    //  READ (SELECT ALL)
    static void GetAllEmployees()
    {
        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = "SELECT * FROM dbo.Employees";
        SqlCommand cmd = new SqlCommand(query, con);
        SqlDataReader dr = cmd.ExecuteReader();

        Console.WriteLine("\nAll Employees:");
        while (dr.Read())
        {
            Console.WriteLine(
                dr["EmployeeId"] + " | " +
                dr["Name"] + " | " +
                dr["Department"] + " | " +
                dr["Salary"]
            );
        }
        dr.Close();
    }

    //  READ (SELECT BY ID)
    static void GetEmployeeById(int id)
    {
        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = "SELECT * FROM dbo.Employees WHERE EmployeeId = " + id;
        SqlCommand cmd = new SqlCommand(query, con);
        SqlDataReader dr = cmd.ExecuteReader();

        Console.WriteLine("\nEmployee By ID:");
        if (dr.Read())
        {
            Console.WriteLine(
                dr["EmployeeId"] + " | " +
                dr["Name"] + " | " +
                dr["Department"] + " | " +
                dr["Salary"]
            );
        }
        dr.Close();
    }

    //UPDATE
    static void UpdateEmployee(int id)
    {
        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = @"UPDATE dbo.Employees
                         SET Department = 'HR', Salary = 60000
                         WHERE EmployeeId = " + id;

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.ExecuteNonQuery();

        Console.WriteLine("Employee updated.");
    }

    //DELETE
    static void DeleteEmployee(int id)
    {
        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = "DELETE FROM dbo.Employees WHERE EmployeeId = " + id;
        SqlCommand cmd = new SqlCommand(query, con);
        cmd.ExecuteNonQuery();

        Console.WriteLine("Employee deleted.");
    }

    static void GetEmployeeCount()
    {
        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();
        string query = "SELECT COUNT(*) FROM dbo.Employees";
        SqlCommand cmd = new SqlCommand(query, con);

        int count = (int)cmd.ExecuteScalar();
        Console.WriteLine("Total EMployees:" + count);
    }
}


