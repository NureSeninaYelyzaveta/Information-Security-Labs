using System;
using System.Numerics;
using System.Text;

namespace БПтД_ЛБ_2.Services
{
    public class RSAAlgorithm
    {
        // Шифрування одного числа за алгоритмом RSA
        public BigInteger EncryptNumber(
            BigInteger message,
            BigInteger e,
            BigInteger n)
        {
            if (message < 0 || message >= n)
                throw new ArgumentException(
                    "Повідомлення повинно бути меншим за модуль N.");

            return BigInteger.ModPow(message, e, n);
        }

        // Розшифрування одного числа за алгоритмом RSA
        public BigInteger DecryptNumber(
            BigInteger cipher,
            BigInteger d,
            BigInteger n)
        {
            if (cipher < 0 || cipher >= n)
                throw new ArgumentException(
                    "Шифротекст містить недопустиме значення.");

            return BigInteger.ModPow(cipher, d, n);
        }

        // Шифрування текстового повідомлення
        public string EncryptText(
            string text,
            BigInteger e,
            BigInteger n)
        {
            if (string.IsNullOrEmpty(text))
                throw new ArgumentException(
                    "Введіть текст для шифрування.");

            byte[] bytes = Encoding.UTF8.GetBytes(text);

            StringBuilder result = new StringBuilder();

            foreach (byte b in bytes)
            {
                BigInteger encrypted = EncryptNumber(b, e, n);

                result.Append(encrypted.ToString());
                result.Append(" ");
            }

            return result.ToString().Trim();
        }

        // Розшифрування текстового повідомлення
        public string DecryptText(
            string cipherText,
            BigInteger d,
            BigInteger n)
        {
            if (string.IsNullOrWhiteSpace(cipherText))
                throw new ArgumentException(
                    "Введіть шифротекст для розшифрування.");

            string[] parts = cipherText.Split(
                new char[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            byte[] bytes = new byte[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (!BigInteger.TryParse(parts[i], out BigInteger cipher))
                    throw new ArgumentException(
                        "Шифротекст містить некоректні дані.");

                BigInteger decrypted = DecryptNumber(cipher, d, n);

                if (decrypted < 0 || decrypted > 255)
                    throw new ArgumentException(
                        "Отримано недопустиме значення байта.");

                bytes[i] = (byte)decrypted;
            }

            return Encoding.UTF8.GetString(bytes);
        }
    }
}
