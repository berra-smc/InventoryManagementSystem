using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using System;
using System.Data;
using System.Linq;

namespace InventoryManagementSystem.BLL
{
    public class TransactionManager
    {
        TransactionRepository repo = new TransactionRepository();
        ProductRepository productRepo = new ProductRepository();

        public void RecordPurchase(int productId, int quantity)
        {
            Purchase p = new Purchase
            {
                ProductId = productId,
                Quantity = quantity,
                PurchaseDate = DateTime.Now
            };

            repo.AddPurchase(p);

            // Increase stock
            var product = productRepo.GetAllProducts()
                                     .First(x => x.ProductId == productId);
            product.Quantity += quantity;
            productRepo.UpdateProduct(product);
        }

        public void RecordSale(int productId, int quantity)
        {
            var product = productRepo.GetAllProducts()
                                     .First(x => x.ProductId == productId);

            if (product.Quantity < quantity)
                throw new Exception("Not enough stock");

            Sale s = new Sale
            {
                ProductId = productId,
                Quantity = quantity,
                SaleDate = DateTime.Now
            };

            repo.AddSale(s);

            // Decrease stock
            product.Quantity -= quantity;
            productRepo.UpdateProduct(product);
        }


        public DataTable GetInventorySummaryReport()
        {
            return repo.GetInventorySummaryReport();
        }

    }
}
