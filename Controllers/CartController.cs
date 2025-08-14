using FoodShop.Data;
using FoodShop.Infrastructure;
using FoodShop.Models;
using FoodShop.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace FoodShop.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "Cart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.Get<CartViewModel>(CartSessionKey) ?? new CartViewModel();
            return View(cart);
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.Get<CartViewModel>(CartSessionKey);

            if (cart != null)
            {
                var cartItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
                if (cartItem != null)
                {
                    cart.Items.Remove(cartItem);
                    HttpContext.Session.Set(CartSessionKey, cart);
                    TempData["Message"] = $"{cartItem.ProductName} đã được xóa khỏi giỏ hàng.";
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            var cart = HttpContext.Session.Get<CartViewModel>(CartSessionKey);
            var product = await _context.Products.FindAsync(productId);

            if (cart == null || product == null)
            {
                return NotFound();
            }

            var cartItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (cartItem != null)
            {
                if (quantity > 0 && quantity <= product.StockQuantity)
                {
                    cartItem.Quantity = quantity;
                    TempData["Message"] = $"Đã cập nhật số lượng cho {cartItem.ProductName}.";
                }
                else if (quantity > product.StockQuantity)
                {
                    TempData["Message"] = $"Rất tiếc, chỉ còn {product.StockQuantity} sản phẩm {product.Name} trong kho.";
                }
                else
                {
                    cart.Items.Remove(cartItem);
                    TempData["Message"] = $"{cartItem.ProductName} đã được xóa khỏi giỏ hàng.";
                }
                HttpContext.Session.Set(CartSessionKey, cart);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            string message;
            bool success = false;

            if (product == null)
            {
                message = "Sản phẩm không tìm thấy.";
            }
            else if (product.StockQuantity <= 0)
            {
                message = $"Sản phẩm {product.Name} đã hết hàng.";
            }
            else
            {
                var cart = HttpContext.Session.Get<CartViewModel>(CartSessionKey) ?? new CartViewModel();
                var cartItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

                if (cartItem == null)
                {
                    if (quantity > product.StockQuantity)
                    {
                        message = $"Chỉ có thể thêm tối đa {product.StockQuantity} sản phẩm {product.Name}.";
                    }
                    else
                    {
                        cart.Items.Add(new CartItemViewModel
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Price = product.Price,
                            Quantity = quantity,
                            ImageUrl = product.ImageUrl
                        });
                        message = $"Đã thêm {quantity} x {product.Name} vào giỏ hàng.";
                        success = true;
                    }
                }
                else
                {
                    if (cartItem.Quantity + quantity > product.StockQuantity)
                    {
                        message = $"Không thể thêm, vượt quá số lượng tồn kho ({product.StockQuantity}). Giỏ hàng của bạn đã có {cartItem.Quantity} sản phẩm này.";
                    }
                    else
                    {
                        cartItem.Quantity += quantity;
                        message = $"Đã cập nhật số lượng cho {product.Name} trong giỏ hàng.";
                        success = true;
                    }
                }
                HttpContext.Session.Set(CartSessionKey, cart);
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var cart = HttpContext.Session.Get<CartViewModel>(CartSessionKey) ?? new CartViewModel();
                return Json(new { success, message, cartCount = cart.TotalItems });
            }

            TempData["Message"] = message;
            string returnUrl = Request.Headers["Referer"].ToString() ?? "/";
            return Redirect(returnUrl);
        }

        [HttpGet]
        public IActionResult GetCartWidget()
        {
            return ViewComponent("CartWidget");
        }
    }
}
