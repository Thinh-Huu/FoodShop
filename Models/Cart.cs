using System.ComponentModel.DataAnnotations;

namespace FoodShop.Models
{
    public class Cart : BaseEntity
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        public string? SessionId { get; set; }
        
        // Navigation properties
        public virtual ApplicationUser User { get; set; } = null!;
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        
        // Calculated properties
        public decimal TotalAmount => CartItems.Sum(item => item.Quantity * item.Price);
        public int TotalItems => CartItems.Sum(item => item.Quantity);
    }
}
