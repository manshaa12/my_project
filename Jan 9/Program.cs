using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString =
            "Server=localhost;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

        SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        SqlCommand cmd = new SqlCommand("SELECT * FROM Students", con);
        SqlDataReader dr = cmd.ExecuteReader();

        Console.WriteLine("Student Details:");
        Console.WriteLine("----------------");

        while (dr.Read())
        {
            Console.WriteLine(
                dr["StudentID"] + "  " +
                dr["StudentName"] + "  " +
                dr["Age"] + "  " +
                dr["Course"]
            );
        }

        con.Close();
    }
}
