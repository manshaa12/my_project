//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
using System.Data;
using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString =
            "Server=localhost;Database=ShopDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";
    
        

    //    static void Main()
    //    {
    //        InsertProduct();
    //        UpdateProduct();
    //        DeleteProduct();

    //        Console.WriteLine("Operations completed.");
    //        Console.ReadLine();
    //    }
    //    //1.Insert data

    //    static void InsertProduct()
    //    {
    //        using (SqlConnection con = new SqlConnection(connectionString))
    //        {
    //            con.Open();

    //            string query = "INSERT INTO Products (Name, Price, Quantity) VALUES ('Headphone', 2500, 15)";
    //            SqlCommand cmd = new SqlCommand(query, con);
    //            cmd.ExecuteNonQuery();
    //            Console.WriteLine("Inserted successfully.");
    //        }
    //    }

    ////2.Update data

    //static void UpdateProduct()
    //{
    //    using (SqlConnection con = new SqlConnection(connectionString))
    //    {
    //        con.Open();

    //        string query = "UPDATE Products SET Price = 15, Quantity = 120 WHERE ProductID = 1";
    //        SqlCommand cmd = new SqlCommand(query, con);
    //        cmd.ExecuteNonQuery();

    //        Console.WriteLine(" Updated successfully.");
    //    }
    //}

    ////3.Delete data
    //static void DeleteProduct()
    //{
    //    using (SqlConnection con = new SqlConnection(connectionString))
    //    {
    //        con.Open();
    //        string query = "DELETE FROM Products WHERE ProductId = 1";

    //        SqlCommand cmd = new SqlCommand(query, con);
    //        cmd.ExecuteNonQuery();

    //        Console.WriteLine("Deleted successfully.");
    //    }

    //}
    static void Main()
    {
        using (SqlConnection con  = new SqlConnection(connectionString))
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Products", con);

            da.InsertCommand = new SqlCommand(
                @"INSERT INTO Products(Name, Price, Quantity) VALUES(@Name, @Price, @Quantity)", con);

            da.InsertCommand.Parameters.Add("@Name", SqlDbType.NVarChar, 100, "Name");
            da.InsertCommand.Parameters.Add("@Price", SqlDbType.Decimal, 0, "Price");
            da.InsertCommand.Parameters.Add("@Quantity", SqlDbType.Int, 0, "Quantity");

            da.UpdateCommand = new SqlCommand(
                @"UPDATE Products  
                 SET Proce = @Price, Quamtity = @Quantity
                 WHERE ProductId=@ProductId", con);

            da.UpdateCommand.Parameters.Add("@Price", SqlDbType.Decimal, 0, "Price");
            da.UpdateCommand.Parameters.Add("@Quantity", SqlDbType.Int, 0, "Quantity");
            da.UpdateCommand.Parameters.Add("@ProductId", SqlDbType.Int, 0, "ProductId");

            da.DeleteCommand = new SqlCommand(
                "DELETE FROM Prodcuts WHERE ProductId=@ProductId", con);

            da.DeleteCommand.Parameters.Add("@ProductId", SqlDbType.Int, 0, "ProductId");
            //DataTable dt = new DataTable();
            //da.Fill(dt);

            //DataRow row = dt.NewRow();
            //row["Name"] = "Speaker";
            //row["Price"] = 4500;
            //row["Quantity"] = 10;
            //dt.Rows.Add(row);

            DataTable dt = new DataTable();
            da.Fill(dt);

            //update first row as example
            //dt.Rows[0]["Price"] = 9999;
            //dt.Rows[0]["Quantity"] = 50;


            //da.Update(dt);
            //Console.WriteLine("Products Table:");
            //Console.WriteLine("Record Updated Successfully");

            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"{row["ProductId"]} {row["Name"]}  {row["Price"]}  {row["Quantity"]}");
            //}
        }
        Console.WriteLine();
    }


}



