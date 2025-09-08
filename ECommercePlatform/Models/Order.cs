using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommercePlatform.Models
{
    public class Order
    {
        public int Id { get; set; }

        // Зовнішній ключ для користувача
        [Required]
        public string AppUserId { get; set; }

        [ForeignKey("AppUserId")]
        public virtual AppUser? AppUser { get; set; }

        [Required]
        [Display(Name = "Дата замовлення")]
        public DateTime OrderDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Загальна сума")]
        public decimal OrderTotal { get; set; }

        [Required(ErrorMessage = "Введіть ім'я")]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Введіть прізвище")]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Введіть адресу")]
        [Display(Name = "Адреса")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Введіть місто")]
        [Display(Name = "Місто")]
        public string City { get; set; }

        [Required(ErrorMessage = "Введіть номер телефону")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        public string? OrderStatus { get; set; }

        // Навігаційна властивість для деталей замовлення
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
