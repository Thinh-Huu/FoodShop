using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FoodShop.Models;

namespace FoodShop.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships and constraints
            
            // Category - Product (One to Many)
            builder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Cart (One to Many)
            builder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Cart - CartItem (One to Many)
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - CartItem (One to Many)
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Order (One to Many)
            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order - OrderItem (One to Many)
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - OrderItem (One to Many)
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - ProductReview (One to Many)
            builder.Entity<ProductReview>()
                .HasOne(pr => pr.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(pr => pr.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - ProductReview (One to Many)
            builder.Entity<ProductReview>()
                .HasOne(pr => pr.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(pr => pr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure indexes for better performance
            builder.Entity<Product>()
                .HasIndex(p => p.CategoryId);
            
            builder.Entity<Product>()
                .HasIndex(p => p.SKU)
                .IsUnique();

            builder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            builder.Entity<Order>()
                .HasIndex(o => o.UserId);

            // Configure decimal precision
            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.Entity<Product>()
                .Property(p => p.OriginalPrice)
                .HasPrecision(18, 2);

            builder.Entity<Product>()
                .Property(p => p.DiscountPercentage)
                .HasPrecision(5, 2);

            builder.Entity<CartItem>()
                .Property(ci => ci.Price)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.TotalPrice)
                .HasPrecision(18, 2);

            // Seed initial data
            SeedData(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Seed Categories
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Rau củ", Description = "Các loại rau củ tươi sạch", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/vegetables.jpg" },
                new Category { Id = 2, Name = "Trái cây", Description = "Các loại trái cây tươi ngon", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/fruits.jpg" },
                new Category { Id = 3, Name = "Thịt & Trứng", Description = "Thịt tươi và trứng sạch", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/meat-eggs.jpg" },
                new Category { Id = 4, Name = "Hải sản", Description = "Hải sản tươi sống", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/seafood.jpg" },
                new Category { Id = 5, Name = "Gia vị", Description = "Các loại gia vị và hương liệu", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/spices.jpg" },
                new Category { Id = 6, Name = "Sữa & Bơ", Description = "Sản phẩm từ sữa và bơ", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/dairy.jpg" },
                new Category { Id = 7, Name = "Bánh kẹo", Description = "Các loại bánh kẹo ngọt", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/sweets.jpg" },
                new Category { Id = 8, Name = "Đồ uống", Description = "Nước giải khát và đồ uống", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/beverages.jpg" },
                new Category { Id = 9, Name = "Đồ khô", Description = "Các loại hạt và đồ khô", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/dried-goods.jpg" },
                new Category { Id = 10, Name = "Đồ đông lạnh", Description = "Thực phẩm đông lạnh", IsActive = true, CreatedAt = seedDate, ImageUrl = "/images/categories/frozen.jpg" }
            };
            builder.Entity<Category>().HasData(categories);

            // Seed Sample Products - Use extended products only
            var products = new List<Product>();
            products.AddRange(SeedProductsExtended.GetExtendedProducts());
            
            builder.Entity<Product>().HasData(products);
        }
    }
}
