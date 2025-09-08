using System.ComponentModel.DataAnnotations;

namespace ECommercePlatform.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Адреса доставки є обов'язковою")]
        [Display(Name = "Адреса доставки")]
        public string? ShippingAddress { get; set; }

        [Required(ErrorMessage = "Місто є обов'язковим")]
        [Display(Name = "Місто")]
        public string? City { get; set; }

        [Required(ErrorMessage = "Поштовий індекс є обов'язковим")]
        [Display(Name = "Поштовий індекс")]
        public string? PostalCode { get; set; }

        [Required(ErrorMessage = "Номер телефону є обов'язковим")]
        [Phone]
        [Display(Name = "Номер телефону")]
        public string? PhoneNumber { get; set; }
    }
}
