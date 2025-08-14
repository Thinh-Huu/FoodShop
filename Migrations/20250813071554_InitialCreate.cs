using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodShop.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SessionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ShippingAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ShippingCity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShippingPostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ShippedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DiscountPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    SoldCount = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    AverageRating = table.Column<double>(type: "float", nullable: false),
                    ReviewCount = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductReviews_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductReviews_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "ImageUrl", "IsActive", "IsDeleted", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Các loại rau củ tươi sạch", "/images/categories/vegetables.jpg", true, false, "Rau củ", null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Các loại trái cây tươi ngon", "/images/categories/fruits.jpg", true, false, "Trái cây", null },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Thịt tươi và trứng sạch", "/images/categories/meat-eggs.jpg", true, false, "Thịt & Trứng", null },
                    { 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hải sản tươi sống", "/images/categories/seafood.jpg", true, false, "Hải sản", null },
                    { 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Các loại gia vị và hương liệu", "/images/categories/spices.jpg", true, false, "Gia vị", null },
                    { 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sản phẩm từ sữa và bơ", "/images/categories/dairy.jpg", true, false, "Sữa & Bơ", null },
                    { 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Các loại bánh kẹo ngọt", "/images/categories/sweets.jpg", true, false, "Bánh kẹo", null },
                    { 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước giải khát và đồ uống", "/images/categories/beverages.jpg", true, false, "Đồ uống", null },
                    { 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Các loại hạt và đồ khô", "/images/categories/dried-goods.jpg", true, false, "Đồ khô", null },
                    { 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Thực phẩm đông lạnh", "/images/categories/frozen.jpg", true, false, "Đồ đông lạnh", null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "AverageRating", "Brand", "CategoryId", "CreatedAt", "Description", "DiscountPercentage", "ImageUrl", "IsActive", "IsDeleted", "IsFeatured", "Name", "OriginalPrice", "Price", "ReviewCount", "SKU", "SoldCount", "StockQuantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 53, 0.0, "Vinamilk", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sữa tươi tiệt trùng 1L", 0m, "/images/products/milk.jpg", true, false, false, "Sữa tươi Vinamilk", null, 28000m, 0, "SUA001", 250, 100, null },
                    { 54, 0.0, "Laughing Cow", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Phô mai tam giác", 13m, "/images/products/cheese.jpg", true, false, false, "Phô mai Laughing Cow", 52000m, 45000m, 0, "SUA002", 120, 80, null },
                    { 55, 0.0, "Anchor", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bơ lạt Anchor 227g", 0m, "/images/products/butter.jpg", true, false, false, "Bơ Anchor", null, 85000m, 0, "SUA003", 90, 60, null },
                    { 56, 0.0, "Vinamilk", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Yaourt có đường", 0m, "/images/products/yogurt.jpg", true, false, false, "Yaourt Vinamilk", null, 32000m, 0, "SUA004", 200, 90, null },
                    { 57, 0.0, "Elle & Vire", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kem tươi để làm bánh", 13m, "/images/products/whipping-cream.jpg", true, false, false, "Kem tươi Whipping", 75000m, 65000m, 0, "SUA005", 60, 40, null },
                    { 58, 0.0, "Ông Thọ", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sữa đặc Ông Thọ", 0m, "/images/products/condensed-milk.jpg", true, false, false, "Sữa đặc có đường", null, 22000m, 0, "SUA006", 180, 120, null },
                    { 59, 0.0, "TH True Milk", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sữa chua uống TH True Milk", 0m, "/images/products/drinking-yogurt.jpg", true, false, false, "Sữa chua uống", null, 18000m, 0, "SUA007", 220, 150, null },
                    { 60, 0.0, "Anchor", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Phô mai mozzarella làm pizza", 0m, "/images/products/mozzarella.jpg", true, false, false, "Phô mai mozzarella", null, 95000m, 0, "SUA008", 50, 30, null },
                    { 61, 0.0, "Oreo", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh quy chocolate Oreo", 0m, "/images/products/oreo.jpg", true, false, false, "Bánh quy Oreo", null, 35000m, 0, "BANH001", 200, 120, null },
                    { 62, 0.0, "Haribo", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kẹo dẻo trái cây", 18m, "/images/products/gummy.jpg", true, false, false, "Kẹo dẻo Haribo", 55000m, 45000m, 0, "KEO001", 150, 80, null },
                    { 63, 0.0, "Kitkat", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chocolate thanh Kitkat", 0m, "/images/products/kitkat.jpg", true, false, false, "Chocolate Kitkat", null, 25000m, 0, "CHOCO001", 180, 100, null },
                    { 64, 0.0, "Kinh Đô", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh mì sandwich tươi", 0m, "/images/products/sandwich.jpg", true, false, false, "Bánh mì sandwich", null, 18000m, 0, "BANH002", 120, 80, null },
                    { 65, 0.0, "Orion", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh Chocopie Orion", 16m, "/images/products/chocopie.jpg", true, false, false, "Bánh Chocopie", 38000m, 32000m, 0, "BANH003", 160, 90, null },
                    { 66, 0.0, "Ricola", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kẹo bạc hà Ricola", 0m, "/images/products/mint-candy.jpg", true, false, false, "Kẹo bạc hà", null, 28000m, 0, "KEO002", 100, 70, null },
                    { 67, 0.0, "Cosy", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh quy bơ Cosy", 0m, "/images/products/cosy.jpg", true, false, false, "Bánh quy Cosy", null, 22000m, 0, "BANH004", 140, 110, null },
                    { 68, 0.0, "Snickers", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chocolate Snickers", 0m, "/images/products/snickers.jpg", true, false, false, "Chocolate Snickers", null, 30000m, 0, "CHOCO002", 120, 85, null },
                    { 69, 0.0, "Lotte", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kẹo cao su Lotte", 0m, "/images/products/chewing-gum.jpg", true, false, false, "Kẹo cao su", null, 15000m, 0, "KEO003", 250, 200, null },
                    { 70, 0.0, "Richeese", 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh wafer Richeese", 20m, "/images/products/wafer.jpg", true, false, false, "Bánh wafer", 25000m, 20000m, 0, "BANH005", 130, 95, null },
                    { 71, 0.0, "Coca Cola", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước ngọt Coca Cola 330ml", 0m, "/images/products/coca.jpg", true, false, false, "Coca Cola", null, 12000m, 0, "DOUONG001", 400, 200, null },
                    { 72, 0.0, "Tropicana", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước cam ép 1L", 10m, "/images/products/orange-juice.jpg", true, false, false, "Nước cam Tropicana", 50000m, 45000m, 0, "DOUONG002", 120, 80, null },
                    { 73, 0.0, "0 độ", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà xanh không đường", 0m, "/images/products/green-tea.jpg", true, false, false, "Trà xanh 0 độ", null, 15000m, 0, "DOUONG003", 300, 150, null },
                    { 74, 0.0, "Lavie", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước suối 500ml", 0m, "/images/products/water.jpg", true, false, false, "Nước suối Lavie", null, 8000m, 0, "DOUONG004", 500, 300, null },
                    { 75, 0.0, "Pepsi", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước ngọt Pepsi 330ml", 0m, "/images/products/pepsi.jpg", true, false, false, "Pepsi", null, 12000m, 0, "DOUONG005", 350, 180, null },
                    { 76, 0.0, "Sting", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước tăng lực Sting", 17m, "/images/products/sting.jpg", true, false, false, "Sting", 18000m, 15000m, 0, "DOUONG006", 200, 120, null },
                    { 77, 0.0, "Lipton", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà sữa Lipton 455ml", 0m, "/images/products/milk-tea.jpg", true, false, false, "Trà sữa Lipton", null, 20000m, 0, "DOUONG007", 180, 100, null },
                    { 78, 0.0, "Bến Tre", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước dừa tươi", 0m, "/images/products/coconut-water.jpg", true, false, false, "Nước dừa", null, 25000m, 0, "DOUONG008", 100, 60, null },
                    { 79, 0.0, "G7", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cà phê sữa đá G7", 0m, "/images/products/iced-coffee.jpg", true, false, false, "Cà phê sữa đá", null, 35000m, 0, "DOUONG009", 120, 80, null },
                    { 80, 0.0, "C2", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước chanh tươi", 0m, "/images/products/lemon-juice.jpg", true, false, false, "Nước chanh", null, 18000m, 0, "DOUONG010", 150, 90, null },
                    { 81, 0.0, "Red Bull", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước tăng lực Red Bull", 12m, "/images/products/red-bull.jpg", true, false, false, "Red Bull", 25000m, 22000m, 0, "DOUONG011", 110, 70, null },
                    { 82, 0.0, "C2", 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà đào C2", 0m, "/images/products/peach-tea.jpg", true, false, false, "Trà đào", null, 16000m, 0, "DOUONG012", 160, 110, null },
                    { 83, 0.0, "Mỹ", 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hạnh nhân rang muối", 0m, "/images/products/almond.jpg", true, false, false, "Hạnh nhân Mỹ", null, 180000m, 0, "DOKHO001", 80, 50, null },
                    { 84, 0.0, "Úc", 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nho khô không hạt", 14m, "/images/products/raisin.jpg", true, false, false, "Nho khô", 140000m, 120000m, 0, "DOKHO002", 100, 60, null },
                    { 85, 0.0, "Bình Phước", 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hạt điều rang muối", 0m, "/images/products/cashew.jpg", true, false, false, "Hạt điều", null, 200000m, 0, "DOKHO003", 70, 40, null },
                    { 86, 0.0, "Việt Nam", 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hạt hướng dương rang", 0m, "/images/products/sunflower-seeds.jpg", true, false, false, "Hạt hướng dương", null, 45000m, 0, "DOKHO004", 90, 70, null },
                    { 87, 0.0, "Úc", 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hạt macca Úc", 13m, "/images/products/macadamia.jpg", true, false, false, "Hạt macca", 400000m, 350000m, 0, "DOKHO005", 40, 30, null },
                    { 88, 0.0, "Mỹ", 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hạt óc chó Mỹ", 0m, "/images/products/walnut.jpg", true, false, false, "Hạt óc chó", null, 280000m, 0, "DOKHO006", 50, 35, null },
                    { 89, 0.0, "Việt Nam", 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Khô bò miếng", 0m, "/images/products/beef-jerky.jpg", true, false, false, "Khô bò", null, 150000m, 0, "DOKHO007", 80, 45, null },
                    { 90, 0.0, "Phan Thiết", 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Mực khô Phan Thiết", 14m, "/images/products/dried-squid.jpg", true, false, false, "Mực khô", 140000m, 120000m, 0, "DOKHO008", 60, 40, null },
                    { 91, 0.0, "Dr. Oetker", 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Pizza hải sản đông lạnh", 0m, "/images/products/pizza.jpg", true, false, false, "Pizza đông lạnh", null, 85000m, 0, "DONGLANH001", 60, 30, null },
                    { 92, 0.0, "Walls", 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kem que Walls vani", 17m, "/images/products/ice-cream.jpg", true, false, false, "Kem Walls", 42000m, 35000m, 0, "DONGLANH002", 150, 80, null },
                    { 93, 0.0, "CP", 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dim sum hải sản", 0m, "/images/products/dimsum.jpg", true, false, false, "Dim sum đông lạnh", null, 120000m, 0, "DONGLANH003", 40, 25, null },
                    { 94, 0.0, "CP", 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh bao nhân thịt", 0m, "/images/products/steamed-bun.jpg", true, false, false, "Bánh bao đông lạnh", null, 65000m, 0, "DONGLANH004", 70, 40, null },
                    { 95, 0.0, "McCain", 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Khoai tây chiên McCain", 15m, "/images/products/frozen-fries.jpg", true, false, false, "Khoai tây chiên đông lạnh", 65000m, 55000m, 0, "DONGLANH005", 100, 60, null },
                    { 96, 0.0, "Hạ Long", 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cá viên Hạ Long", 0m, "/images/products/fish-ball.jpg", true, false, false, "Cá viên đông lạnh", null, 45000m, 0, "DONGLANH006", 80, 50, null },
                    { 97, 0.0, "Hạ Long", 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chả cá Hạ Long", 0m, "/images/products/fish-cake.jpg", true, false, false, "Chả cá đông lạnh", null, 75000m, 0, "DONGLANH007", 60, 35, null },
                    { 98, 0.0, "Merino", 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kem hộp vani Merino", 14m, "/images/products/ice-cream-box.jpg", true, false, false, "Kem hộp Merino", 110000m, 95000m, 0, "DONGLANH008", 45, 25, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId",
                table: "CartItems",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductReviews_ProductId",
                table: "ProductReviews",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductReviews_UserId",
                table: "ProductReviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SKU",
                table: "Products",
                column: "SKU",
                unique: true,
                filter: "[SKU] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "ProductReviews");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
