using System;

namespace БПтД_ЛБ_4.Models
{
    public class ChatMessage
    {
        // Унікальний ідентифікатор повідомлення
        public string Id { get; set; } = Guid.NewGuid().ToString();

        // Ім'я відправника
        public string Sender { get; set; } = string.Empty;

        // Ідентифікатор відправника
        public string SenderId { get; set; } = string.Empty;

        // Ідентифікатор отримувача
        public string ReceiverId { get; set; } = string.Empty;

        // Зашифрований текст повідомлення
        public string CipherText { get; set; } = string.Empty;

        // Вектор ініціалізації AES-GCM
        public string Nonce { get; set; } = string.Empty;

        // Тег автентифікації AES-GCM
        public string Tag { get; set; } = string.Empty;

        // Час відправлення повідомлення
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
