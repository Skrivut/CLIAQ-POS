using System;
using System.Collections.Generic;
using EnterprisePOS.Data;
using EnterprisePOS.Domain;

namespace EnterprisePOS.Services
{
    public sealed class AuthService
    {
        private readonly UserRepository repo = new UserRepository();

        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;
            return repo.Login(username.Trim(), password);
        }
    }

    public sealed class InventoryService
    {
        private readonly ProductRepository repo = new ProductRepository();

        public List<Category> GetCategories() { return repo.GetCategories(); }
        public List<Product> Search(string query, bool lowStockOnly) { return repo.GetAll(query, lowStockOnly); }
        public List<InventoryLogEntry> GetLogs(int productId) { return repo.GetLogs(productId); }

        public int Save(Product p, int userId)
        {
            if (string.IsNullOrWhiteSpace(p.Sku) || string.IsNullOrWhiteSpace(p.Name))
                throw new ArgumentException("SKU and Product Name are required.");
            if (p.Price < 0 || p.Cost < 0)
                throw new ArgumentException("Price and Cost cannot be negative.");
            if (p.ReorderLevel < 0 || p.StockQty < 0)
                throw new ArgumentException("Stock and Reorder Level cannot be negative.");

            if (p.ProductId == 0)
                return repo.Insert(p, userId);

            repo.Update(p);
            return p.ProductId;
        }

        public void Delete(int productId) { repo.Delete(productId); }

        public int AdjustStock(int productId, int changeQty, string reason, int userId)
        {
            if (changeQty == 0)
                throw new ArgumentException("Adjustment quantity cannot be zero.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Please enter or select a reason.");
            return repo.AdjustStock(productId, changeQty, reason.Trim(), userId);
        }
    }

    public sealed class ReportingService
    {
        private readonly ReportRepository repo = new ReportRepository();
        public DashboardMetrics GetDashboard() { return repo.GetDashboard(); }
        public List<LowStockItem> GetLowStock() { return repo.GetLowStock(); }
    }
}
