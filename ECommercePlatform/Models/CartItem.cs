using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommercePlatform.Models
{
    // Ця модель зазвичай не зберігається в БД, а використовується в сесії.
    // Але для спрощення курсової, її можна зробити частиною БД.
    // Цей варіант показує збереження кошика для зареєстрованого користувача.
    public class CartItem
    {
        public int Id { get; set; }

        // Ідентифікатор кошика (може бути GUID, що зберігається в cookie, або ID користувача)
        [Required]
        public string CartId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [Range(1, 100, ErrorMessage = "Кількість повинна бути від 1 до 100")]
        public int Quantity { get; set; }

        public DateTime DateCreated { get; set; }
    }
}
