using System.Collections.Concurrent;
using System.Linq;
using БПтД_ЛБ_4.Models;

namespace БПтД_ЛБ_4.Services
{
    public class ChatService
    {
        // Список підключених користувачів
        private readonly ConcurrentDictionary<string, User> _users = new();

        // Історія повідомлень
        private readonly ConcurrentQueue<ChatMessage> _messages = new();

        // Додавання нового користувача
        public User AddUser(string username, string connectionId)
        {
            var user = new User
            {
                Username = username,
                ConnectionId = connectionId
            };

            _users[connectionId] = user;

            return user;
        }

        // Отримання списку користувачів
        public List<User> GetUsers()
        {
            return _users.Values
                .OrderBy(user => user.Username)
                .ToList();
        }

        // Пошук користувача за ID з'єднання
        public User? GetUserByConnectionId(string connectionId)
        {
            _users.TryGetValue(connectionId, out User? user);

            return user;
        }

        // Пошук користувача за його ID
        public User? GetUserById(string userId)
        {
            return _users.Values
                .FirstOrDefault(user => user.Id == userId);
        }

        // Оновлення відкритого ключа користувача
        public bool UpdatePublicKey(
            string connectionId,
            string publicKey)
        {
            if (!_users.TryGetValue(connectionId, out User? user))
                return false;

            user.PublicKey = publicKey;

            return true;
        }

        // Видалення користувача після відключення
        public User? RemoveUser(string connectionId)
        {
            _users.TryRemove(connectionId, out User? user);

            return user;
        }

        // Додавання повідомлення до історії
        public void AddMessage(ChatMessage message)
        {
            _messages.Enqueue(message);
        }

        // Отримання історії переписки між двома користувачами
        public List<ChatMessage> GetConversation(
            string firstUserId,
            string secondUserId)
        {
            return _messages
                .Where(message =>
                    (message.SenderId == firstUserId &&
                     message.ReceiverId == secondUserId) ||
                    (message.SenderId == secondUserId &&
                     message.ReceiverId == firstUserId))
                .OrderBy(message => message.SentAt)
                .ToList();
        }
    }
}

