using System.ComponentModel.DataAnnotations;

namespace ECommercePlatform.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва категорії є обов'язковою")]
        [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів")]
        [Display(Name = "Назва категорії")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Опис")]
        public string? Description { get; set; }

        // Навігаційна властивість для товарів
        public virtual ICollection<Product>? Products { get; set; }
    }
}
