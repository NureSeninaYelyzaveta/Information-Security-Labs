using System;
using System.Security.Cryptography;
using System.Text;

namespace БПтД_ЛБ_4.Services
{
    public class EncryptionService
    {
        // Шифрування повідомлення за допомогою AES-GCM
        public (string CipherText, string Nonce, string Tag) Encrypt(
            string message,
            byte[] sharedSecret)
        {
            if (string.IsNullOrEmpty(message))
                throw new ArgumentException(
                    "Повідомлення не може бути порожнім.");

            if (sharedSecret == null || sharedSecret.Length == 0)
                throw new ArgumentException(
                    "Спільний секрет не може бути порожнім.");

            // Формування 256-бітного ключа шифрування
            byte[] encryptionKey = SHA256.HashData(sharedSecret);

            // Перетворення повідомлення у байти
            byte[] plainBytes = Encoding.UTF8.GetBytes(message);

            // Підготовка nonce, шифротексту та тегу
            byte[] nonce = RandomNumberGenerator.GetBytes(12);
            byte[] cipherText = new byte[plainBytes.Length];
            byte[] tag = new byte[16];

            // Шифрування AES-GCM
            using (AesGcm aes = new AesGcm(encryptionKey, 16))
            {
                aes.Encrypt(
                    nonce,
                    plainBytes,
                    cipherText,
                    tag);
            }

            return (
                Convert.ToBase64String(cipherText),
                Convert.ToBase64String(nonce),
                Convert.ToBase64String(tag)
            );
        }

        // Розшифрування повідомлення
        public string Decrypt(
            string cipherText,
            string nonce,
            string tag,
            byte[] sharedSecret)
        {
            if (sharedSecret == null || sharedSecret.Length == 0)
                throw new ArgumentException(
                    "Спільний секрет не може бути порожнім.");

            // Відновлення ключа шифрування
            byte[] encryptionKey = SHA256.HashData(sharedSecret);

            // Декодування отриманих даних
            byte[] cipherBytes =
                Convert.FromBase64String(cipherText);

            byte[] nonceBytes =
                Convert.FromBase64String(nonce);

            byte[] tagBytes =
                Convert.FromBase64String(tag);

            byte[] plainBytes = new byte[cipherBytes.Length];

            // Розшифрування та перевірка автентичності
            using (AesGcm aes = new AesGcm(encryptionKey, 16))
            {
                aes.Decrypt(
                    nonceBytes,
                    cipherBytes,
                    tagBytes,
                    plainBytes);
            }

            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}
