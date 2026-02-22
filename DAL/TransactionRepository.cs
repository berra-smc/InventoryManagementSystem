using InventoryManagementSystem.Models;
using System.Data;
using System.Data.SqlClient;

namespace InventoryManagementSystem.DAL
{
    public class TransactionRepository
    {
        public void AddPurchase(Purchase purchase)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Purchases 
                                (ProductId, Quantity, PurchaseDate)
                                VALUES (@pid, @qty, @date)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@pid", purchase.ProductId);
                cmd.Parameters.AddWithValue("@qty", purchase.Quantity);
                cmd.Parameters.AddWithValue("@date", purchase.PurchaseDate);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void AddSale(Sale sale)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Sales 
                                (ProductId, Quantity, SaleDate)
                                VALUES (@pid, @qty, @date)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@pid", sale.ProductId);
                cmd.Parameters.AddWithValue("@qty", sale.Quantity);
                cmd.Parameters.AddWithValue("@date", sale.SaleDate);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public DataTable GetInventorySummaryReport()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"
        SELECT 
            p.ProductName,
            ISNULL(SUM(pr.Quantity), 0) AS TotalPurchased,
            ISNULL(SUM(s.Quantity), 0) AS TotalSold,
            (ISNULL(SUM(s.Quantity), 0) - ISNULL(SUM(pr.Quantity), 0)) * p.Price 
                AS TotalProfit
        FROM Products p
        LEFT JOIN Purchases pr ON p.ProductId = pr.ProductId
        LEFT JOIN Sales s ON p.ProductId = s.ProductId
        GROUP BY p.ProductName, p.Price
        ";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


    }
}
