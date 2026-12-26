using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .HasIndex(customer => customer.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(user => user.Username)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(order => order.OrderCode)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasOne(order => order.User)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(order => order.Customer)
                .WithMany(customer => customer.Orders)
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Order)
                .WithMany(order => order.OrderDetails)
                .HasForeignKey(detail => detail.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Product)
                .WithMany(product => product.OrderDetails)
                .HasForeignKey(detail => detail.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Quản trị viên", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 2, Username = "cashier", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Thu ngân", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 3, Username = "admin01", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Nguyễn Minh Quản", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 4, Username = "admin02", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Trần Hoàng Nam", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 5, Username = "cashier01", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Lê Thị Mai", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 6, Username = "cashier02", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Phạm Quốc Huy", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 7, Username = "cashier03", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Võ Thị Lan", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 8, Username = "cashier04", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Đặng Văn Tuấn", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 9, Username = "cashier05", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Bùi Thị Hạnh", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 10, Username = "cashier06", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Huỳnh Gia Bảo", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 11, Username = "ware01", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Nguyễn Văn Kho", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 12, Username = "ware02", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Đỗ Thành Đạt", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 13, Username = "ware03", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Ngô Thị Thu", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 14, Username = "ware04", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Lý Minh Quân", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 15, Username = "admin_backup", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 16, Username = "ware05", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 17, Username = "supervisor", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) });

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
                new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
                new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
                new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
                new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" });

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8934561000011", ProductName = "Bánh quy bơ", Price = 35000m, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8934561000028", ProductName = "Snack khoai tây", Price = 12000m, StockQuantity = 80, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "8934561000035", ProductName = "Nước suối", Price = 7000m, StockQuantity = 100, CategoryId = 2 },
                new Product { ProductId = 4, Barcode = "8934561000042", ProductName = "Sữa tươi", Price = 32000m, StockQuantity = 60, CategoryId = 3 },
                new Product { ProductId = 5, Barcode = "8934561000059", ProductName = "Mì ăn liền", Price = 5000m, StockQuantity = 200, CategoryId = 4 },
                new Product { ProductId = 6, Barcode = "8934561000066", ProductName = "Nước mắm", Price = 28000m, StockQuantity = 40, CategoryId = 5 },
                new Product { ProductId = 7, Barcode = "893500100101", ProductName = "Bánh quy bơ Cosy 144g", Price = 28000m, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 8, Barcode = "893500100102", ProductName = "Kẹo dẻo trái cây Chupa Chups", Price = 18000m, StockQuantity = 80, CategoryId = 1 },
                new Product { ProductId = 9, Barcode = "893500100103", ProductName = "Trà xanh không độ 455ml", Price = 12000m, StockQuantity = 120, CategoryId = 2 },
                new Product { ProductId = 10, Barcode = "893500100104", ProductName = "Nước khoáng Lavie 500ml", Price = 6000m, StockQuantity = 200, CategoryId = 2 },
                new Product { ProductId = 11, Barcode = "893500100105", ProductName = "Sữa tươi Vinamilk 1L", Price = 36000m, StockQuantity = 40, CategoryId = 3 },
                new Product { ProductId = 12, Barcode = "893500100106", ProductName = "Sữa chua ăn ít đường lốc 4", Price = 26000m, StockQuantity = 60, CategoryId = 3 },
                new Product { ProductId = 13, Barcode = "893500100107", ProductName = "Mì Hảo Hảo tôm chua cay", Price = 4500m, StockQuantity = 300, CategoryId = 4 },
                new Product { ProductId = 14, Barcode = "893500100108", ProductName = "Dầu ăn Simply đậu nành 1L", Price = 58000m, StockQuantity = 35, CategoryId = 5 });

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = null, RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = null, RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = null, RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Minh Đức", PhoneNumber = "0905123456", Address = "TP. Thủ Đức, TP.HCM", RewardPoints = 220, MembershipRank = "Vàng" },
                new Customer { CustomerId = 5, CustomerName = "Hoàng Thị Ngọc", PhoneNumber = "0912345678", Address = "Long Bình, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Quang Vinh", PhoneNumber = "0938765432", Address = "Bình Thạnh, TP.HCM", RewardPoints = 80, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Vũ Thị Thảo", PhoneNumber = "0977654321", Address = "Gò Vấp, TP.HCM", RewardPoints = 35, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Anh Khoa", PhoneNumber = "0989112233", Address = "Quận 1, TP.HCM", RewardPoints = 0, MembershipRank = "Chuẩn" });

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD0001", OrderDate = new DateTime(2026, 1, 1), UserId = 2, CustomerId = 1, TotalAmount = 82000m, PaymentMethod = "Tiền mặt", Status = "Hoàn thành" });

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 35000m, SubTotal = 70000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 2, Quantity = 1, UnitPrice = 12000m, SubTotal = 12000m });
        }
    }
}
