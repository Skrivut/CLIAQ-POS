using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EnterprisePOS.Domain;

namespace EnterprisePOS.Data
{
    public sealed class UserRepository
    {
        public User Login(string username, string password)
        {
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("dbo.usp_Login", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);

                User found = null;

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    bool isActive = (bool)r["IsActive"];
                    if (!isActive) return null;

                    string hash = (string)r["PasswordHash"];
                    string salt = (string)r["Salt"];

                    if (!PasswordHasher.VerifySha256(salt, password, hash))
                        return null;

                    found = new User
                    {
                        UserId = (int)r["UserId"],
                        Username = (string)r["Username"],
                        FullName = (string)r["FullName"],
                        RoleId = (int)r["RoleId"],
                        RoleName = (string)r["RoleName"],
                        IsActive = isActive
                    };
                }

                using (var touch = new SqlCommand("dbo.usp_User_TouchLogin", conn))
                {
                    touch.CommandType = CommandType.StoredProcedure;
                    touch.Parameters.AddWithValue("@UserId", found.UserId);
                    touch.ExecuteNonQuery();
                }

                return found;
            }
        }
    }

    public sealed class ProductRepository
    {
        public List<Category> GetCategories()
        {
            var list = new List<Category>();
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("SELECT CategoryId, Name FROM dbo.Categories ORDER BY Name", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new Category
                    {
                        CategoryId = (int)r["CategoryId"],
                        Name = (string)r["Name"]
                    });
                }
            }
            return list;
        }

        public List<Product> GetAll(string search = "", bool lowStockOnly = false)
        {
            const string sql = @"
                SELECT p.ProductId, p.Sku, p.Barcode, p.Name, p.CategoryId, c.Name AS CategoryName,
                       p.Price, p.Cost, p.StockQty, p.ReorderLevel, p.IsActive
                FROM dbo.Products p
                JOIN dbo.Categories c ON c.CategoryId = p.CategoryId
                WHERE p.IsActive = 1
                  AND (@Search IS NULL OR p.Sku LIKE N'%' + @Search + N'%'
                       OR p.Barcode LIKE N'%' + @Search + N'%'
                       OR p.Name LIKE N'%' + @Search + N'%')
                  AND (@LowOnly = 0 OR p.StockQty <= p.ReorderLevel)
                ORDER BY p.Name;";

            var list = new List<Product>();
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : search.Trim());
                cmd.Parameters.AddWithValue("@LowOnly", lowStockOnly ? 1 : 0);

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Product
                        {
                            ProductId = (int)r["ProductId"],
                            Sku = (string)r["Sku"],
                            Barcode = r["Barcode"] as string,
                            Name = (string)r["Name"],
                            CategoryId = (int)r["CategoryId"],
                            CategoryName = (string)r["CategoryName"],
                            Price = (decimal)r["Price"],
                            Cost = (decimal)r["Cost"],
                            StockQty = (int)r["StockQty"],
                            ReorderLevel = (int)r["ReorderLevel"],
                            IsActive = (bool)r["IsActive"]
                        });
                    }
                }
            }
            return list;
        }

        public int Insert(Product p, int userId)
        {
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("dbo.usp_Product_Insert", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Sku", p.Sku);
                cmd.Parameters.AddWithValue("@Barcode", string.IsNullOrWhiteSpace(p.Barcode) ? (object)DBNull.Value : p.Barcode.Trim());
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@CategoryId", p.CategoryId);
                cmd.Parameters.AddWithValue("@Price", p.Price);
                cmd.Parameters.AddWithValue("@Cost", p.Cost);
                cmd.Parameters.AddWithValue("@StockQty", p.StockQty);
                cmd.Parameters.AddWithValue("@ReorderLevel", p.ReorderLevel);
                cmd.Parameters.Add(new SqlParameter("@Image", SqlDbType.VarBinary, -1) { Value = DBNull.Value });
                cmd.Parameters.AddWithValue("@UserId", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Update(Product p)
        {
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("dbo.usp_Product_Update", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductId", p.ProductId);
                cmd.Parameters.AddWithValue("@Sku", p.Sku);
                cmd.Parameters.AddWithValue("@Barcode", string.IsNullOrWhiteSpace(p.Barcode) ? (object)DBNull.Value : p.Barcode.Trim());
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@CategoryId", p.CategoryId);
                cmd.Parameters.AddWithValue("@Price", p.Price);
                cmd.Parameters.AddWithValue("@Cost", p.Cost);
                cmd.Parameters.AddWithValue("@ReorderLevel", p.ReorderLevel);
                cmd.Parameters.AddWithValue("@IsActive", p.IsActive);
                cmd.Parameters.Add(new SqlParameter("@Image", SqlDbType.VarBinary, -1) { Value = DBNull.Value });
                cmd.Parameters.AddWithValue("@ChangeImage", false);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int productId)
        {
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("dbo.usp_Product_Delete", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.ExecuteNonQuery();
            }
        }

        public int AdjustStock(int productId, int changeQty, string reason, int userId)
        {
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("dbo.usp_Inventory_Adjust", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.Parameters.AddWithValue("@ChangeQty", changeQty);
                cmd.Parameters.AddWithValue("@Reason", reason);
                cmd.Parameters.AddWithValue("@UserId", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public List<InventoryLogEntry> GetLogs(int productId)
        {
            const string sql = @"
                SELECT l.LogId, l.CreatedAt, l.ChangeQty, l.Reason, u.Username
                FROM dbo.InventoryLog l
                JOIN dbo.Users u ON u.UserId = l.UserId
                WHERE l.ProductId = @ProductId
                ORDER BY l.CreatedAt DESC;";

            var list = new List<InventoryLogEntry>();
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ProductId", productId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new InventoryLogEntry
                        {
                            LogId = (int)r["LogId"],
                            CreatedAt = (DateTime)r["CreatedAt"],
                            ChangeQty = (int)r["ChangeQty"],
                            Reason = (string)r["Reason"],
                            Username = (string)r["Username"]
                        });
                    }
                }
            }
            return list;
        }
    }

    public sealed class ReportRepository
    {
        public DashboardMetrics GetDashboard()
        {
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("dbo.usp_Report_Dashboard", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    r.Read();
                    return new DashboardMetrics
                    {
                        TodaySales = (decimal)r["TodaySales"],
                        TodayOrders = (int)r["TodayOrders"],
                        LowStockCount = (int)r["LowStockCount"],
                        ActiveProducts = (int)r["ActiveProducts"]
                    };
                }
            }
        }

        public List<LowStockItem> GetLowStock()
        {
            var list = new List<LowStockItem>();
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("dbo.usp_Report_LowStock", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new LowStockItem
                        {
                            ProductId = (int)r["ProductId"],
                            Sku = (string)r["Sku"],
                            Name = (string)r["Name"],
                            StockQty = (int)r["StockQty"],
                            ReorderLevel = (int)r["ReorderLevel"]
                        });
                    }
                }
            }
            return list;
        }
    }
}
