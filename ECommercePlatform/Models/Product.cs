using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommercePlatform.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва товару є обов'язковою")]
        [StringLength(200)]
        [Display(Name = "Назва товару")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Ціна є обов'язковою")]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Ціна")]
        [Range(0.01, 1000000, ErrorMessage = "Ціна повинна бути більшою за 0")]
        public decimal Price { get; set; }

        [Display(Name = "URL зображення")]
        public string? ImageUrl { get; set; } = string.Empty;

        // Зовнішній ключ для категорії
        [Display(Name = "Категорія")]
        public int CategoryId { get; set; }

        // Навігаційна властивість
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
    }
}

