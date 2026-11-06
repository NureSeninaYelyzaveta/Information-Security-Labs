
using Microsoft.AspNetCore.SignalR;
using БПтД_ЛБ_4.Models;
using БПтД_ЛБ_4.Services;

namespace БПтД_ЛБ_4.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ChatService _chatService;
        private readonly DiffieHellmanService _diffieHellmanService;

        public ChatHub(
            ChatService chatService,
            DiffieHellmanService diffieHellmanService)
        {
            _chatService = chatService;
            _diffieHellmanService = diffieHellmanService;
        }

        // Реєстрація користувача в чаті
        public async Task<object> RegisterUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new HubException("Введіть ім'я користувача.");

            username = username.Trim();

            if (username.Length > 30)
                throw new HubException("Ім'я користувача занадто довге.");

            // Генерація пари ключів Diffie-Hellman
            var keys = _diffieHellmanService.GenerateKeyPair();

            // Додавання користувача
            User user = _chatService.AddUser(
                username,
                Context.ConnectionId
            );

            // Збереження відкритого ключа
            _chatService.UpdatePublicKey(
                Context.ConnectionId,
                keys.PublicKey
            );

            // Отримання параметрів алгоритму
            var parameters = _diffieHellmanService.GetParameters();

            // Повідомлення інших учасників про підключення
            await Clients.Others.SendAsync("UserJoined", user);

            // Передача даних користувачу, який підключився
            return new
            {
                User = user,
                PrivateKey = keys.PrivateKey,
                PublicKey = keys.PublicKey,
                Q = parameters.Q,
                A = parameters.A,
                Users = _chatService.GetUsers()
            };
        }

        // Отримання списку активних користувачів
        public Task<List<User>> GetUsers()
        {
            return Task.FromResult(_chatService.GetUsers());
        }

        // Надсилання зашифрованого повідомлення
        public async Task SendMessage(
            string receiverId,
            string cipherText,
            string nonce,
            string tag)
        {
            User? sender = _chatService.GetUserByConnectionId(
                Context.ConnectionId
            );

            if (sender == null)
                throw new HubException("Користувача не знайдено.");

            User? receiver = _chatService.GetUserById(receiverId);

            if (receiver == null)
                throw new HubException("Отримувача не знайдено.");

            if (sender.Id == receiver.Id)
                throw new HubException("Не можна надіслати повідомлення самому собі.");

            if (string.IsNullOrWhiteSpace(cipherText) ||
                string.IsNullOrWhiteSpace(nonce) ||
                string.IsNullOrWhiteSpace(tag))
            {
                throw new HubException("Дані повідомлення неповні.");
            }

            // Формування зашифрованого повідомлення
            var message = new ChatMessage
            {
                Sender = sender.Username,
                SenderId = sender.Id,
                ReceiverId = receiver.Id,
                CipherText = cipherText,
                Nonce = nonce,
                Tag = tag,
                SentAt = DateTime.UtcNow
            };

            // Збереження повідомлення в історії
            _chatService.AddMessage(message);

            // Надсилання повідомлення отримувачу
            await Clients.Client(receiver.ConnectionId)
                .SendAsync("ReceiveMessage", message);

            // Підтвердження відправлення відправнику
            await Clients.Caller
                .SendAsync("MessageSent", message);
        }

        // Обробка відключення користувача
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            User? user = _chatService.RemoveUser(
                Context.ConnectionId
            );

            if (user != null)
            {
                await Clients.Others.SendAsync("UserLeft", user.Id);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
