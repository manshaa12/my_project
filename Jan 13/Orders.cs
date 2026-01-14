// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
using Microsoft.Data.SqlClient;

class Orders
{
    static string connectionString =
        "Server=localhost;Database=ShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

    static void Main()
    {
        InsertOrderAndGetId();
        DeleteOrderAndGetCount(1);
        UpdateOrderAndGetCount(2);
        GetTotalOrders();
        GetMaxTotalAmount();

        Console.ReadLine();
    }

    //INSERT ORDER & RETURN ORDERID
    static void InsertOrderAndGetId()
    {
        

        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = @"
        INSERT INTO Orders (CustomerName, ProductName, Quantity, TotalAmount, OrderDate)
        VALUES ('Ravi', 'Laptop', 2, 120000, GETDATE());
        SELECT SCOPE_IDENTITY();";

        SqlCommand cmd = new SqlCommand(query, con);
        int orderId = Convert.ToInt32(cmd.ExecuteScalar());

        Console.WriteLine("New OrderId: " + orderId);
    }

    //DELETE ORDER & RETURN ROW COUNT
    static void DeleteOrderAndGetCount(int orderId)
    {
        

        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = @"
        DELETE FROM Orders WHERE OrderId = @OrderId;
        SELECT @@ROWCOUNT;";

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@OrderId", orderId);

        int rowsDeleted = Convert.ToInt32(cmd.ExecuteScalar());
        Console.WriteLine("Rows deleted: " + rowsDeleted);
    }

    //UPDATE ORDER & RETURN ROW COUNT
    static void UpdateOrderAndGetCount(int orderId)
    {
        

        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = @"
        UPDATE Orders
        SET Quantity = 5, TotalAmount = 250000
        WHERE OrderId = @OrderId;
        SELECT @@ROWCOUNT;";

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@OrderId", orderId);

        int rowsUpdated = Convert.ToInt32(cmd.ExecuteScalar());
        Console.WriteLine("Rows updated: " + rowsUpdated);
    }

    //COUNT TOTAL ORDERS
    static void GetTotalOrders()
    {
        

        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = "SELECT COUNT(*) FROM Orders";
        SqlCommand cmd = new SqlCommand(query, con);

        int totalOrders = Convert.ToInt32(cmd.ExecuteScalar());
        Console.WriteLine("Total Orders: " + totalOrders);
    }

    //MAX TOTAL AMOUNT
    static void GetMaxTotalAmount()
    {
        

        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        string query = "SELECT MAX(TotalAmount) FROM Orders";
        SqlCommand cmd = new SqlCommand(query, con);

        decimal maxAmount = Convert.ToDecimal(cmd.ExecuteScalar());
        Console.WriteLine("Highest Order Amount: " + maxAmount);
    }
}


