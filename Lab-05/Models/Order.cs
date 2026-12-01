using System;

namespace БПтД_ЛБ_5.Models
{
    public class Order
    {
        // Унікальний ідентифікатор замовлення
        public int Id { get; set; }

        // Дані покупця
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Інформація про підписку
        public string PlanName { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        // Статус замовлення
        public string Status { get; set; } = "Очікує оплату";

        // Дата створення замовлення
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
