using ECommercePlatform.Data;
using ECommercePlatform.Models;
using ECommercePlatform.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ECommercePlatform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; // Додаємо контекст БД

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context; // Ініціалізуємо контекст через DI
        }

        // Оновлюємо метод Index, щоб він показував товари
        public async Task<IActionResult> Index()
        {
            // Отримуємо 8 останніх товарів з бази даних,
            // включаючи інформацію про їхні категорії
            var products = await _context.Products
                                         .Include(p => p.Category)
                                         .OrderByDescending(p => p.Id)
                                         .Take(8)
                                         .ToListAsync();

            return View(products); // Передаємо список товарів у View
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
    }
}
