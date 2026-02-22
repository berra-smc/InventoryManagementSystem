using InventoryManagementSystem.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace InventoryManagementSystem.DAL
{
    public class ProductRepository
    {
        public void AddProduct(Product product)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Products VALUES (@name,@qty,@price,@supplier)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", product.ProductName);
                cmd.Parameters.AddWithValue("@qty", product.Quantity);
                cmd.Parameters.AddWithValue("@price", product.Price);
                cmd.Parameters.AddWithValue("@supplier", product.SupplierId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int productId)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = "DELETE FROM Products WHERE ProductId = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", productId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProduct(Product product)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Products
                         SET ProductName = @name,
                             Quantity = @qty,
                             Price = @price
                         WHERE ProductId = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", product.ProductName);
                cmd.Parameters.AddWithValue("@qty", product.Quantity);
                cmd.Parameters.AddWithValue("@price", product.Price);
                cmd.Parameters.AddWithValue("@id", product.ProductId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Products";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductId = (int)reader["ProductId"],
                        ProductName = reader["ProductName"].ToString(),
                        Quantity = (int)reader["Quantity"],
                        Price = (decimal)reader["Price"],
                        SupplierId = (int)reader["SupplierId"]
                    });
                }
            }
            return products;
        }
    }

}


