using System.ComponentModel.DataAnnotations;

namespace БПтД_ЛБ_5.Models
{
    public class OrderCreateViewModel
    {
        // Ідентифікатор обраного тарифу
        public int PlanId { get; set; }

        // Назва тарифу
        public string PlanName { get; set; } = string.Empty;

        // Вартість підписки
        public decimal Amount { get; set; }

        // Ім'я покупця
        [Required(ErrorMessage = "Введіть ваше ім'я")]
        [StringLength(100, ErrorMessage = "Ім'я не повинно перевищувати 100 символів")]
        public string CustomerName { get; set; } = string.Empty;

        // Електронна пошта покупця
        [Required(ErrorMessage = "Введіть електронну пошту")]
        [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту")]
        public string Email { get; set; } = string.Empty;
    }
}