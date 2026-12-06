using System;

namespace EnterprisePOS.Domain
{
    public enum UserRole { Admin = 1, Manager = 2, Cashier = 3 }

    public sealed class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
    }

    public sealed class Product
    {
        public int ProductId { get; set; }
        public string Sku { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQty { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class DashboardMetrics
    {
        public decimal TodaySales { get; set; }
        public int TodayOrders { get; set; }
        public int LowStockCount { get; set; }
        public int ActiveProducts { get; set; }
    }

    public sealed class LowStockItem
    {
        public int ProductId { get; set; }
        public string Sku { get; set; }
        public string Name { get; set; }
        public int StockQty { get; set; }
        public int ReorderLevel { get; set; }
    }

    public sealed class InventoryLogEntry
    {
        public int LogId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ChangeQty { get; set; }
        public string Reason { get; set; }
        public string Username { get; set; }
    }
}
