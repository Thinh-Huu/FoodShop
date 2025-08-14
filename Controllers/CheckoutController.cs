using FoodShop.Data;
using FoodShop.Infrastructure;
using FoodShop.Models;
using FoodShop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodShop.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Checkout
        public IActionResult Index()
        {
            var cart = HttpContext.Session.Get<CartViewModel>("Cart") ?? new CartViewModel();

            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống. Vui lòng thêm sản phẩm trước khi thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            var checkoutViewModel = new CheckoutViewModel
            {
                Cart = cart
            };

            return View(checkoutViewModel);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = HttpContext.Session.Get<CartViewModel>("Cart") ?? new CartViewModel();
            var user = await _userManager.GetUserAsync(User);

            if (user == null || cart.Items.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            // Re-populate the cart in the model if validation fails
            model.Cart = cart;

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = new Order
                {
                    UserId = user.Id,
                    OrderNumber = $"DH-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                    TotalAmount = cart.Total,
                    Status = OrderStatus.Pending,
                    PaymentMethod = PaymentMethod.COD,
                    CustomerName = model.FullName,
                    CustomerEmail = user.Email ?? string.Empty, // Use user's email
                    CustomerPhone = user.PhoneNumber ?? string.Empty,
                    ShippingAddress = model.Address,
                    ShippingCity = model.City,
                    ShippingPostalCode = model.PostalCode,
                    Notes = model.Notes,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync(); // Save to get OrderId

                foreach (var item in cart.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null || product.StockQuantity < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        TempData["Error"] = $"Sản phẩm {item.ProductName} không đủ hàng hoặc không tồn tại.";
                        return View("Index", model);
                    }

                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = item.Price,
                        TotalPrice = item.SubTotal
                    };
                    _context.OrderItems.Add(orderItem);

                    // Update stock and sold count
                    product.StockQuantity -= item.Quantity;
                    product.SoldCount += item.Quantity;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Clear cart
                HttpContext.Session.Remove("Cart");

                return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Đã có lỗi xảy ra trong quá trình đặt hàng. Vui lòng thử lại.";
                return View("Index", model);
            }
        }
        
        // GET: /Checkout/OrderConfirmation/5
        public async Task<IActionResult> OrderConfirmation(int orderId)
        {
            var order = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null || order.UserId != _userManager.GetUserId(User))
            {
                return NotFound();
            }
            return View(order);
        }
    }
}
