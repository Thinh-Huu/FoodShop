using FoodShop.Infrastructure;
using FoodShop.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FoodShop.Views.Shared.Components
{
    public class CartWidgetViewComponent : ViewComponent
    {
        private const string CartSessionKey = "Cart";

        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<CartViewModel>(CartSessionKey) ?? new CartViewModel();
            return View(cart);
        }
    }
}
