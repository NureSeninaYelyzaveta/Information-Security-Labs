
using System;
using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;

namespace БПтД_ЛБ_4.Services
{
    public class DiffieHellmanService
    {
        // Демонстраційні параметри алгоритму
        // Q — просте число, A — примітивний корінь за модулем Q
        private static readonly BigInteger Q = 23;
        private static readonly BigInteger A = 5;

        // Генерація пари ключів користувача
        public (string PrivateKey, string PublicKey) GenerateKeyPair()
        {
            // Генерація випадкового закритого ключа X
            BigInteger privateKey = RandomNumberGenerator.GetInt32(2, 22);

            // Обчислення відкритого ключа: Y = A^X mod Q
            BigInteger publicKey = BigInteger.ModPow(A, privateKey, Q);

            return (
                privateKey.ToString(CultureInfo.InvariantCulture),
                publicKey.ToString(CultureInfo.InvariantCulture)
            );
        }

        // Обчислення спільного секретного ключа
        public byte[] GenerateSharedSecret(
            string privateKey,
            string otherPublicKey)
        {
            if (string.IsNullOrWhiteSpace(privateKey))
                throw new ArgumentException(
                    "Закритий ключ не може бути порожнім.");

            if (string.IsNullOrWhiteSpace(otherPublicKey))
                throw new ArgumentException(
                    "Відкритий ключ іншого користувача не може бути порожнім.");

            if (!BigInteger.TryParse(
                privateKey,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out BigInteger x))
            {
                throw new ArgumentException("Некоректний закритий ключ.");
            }

            if (!BigInteger.TryParse(
                otherPublicKey,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out BigInteger y))
            {
                throw new ArgumentException("Некоректний відкритий ключ.");
            }

            // Перевірка діапазону ключів
            if (x < 2 || x > Q - 2)
                throw new ArgumentException("Закритий ключ поза допустимим діапазоном.");

            if (y < 2 || y >= Q)
                throw new ArgumentException("Відкритий ключ поза допустимим діапазоном.");

            // Обчислення K = Y^X mod Q
            BigInteger sharedSecret = BigInteger.ModPow(y, x, Q);

            // Перетворення секрету в масив байтів
            return sharedSecret.ToByteArray(
                isUnsigned: true,
                isBigEndian: true
            );
        }

        // Отримання параметрів алгоритму
        public (string Q, string A) GetParameters()
        {
            return (
                Q.ToString(CultureInfo.InvariantCulture),
                A.ToString(CultureInfo.InvariantCulture)
            );
        }

        // Обчислення SHA-256 хешу спільного секрету
        public string GetSecretHash(byte[] sharedSecret)
        {
            if (sharedSecret == null || sharedSecret.Length == 0)
                throw new ArgumentException(
                    "Спільний секрет не може бути порожнім.");

            byte[] hash = SHA256.HashData(sharedSecret);

            return Convert.ToBase64String(hash);
        }
    }
}


