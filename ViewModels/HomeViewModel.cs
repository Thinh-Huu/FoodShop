using FoodShop.Models;

namespace FoodShop.ViewModels
{
    public class HomeViewModel
    {
        public ProductListViewModel ProductList { get; set; } = new();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    }
}
