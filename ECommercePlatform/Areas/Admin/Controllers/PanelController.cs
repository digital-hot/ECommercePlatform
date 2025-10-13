using ECommercePlatform.Data;
using ECommercePlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ECommercePlatform.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PanelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PanelController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
                Products = await _context.Products.Include(p => p.Category).OrderBy(p => p.Name).ToListAsync(),
                Orders = await _context.Orders.OrderBy(o => o.Id).ToListAsync()
            };
            return View(viewModel);
        }
    }
}
