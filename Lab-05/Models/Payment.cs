using System;

namespace БПтД_ЛБ_5.Models
{
    public class Payment
    {
        // Унікальний ідентифікатор платежу
        public int Id { get; set; }

        // Зв'язок із замовленням
        public int OrderId { get; set; }

        // Навігаційна властивість для зв'язку із замовленням
        public Order Order { get; set; } = null!;

        // Ідентифікатор транзакції LiqPay
        public string TransactionId { get; set; } = string.Empty;

        // Сума платежу
        public decimal Amount { get; set; }

        // Статус платежу
        public string Status { get; set; } = "Очікує оплату";

        // Дата створення платежу
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Дата завершення платежу
        public DateTime? CompletedAt { get; set; }
    }
}
