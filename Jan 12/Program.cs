//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString =
            "Server=localhost;Database=ShopDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";
    
        

        static void Main()
        {
            InsertProduct();
            UpdateProduct();
            DeleteProduct();

            Console.WriteLine("Operations completed.");
            Console.ReadLine();
        }
        //1.Insert data

        static void InsertProduct()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "INSERT INTO Products (Name, Price, Quantity) VALUES ('Pen', 10, 100)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                Console.WriteLine("Inserted successfully.");
            }
        }

        //2.Update data

        static void UpdateProduct()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "UPDATE Products SET Price = 15, Quantity = 120 WHERE ProductID = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                Console.WriteLine(" Updated successfully.");
            }
        }

        //3.Delete data
        static void DeleteProduct()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "DELETE FROM Products WHERE ProductId = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                Console.WriteLine("Deleted successfully.");
            }

        }
        

    }



