using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FoodShop.ViewModels;
using FoodShop.Data;
using System.Linq;
using System.Threading.Tasks;

namespace FoodShop.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 9; // Number of products per page

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> FilterAjax(string? category, string? searchTerm, string? sortOrder, decimal? minPrice, decimal? maxPrice, int page = 1)
        {
            var productsQuery = _context.Products.Include(p => p.Category).AsQueryable();

            // Filtering
            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                productsQuery = productsQuery.Where(p => p.Category.Name == category);
            }

            if (minPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price <= maxPrice.Value);
            }

            // Searching
            if (!string.IsNullOrEmpty(searchTerm))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchTerm));
            }

            // Sorting
            switch (sortOrder)
            {
                case "discount":
                    productsQuery = productsQuery.Where(p => p.DiscountPercentage > 0).OrderByDescending(p => p.DiscountPercentage);
                    break;
                case "price-asc":
                    productsQuery = productsQuery.OrderBy(p => p.Price);
                    break;
                case "price-desc":
                    productsQuery = productsQuery.OrderByDescending(p => p.Price);
                    break;
                case "name-asc":
                    productsQuery = productsQuery.OrderBy(p => p.Name);
                    break;
                case "name-desc":
                    productsQuery = productsQuery.OrderByDescending(p => p.Name);
                    break;
                default: // "newest"
                    productsQuery = productsQuery.OrderByDescending(p => p.CreatedAt);
                    break;
            }

            // Pagination
            var totalItems = await productsQuery.CountAsync();
            var products = await productsQuery.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();

            var viewModel = new ProductListViewModel
            {
                Products = products,
                PaginationInfo = new PaginationInfoViewModel
                {
                    TotalItems = totalItems,
                    ItemsPerPage = PageSize,
                    CurrentPage = page,
                    TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize)
                }
            };

            return PartialView("_ProductListPartial", viewModel);
        }

        // GET: Product/Detail/5
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
