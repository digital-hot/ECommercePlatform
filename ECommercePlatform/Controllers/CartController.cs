using ECommercePlatform.Services;
using ECommercePlatform.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Controllers
{
    public class CartController : Controller
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        // Сторінка кошика
        public async Task<IActionResult> Index()
        {
            var viewModel = new CartIndexViewModel
            {
                CartItems = await _cartService.GetCartItemsAsync(),
                Total = await _cartService.GetTotalAsync()
            };
            return View(viewModel);
        }

        // Додавання товару в кошик
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            await _cartService.AddToCartAsync(productId, quantity);

            string referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }
            return RedirectToAction("Index", "Products"); // fallback
        }

        // Видалення товару з кошика
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            _cartService.RemoveFromCart(productId);

            string refererUrl = Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(refererUrl))
            {
                return Redirect(refererUrl);
            }
            return RedirectToAction("Index", "Products");
        }
    }
}
