using FoodShop.Models;
using System.Collections.Generic;

namespace FoodShop.ViewModels
{
    public class HomepageViewModel
    {
        // For now, we can use simple strings for banner image URLs
        public List<string> Banners { get; set; }

        public List<Product> HotDiscountProducts { get; set; }

        public List<Product> BestSellerProducts { get; set; }

        public List<CategorySliderViewModel> TopCategorySliders { get; set; }

        // This will hold the main list of products with pagination and filters
        public ProductListViewModel AllProducts { get; set; }

        public List<Category> AllCategories { get; set; }

        public HomepageViewModel()
        {
            Banners = new List<string>();
            HotDiscountProducts = new List<Product>();
            BestSellerProducts = new List<Product>();
            TopCategorySliders = new List<CategorySliderViewModel>();
            AllProducts = new ProductListViewModel();
            AllCategories = new List<Category>();
        }
    }
}
