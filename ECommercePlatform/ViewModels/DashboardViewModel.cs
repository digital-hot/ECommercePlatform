using ECommercePlatform.Models;
using System.Collections.Generic;

namespace ECommercePlatform.ViewModels
{
    public class DashboardViewModel
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Product> Products { get; set; }
    }
}