using FoodShop.Models;
using System.Collections.Generic;

namespace FoodShop.ViewModels
{
    public class CategorySliderViewModel
    {
        public string CategoryName { get; set; }
        public List<Product> Products { get; set; }

        public CategorySliderViewModel()
        {
            Products = new List<Product>();
        }
    }
}
