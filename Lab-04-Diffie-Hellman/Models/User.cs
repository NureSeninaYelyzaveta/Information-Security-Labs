using System;

namespace БПтД_ЛБ_4.Models
{
    public class User
    {
        // Унікальний ідентифікатор користувача
        public string Id { get; set; } = Guid.NewGuid().ToString();

        // Ім'я користувача
        public string Username { get; set; } = string.Empty;

        // Ідентифікатор SignalR-з'єднання
        public string ConnectionId { get; set; } = string.Empty;

        // Відкритий ключ користувача
        public string PublicKey { get; set; } = string.Empty;

        // Час підключення до чату
        public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
    }
}

