using System.ComponentModel.DataAnnotations;

namespace ECommercePlatform.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Адреса доставки є обов'язковою")]
        [Display(Name = "Адреса доставки")]
        public string? ShippingAddress { get; set; }


        [Required(ErrorMessage = "Номер телефону є обов'язковим")]
        [Phone]
        [Display(Name = "Номер телефону")]
        public string? PhoneNumber { get; set; }


        // Властивість для зберігання товарів з кошика
        public List<CartItemViewModel> CartItems { get; set; }

        // Властивість для загальної суми замовлення
        public decimal CartTotal { get; set; }

        // Конструктор для ініціалізації списку
        public CheckoutViewModel()
        {
            CartItems = new List<CartItemViewModel>();
        }
    }
}
