using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ECommercePlatform.Models
{
    // Розширюємо стандартний клас IdentityUser, щоб додати власні поля
    public class AppUser : IdentityUser
    {
        [StringLength(100)]
        [Display(Name = "Ім'я")]
        public string? FirstName { get; set; }

        [StringLength(100)]
        [Display(Name = "Прізвище")]
        public string? LastName { get; set; }
    }
}
