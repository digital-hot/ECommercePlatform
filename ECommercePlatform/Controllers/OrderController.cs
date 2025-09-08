using ECommercePlatform.Data;
using ECommercePlatform.Models;

using ECommercePlatform.Services;
using ECommercePlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Controllers
{
    [Authorize] // Тільки авторизовані користувачі можуть працювати з цим контролером
    public class OrderController : Controller
    {
        private readonly CartService _cartService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public OrderController(CartService cartService, ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _cartService = cartService;
            _context = context;
            _userManager = userManager;
        }

        // GET: /Order/Checkout
        public async Task<IActionResult> Checkout()
        {
            var cartItems = await _cartService.GetCartItemsAsync();
            if (cartItems == null || !cartItems.Any())
            {
                return RedirectToAction("Index", "Cart"); // Якщо кошик порожній, повертаємо на сторінку кошика
            }

            //var order = new Order
            //{
            //    // Можна попередньо заповнити дані, якщо вони є у користувача
            //    AppUser = await _userManager.GetUserAsync(User)
            //};


            //return View(order);
            return View(new CheckoutViewModel());
        }

        // POST: /Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel viewModel)
        {
            var cartItems = await _cartService.GetCartItemsAsync();
            if (cartItems == null || !cartItems.Any())
            {
                ModelState.AddModelError("", "Ваш кошик порожній.");
            }

            if (ModelState.IsValid)
            {
                // Використовуємо транзакцію для забезпечення цілісності даних
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var user = await _userManager.GetUserAsync(User);
                    if (user == null) return Challenge();


                    var order = new Order
                    {
                        AppUserId = user.Id,
                        OrderDate = DateTime.Now,
                        OrderTotal = cartItems.Sum(item => item.Price * item.Quantity),
                        //ShippingAddress = viewModel.ShippingAddress,
                        City = viewModel.City,
                        //PostalCode = viewModel.PostalCode,
                        Phone = viewModel.PhoneNumber,
                        FirstName = "ddd",
                        LastName = "cxc",
                        OrderStatus = "ssss",
                        Address = "qq",


                    };

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync(); // Зберігаємо замовлення, щоб отримати його ID

                    foreach (var item in cartItems)
                    {
                        var orderDetail = new OrderDetail
                        {
                            OrderId = order.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Price = item.Price
                        };
                        _context.OrderDetails.Add(orderDetail);
                    }

                    await _context.SaveChangesAsync(); // Зберігаємо деталі замовлення

                    await transaction.CommitAsync(); // Підтверджуємо транзакцію

                    _cartService.ClearCart(); // Очищуємо кошик

                    return RedirectToAction("Confirmation", new { id = order.Id });
                }
                catch
                {
                    await transaction.RollbackAsync(); // Відкочуємо зміни у разі помилки
                    ModelState.AddModelError("", "Виникла помилка під час оформлення замовлення. Спробуйте ще раз.");
                }
            }

            // Якщо модель не валідна, повертаємо користувача на форму
            return View(viewModel);
        }

        // Сторінка підтвердження замовлення
        public IActionResult Confirmation(int id)
        {
            return View(id);
        }
    }
}
