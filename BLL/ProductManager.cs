using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using System;
using System.Collections.Generic;

namespace InventoryManagementSystem.BLL
{
    public class ProductManager
    {
        private ProductRepository repo = new ProductRepository();

        public void AddProduct(Product product)
        {
            if (product.Quantity < 0)
                throw new Exception("Quantity cannot be negative");

            repo.AddProduct(product);
        }

        public void DeleteProduct(int productId)
        {
            repo.DeleteProduct(productId);
        }

        public void UpdateProduct(Product product)
        {
            if (product.Quantity < 0)
                throw new Exception("Quantity cannot be negative");

            repo.UpdateProduct(product);
        }



        public List<Product> GetProducts()
        {
            return repo.GetAllProducts();
        }

        public bool IsLowStock(Product product)
        {
            return product.Quantity < 5;
        }
    }
}
