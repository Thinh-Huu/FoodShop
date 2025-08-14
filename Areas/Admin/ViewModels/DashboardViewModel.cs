using FoodShop.Models;
using System.Collections.Generic;

namespace FoodShop.Areas.Admin.ViewModels
{
    public class DashboardViewModel
    {
        // Summary Cards
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int NewCustomersThisMonth { get; set; }
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
        public int TotalCategories { get; set; }

        // Recent Activity
        public List<Order> RecentOrders { get; set; } = new();

        // Chart Data
        public string RevenueByDateChartJson { get; set; } = "{}";
        public string OrderStatusDistributionChartJson { get; set; } = "{}";
    }
}
