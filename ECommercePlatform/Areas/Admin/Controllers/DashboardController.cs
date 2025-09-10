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
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
                Products = await _context.Products.Include(p => p.Category).OrderBy(p => p.Name).ToListAsync()
            };
            return View(viewModel);
        }
    }
}
