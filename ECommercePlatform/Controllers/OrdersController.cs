using ECommercePlatform.Data;
using ECommercePlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ECommercePlatform.Areas.Admin.Controllers;

[Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        // GET: Admin/Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (order == null) return NotFound();

            var statuses = new SelectList(new[] { "В обробці", "Відправлено", "Завершено", "Скасовано" });

            var viewModel = new AdminOrderDetailViewModel
            {
                Order = order,
                Statuses = statuses,
                SelectedStatus = order.OrderStatus
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderId, string selectedStatus)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return NotFound();

            order.OrderStatus = selectedStatus;
            _context.Update(order);
            await _context.SaveChangesAsync();
            
            // Додаємо TempData для сповіщення
            TempData["SuccessMessage"] = "Статус замовлення успішно оновлено!";

            return RedirectToAction(nameof(Details), new { id = orderId });
        }
    }