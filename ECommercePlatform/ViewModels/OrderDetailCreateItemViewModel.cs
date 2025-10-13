using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ECommercePlatform.ViewModels.Admin
{
    // Вкладений клас для представлення однієї позиції у формі
    public class OrderDetailCreateItemViewModel
    {
        [Required(ErrorMessage = "Оберіть товар")]
        public int? ProductId { get; set; }

        [Range(1, 100, ErrorMessage = "Кількість має бути від 1 до 100")]
        public int Quantity { get; set; }
    }

    public class AdminOrderCreateViewModel
    {
        [Required(ErrorMessage = "Необхідно обрати клієнта")]
        [Display(Name = "Клієнт")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Адреса доставки є обов'язковою")]
        [Display(Name = "Адреса доставки")]
        public string ShippingAddress { get; set; }

        [Required(ErrorMessage = "Місто є обов'язковим")]
        [Display(Name = "Місто")]
        public string City { get; set; }

        [Required(ErrorMessage = "Поштовий індекс є обов'язковим")]
        [Display(Name = "Поштовий індекс")]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = "Номер телефону є обов'язковим")]
        [Display(Name = "Номер телефону")]
        public string PhoneNumber { get; set; }

        // Список товарів для додавання
        public List<OrderDetailCreateItemViewModel> Items { get; set; }

        // Списки для випадаючих меню
        public List<SelectListItem> AllUsers { get; set; }
        public List<SelectListItem> AllProducts { get; set; }
    }
}

