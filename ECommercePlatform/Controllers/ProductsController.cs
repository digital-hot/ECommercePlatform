using ECommercePlatform.Data;
using ECommercePlatform.Models;
using ECommercePlatform.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: Products або Products?categoryId=5
        public async Task<IActionResult> Index(int? categoryId)
        {
            // Базовий запит для отримання всіх товарів з їх категоріями
            IQueryable<Product> productsQuery = _context.Products.Include(p => p.Category);
            
            var currentCategoryName = "Всі товари";

            // Якщо передано ID категорії, фільтруємо товари
            if (categoryId.HasValue && categoryId > 0)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
                var category = await _context.Categories.FindAsync(categoryId.Value);
                if (category != null)
                {
                    currentCategoryName = category.Name;
                }
            }

            // Створюємо ViewModel
            var viewModel = new ProductsIndexViewModel
            {
                // Виконуємо запит до БД та отримуємо відфільтрований список товарів
                Products = await productsQuery.ToListAsync(),
                // Отримуємо всі категорії для відображення списку фільтрів
                Categories = await _context.Categories.ToListAsync(),
                // Зберігаємо ID поточної категорії
                CurrentCategoryId = categoryId,
                CurrentCategoryName = currentCategoryName
            };

            return View(viewModel);
        }
    }
}
