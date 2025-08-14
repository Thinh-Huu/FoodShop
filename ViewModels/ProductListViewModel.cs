using FoodShop.Models;
using System.Collections.Generic;

namespace FoodShop.ViewModels
{
    public class ProductListViewModel
    {
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
        public PaginationInfoViewModel PaginationInfo { get; set; } = new();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    }

    public class PaginationInfoViewModel
    {
        public int TotalItems { get; set; }
        public int ItemsPerPage { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
