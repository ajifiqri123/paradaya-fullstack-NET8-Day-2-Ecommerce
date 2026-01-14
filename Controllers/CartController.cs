using EcommerceMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceMVC.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartServices _cartServices;

        public CartController(ICartServices cartServices)
        {
            _cartServices = cartServices;
        }

        public IActionResult Index()
        {
            var cartItems = _cartServices.GetCartItems();
            ViewBag.Total = _cartServices.GetTotal();
            return View(cartItems);
        }

        public IActionResult AddToCart(int productId)
        {
            _cartServices.AddToCart(productId, 1);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Remove(int id)
        {
            _cartServices.RemoveFromCart(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Clear()
        {
            _cartServices.ClearCart();
            return RedirectToAction(nameof(Index));
        }
    }
}
