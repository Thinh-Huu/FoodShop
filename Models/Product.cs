using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodShop.Models
{
    public class Product : BaseEntity
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string? Description { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OriginalPrice { get; set; }
        
        [Required]
        public int StockQuantity { get; set; }
        
        [StringLength(100)]
        public string? Brand { get; set; }
        
        [StringLength(50)]
        public string? SKU { get; set; }
        
        [StringLength(200)]
        public string? ImageUrl { get; set; }

        [Display(Name = "Phần trăm giảm giá")]
        [Range(0, 100, ErrorMessage = "Phần trăm giảm giá phải từ 0 đến 100.")]
        public decimal DiscountPercentage { get; set; } = 0;

        [Display(Name = "Số lượng đã bán")]
        public int SoldCount { get; set; } = 0;

        // Not mapped to the database, calculated property
        [NotMapped]
        public decimal SalePrice => Price * (1 - DiscountPercentage / 100);

        public bool IsActive { get; set; } = true;
        
        public bool IsFeatured { get; set; } = false;
        
        public double AverageRating { get; set; } = 0;
        
        public int ReviewCount { get; set; } = 0;
        
        // Foreign Keys
        [Required]
        public int CategoryId { get; set; }
        
        // Navigation properties
        public virtual Category? Category { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    }
}
