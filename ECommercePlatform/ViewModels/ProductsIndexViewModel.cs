using ECommercePlatform.Models;

namespace ECommercePlatform.ViewModels
{
    // Ця модель-представлення (ViewModel) використовується для передачі
    // декількох наборів даних на сторінку каталогу товарів.
    public class ProductsIndexViewModel
    {
        // Список товарів для відображення
        public IEnumerable<Product> Products { get; set; }

        // Повний список категорій для побудови меню фільтрації
        public IEnumerable<Category> Categories { get; set; }

        // ID поточної вибраної категорії (може бути null, якщо категорія не вибрана)
        public int? CurrentCategoryId { get; set; }

        // Назва поточної вибраної категорії для відображення заголовка
        public string? CurrentCategoryName { get; set; }
    }
}
