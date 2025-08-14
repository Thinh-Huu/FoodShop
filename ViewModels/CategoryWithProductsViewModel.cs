using FoodShop.Models;
using System.Collections.Generic;

namespace FoodShop.ViewModels
{
    public class CategoryWithProductsViewModel
    {
        public Category Category { get; set; } = new();
        public List<Product> Products { get; set; } = new();
    }
}
