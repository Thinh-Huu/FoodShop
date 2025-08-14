using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FoodShop.Models;
using FoodShop.Data;
using FoodShop.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FoodShop.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new HomepageViewModel();

        // 1. Get Banners (Hardcoded for now)
        viewModel.Banners = new List<string>
        {
            "/images/banners/banner1.png",
            "/images/banners/banner2.png",
            "/images/banners/banner3.png"
        };

        // 2. Get Hot Discount Products
        viewModel.HotDiscountProducts = await _context.Products
            .Where(p => p.DiscountPercentage > 0)
            .OrderByDescending(p => p.DiscountPercentage)
            .Take(8) // More items for a good slider
            .Include(p => p.Category)
            .ToListAsync();

        // 3. Get Best Seller Products (temporary: using newest products)
        viewModel.BestSellerProducts = await _context.Products
            .OrderByDescending(p => p.CreatedAt) // Using CreatedAt as a proxy for best-sellers for now
            .Take(8)
            .Include(p => p.Category)
            .ToListAsync();

        // 4. Get Top 4 Categories Sliders
        var topCategories = await _context.Categories
            .Include(c => c.Products)
            .OrderByDescending(c => c.Products.Count)
            .Take(4)
            .ToListAsync();

        foreach (var category in topCategories)
        {
            var productsInCategory = category.Products
                .OrderByDescending(p => p.CreatedAt)
                .Take(8)
                .ToList();

            viewModel.TopCategorySliders.Add(new CategorySliderViewModel
            {
                CategoryName = category.Name,
                Products = productsInCategory
            });
        }



        // 5. Get all categories for the horizontal bar
        viewModel.AllCategories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _context.Categories.ToListAsync();
        return Json(categories);
    }

    [HttpGet]
    public async Task<IActionResult> FilterProducts(int? categoryId, string searchQuery, string sortOrder = "newest", decimal? minPrice = null, decimal? maxPrice = null, int page = 1)
    {
        const int pageSize = 8; // Or any other page size you prefer
        var productsQuery = _context.Products.Include(p => p.Category).AsQueryable();

        // Category filter
        if (categoryId.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
        }

        // Search filter
        if (!string.IsNullOrEmpty(searchQuery))
        {
            productsQuery = productsQuery.Where(p => p.Name.Contains(searchQuery));
        }

        // Price range filter
        if (minPrice.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.Price >= minPrice.Value);
        }
        if (maxPrice.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.Price <= maxPrice.Value);
        }

        // Sorting
        switch (sortOrder?.ToLower())
        {
            case "oldest":
                productsQuery = productsQuery.OrderBy(p => p.CreatedAt);
                break;
            case "name-asc":
                productsQuery = productsQuery.OrderBy(p => p.Name);
                break;
            case "name-desc":
                productsQuery = productsQuery.OrderByDescending(p => p.Name);
                break;
            case "price-asc":
                productsQuery = productsQuery.OrderBy(p => p.Price);
                break;
            case "price-desc":
                productsQuery = productsQuery.OrderByDescending(p => p.Price);
                break;
            case "discount":
                productsQuery = productsQuery.Where(p => p.DiscountPercentage > 0).OrderByDescending(p => p.DiscountPercentage);
                break;
            case "newest":
            default:
                productsQuery = productsQuery.OrderByDescending(p => p.CreatedAt);
                break;
        }

        var totalItems = await productsQuery.CountAsync();
        var products = await productsQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var viewModel = new ProductListViewModel
        {
            Products = products,
            PaginationInfo = new PaginationInfoViewModel
            {
                TotalItems = totalItems,
                ItemsPerPage = pageSize,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            }
        };

        return PartialView("_ProductGridPartial", viewModel);
    }
}
