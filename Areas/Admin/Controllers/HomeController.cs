using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using FoodShop.Data;
using Microsoft.EntityFrameworkCore;
using FoodShop.Models;
using FoodShop.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace FoodShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.UtcNow.Date;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            var sevenDaysAgo = today.AddDays(-6);

            // Chart Data: Revenue by Date (last 7 days)
            var dailyRevenue = await _context.Orders
                .Where(o => o.Status == OrderStatus.Delivered && o.CreatedAt >= sevenDaysAgo)
                .GroupBy(o => o.CreatedAt.Date)
                .Select(g => new { Date = g.Key, Total = g.Sum(o => o.TotalAmount) })
                .OrderBy(x => x.Date)
                .ToListAsync();

            var dateLabels = Enumerable.Range(0, 7).Select(i => sevenDaysAgo.AddDays(i).ToString("dd/MM")).ToList();
            var revenueData = new decimal[7];
            foreach (var item in dailyRevenue)
            {
                int index = (item.Date - sevenDaysAgo).Days;
                if (index >= 0 && index < 7)
                {
                    revenueData[index] = item.Total;
                }
            }

            // Chart Data: Order Status Distribution
            var orderStatusCounts = await _context.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var viewModel = new DashboardViewModel
            {
                // Summary Cards
                TotalRevenue = await _context.Orders.Where(o => o.Status == OrderStatus.Delivered).SumAsync(o => o.TotalAmount),
                TotalOrders = await _context.Orders.CountAsync(),
                NewCustomersThisMonth = await _context.Users.CountAsync(u => u.CreatedAt >= firstDayOfMonth),
                TotalProducts = await _context.Products.CountAsync(),
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),

                // Recent Orders
                RecentOrders = await _context.Orders.Include(o => o.User).OrderByDescending(o => o.CreatedAt).Take(5).ToListAsync(),

                // Chart Data (JSON)
                RevenueByDateChartJson = System.Text.Json.JsonSerializer.Serialize(new { labels = dateLabels, data = revenueData }),
                OrderStatusDistributionChartJson = System.Text.Json.JsonSerializer.Serialize(new { labels = orderStatusCounts.Keys, data = orderStatusCounts.Values })
            };

            return View(viewModel);
        }
    }
}
